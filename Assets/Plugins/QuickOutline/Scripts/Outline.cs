//
//  Outline.cs
//  QuickOutline
//
//  Created by Chris Nolet on 3/30/18.
//  Copyright © 2018 Chris Nolet. All rights reserved.
//

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace QuickOutline
{

    [DisallowMultipleComponent]
    [DefaultExecutionOrder(1)]

    public class Outline : MonoBehaviour
    {
        private static HashSet<Mesh> registeredMeshes = new HashSet<Mesh>();

        public enum Mode
        {
            OutlineAll,
            OutlineVisible,
            OutlineHidden,
            OutlineAndSilhouette,
            SilhouetteOnly
        }

        public Mode OutlineMode
        {
            get { return outlineMode; }
            set
            {
                if (outlineMode == value) return;
                outlineMode = value;
                needsUpdate = true;
                updateZTest = true;
            }
        }

        public Color OutlineColor
        {
            get { return outlineColor; }
            set
            {
                if (outlineColor == value) return;
                outlineColor = value;
                needsUpdate = true;
            }
        }

        public float OutlineWidth
        {
            get { return outlineWidth; }
            set
            {
                if (outlineWidth == value) return;
                outlineWidth = value;
                needsUpdate = true;
            }
        }

        public bool WidthDependsOnDistance
        {
            get { return widthDependsOnDistance; }
            set
            {
                if (widthDependsOnDistance == value) return;
                widthDependsOnDistance = value;
                needsUpdate = true;
            }
        }

        public float WidthMultipler { get; set; } = 1;

        [Serializable]
        private class ListVector3
        {
            public List<Vector3> data;
        }

        [SerializeField]
        private Mode outlineMode;

        [SerializeField]
        private Color outlineColor = Color.white;

        [SerializeField]
        private float outlineWidth = 10;

        [Header("Optional")]

        [SerializeField, Tooltip("Will make the Outline Width become smaller the further away the camera is from the object. "
        + "Will require a distance calculation everytime the camera moves.")]
        private bool widthDependsOnDistance;

        [SerializeField, Tooltip("Precompute enabled: Per-vertex calculations are performed in the editor and serialized with the object. "
        + "Precompute disabled: Per-vertex calculations are performed at runtime in Awake(). This may cause a pause for large meshes.")]
        private bool precomputeOutline;

        [SerializeField, HideInInspector]
        private List<Mesh> bakeKeys = new List<Mesh>();

        [SerializeField, HideInInspector]
        private List<ListVector3> bakeValues = new List<ListVector3>();

        private Renderer[] renderers;
        private Material outlineMaskMaterial;
        private Material outlineFillMaterial;

        private bool needsUpdate;
        private bool updateZTest;

        private Camera cam
        {
            get
            {
                if (camCache == null)
                {
                    camCache = FindFirstObjectByType<Camera>();
                }

                return camCache;
            }
        }
        private Camera camCache;

        private float distanceFromCamera;

        private Vector3 oldCameraPosition;
        
        void Awake()
        {
            // Add this to make meshes with mutliple sub meshes work
            foreach (var skinnedMeshRenderer in GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (skinnedMeshRenderer.sharedMesh.subMeshCount > 1)
                {
                    skinnedMeshRenderer.sharedMesh.subMeshCount++;
                    skinnedMeshRenderer.sharedMesh.SetTriangles(skinnedMeshRenderer.sharedMesh.triangles, skinnedMeshRenderer.sharedMesh.subMeshCount - 1);
                }
            }

            foreach (var meshFilter in GetComponentsInChildren<MeshFilter>())
            {
                // Must use mesh not sharedMesh
                if (meshFilter.mesh.subMeshCount > 1)
                {
                    meshFilter.mesh.subMeshCount++;
                    meshFilter.mesh.SetTriangles(meshFilter.sharedMesh.triangles, meshFilter.sharedMesh.subMeshCount - 1);
                }
            }

            // Cache renderers
            renderers = GetComponentsInChildren<Renderer>();

            // Instantiate outline materials
            outlineMaskMaterial = Instantiate(Resources.Load<Material>(@"QuickOutline/Materials/OutlineMask"));
            outlineFillMaterial = Instantiate(Resources.Load<Material>(@"QuickOutline/Materials/OutlineFill"));

            outlineMaskMaterial.name = "OutlineMask (Instance)";
            outlineFillMaterial.name = "OutlineFill (Instance)";

            // Retrieve or generate smooth normals
            LoadSmoothNormals();

            // Apply material properties immediately
            needsUpdate = false;
            updateZTest = false;

            if (widthDependsOnDistance && cam != null)
            {
                UpdateDistanceFromCamera();
            }

            UpdateMaterialProperties(true);
        }

        void OnEnable()
        {
            foreach (var renderer in renderers)
            {

                // Append outline shaders
                var materials = renderer.sharedMaterials.ToList();

                materials.Add(outlineMaskMaterial);
                materials.Add(outlineFillMaterial);

                renderer.materials = materials.ToArray();
            }

            // Apply material properties immediately
            needsUpdate = false;
            updateZTest = false;

            if (widthDependsOnDistance && cam != null)
            {
                UpdateDistanceFromCamera();
            }

            UpdateMaterialProperties(true);
        }

        void OnValidate()
        {

            // Update material properties
            needsUpdate = true;
            updateZTest = true;

            // Clear cache when baking is disabled or corrupted
            if (!precomputeOutline && bakeKeys.Count != 0 || bakeKeys.Count != bakeValues.Count)
            {
                bakeKeys.Clear();
                bakeValues.Clear();
            }

            // Generate smooth normals when baking is enabled
            if (precomputeOutline && bakeKeys.Count == 0)
            {
                Bake();
            }
        }

        void Update()
        {
            CheckForUpdate();
        }

        void LateUpdate()
        {
            CheckForUpdate();
        }

        void CheckForUpdate()
        {
            if (widthDependsOnDistance && cam != null)
            {
                if (oldCameraPosition != cam.transform.position)
                {
                    UpdateDistanceFromCamera();

                    needsUpdate = true;
                }

                oldCameraPosition = cam.transform.position;
            }

            if (needsUpdate)
            {
                needsUpdate = false;

                UpdateMaterialProperties(updateZTest);

                updateZTest = false;
            }
        }

        void UpdateDistanceFromCamera()
        {
            distanceFromCamera = Vector3.Distance(transform.position, cam.transform.position);
        }

        void OnDisable()
        {
            foreach (var renderer in renderers)
            {

                // Remove outline shaders
                var materials = renderer.sharedMaterials.ToList();

                materials.Remove(outlineMaskMaterial);
                materials.Remove(outlineFillMaterial);

                renderer.materials = materials.ToArray();
            }
        }

        void OnDestroy()
        {

            // Destroy material instances
            Destroy(outlineMaskMaterial);
            Destroy(outlineFillMaterial);
        }

        void Bake()
        {

            // Generate smooth normals for each mesh
            var bakedMeshes = new HashSet<Mesh>();

            foreach (var meshFilter in GetComponentsInChildren<MeshFilter>())
            {

                // Skip duplicates
                if (!bakedMeshes.Add(meshFilter.sharedMesh))
                {
                    continue;
                }

                // Serialize smooth normals
                var smoothNormals = SmoothNormals(meshFilter.sharedMesh);

                bakeKeys.Add(meshFilter.sharedMesh);
                bakeValues.Add(new ListVector3() { data = smoothNormals });
            }
        }

        void LoadSmoothNormals()
        {

            // Retrieve or generate smooth normals
            foreach (var meshFilter in GetComponentsInChildren<MeshFilter>())
            {

                // Skip if smooth normals have already been adopted
                if (!registeredMeshes.Add(meshFilter.sharedMesh))
                {
                    continue;
                }

                // Retrieve or generate smooth normals
                var index = bakeKeys.IndexOf(meshFilter.sharedMesh);
                var smoothNormals = (index >= 0) ? bakeValues[index].data : SmoothNormals(meshFilter.sharedMesh);

                // Store smooth normals in UV3
                meshFilter.sharedMesh.SetUVs(3, smoothNormals);
            }

            // Clear UV3 on skinned mesh renderers
            foreach (var skinnedMeshRenderer in GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (registeredMeshes.Add(skinnedMeshRenderer.sharedMesh))
                {
                    skinnedMeshRenderer.sharedMesh.uv4 = new Vector2[skinnedMeshRenderer.sharedMesh.vertexCount];
                }
            }
        }

        List<Vector3> SmoothNormals(Mesh mesh)
        {

            // Group vertices by location
            var groups = mesh.vertices.Select((vertex, index) => new KeyValuePair<Vector3, int>(vertex, index)).GroupBy(pair => pair.Key);

            // Copy normals to a new list
            var smoothNormals = new List<Vector3>(mesh.normals);

            // Average normals for grouped vertices
            foreach (var group in groups)
            {

                // Skip single vertices
                if (group.Count() == 1)
                {
                    continue;
                }

                // Calculate the average normal
                var smoothNormal = Vector3.zero;

                foreach (var pair in group)
                {
                    smoothNormal += mesh.normals[pair.Value];
                }

                smoothNormal.Normalize();

                // Assign smooth normal to each vertex
                foreach (var pair in group)
                {
                    smoothNormals[pair.Value] = smoothNormal;
                }
            }

            return smoothNormals;
        }

        void UpdateMaterialProperties(bool updateZTest = false)
        {
            float outlineWidth = this.outlineWidth * WidthMultipler;

            if (widthDependsOnDistance && cam != null)
            {
                outlineWidth *= 5;

                outlineWidth /= distanceFromCamera;
            }

            // Apply properties according to mode
            outlineFillMaterial.SetColor("_OutlineColor", outlineColor);

            if (updateZTest)
            {
                switch (outlineMode)
                {
                    case Mode.OutlineAll:
                        outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                        outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                        break;

                    case Mode.OutlineVisible:
                        outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                        outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
                        break;

                    case Mode.OutlineHidden:
                        outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                        outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Greater);
                        break;

                    case Mode.OutlineAndSilhouette:
                        outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
                        outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
                        break;

                    case Mode.SilhouetteOnly:
                        outlineMaskMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
                        outlineFillMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Greater);
                        break;
                }
            }

            if (outlineMode != Mode.SilhouetteOnly)
            {
                outlineFillMaterial.SetFloat("_OutlineWidth", outlineWidth);
            }
            else
            {
                outlineFillMaterial.SetFloat("_OutlineWidth", 0);
            }
        }
    }
}