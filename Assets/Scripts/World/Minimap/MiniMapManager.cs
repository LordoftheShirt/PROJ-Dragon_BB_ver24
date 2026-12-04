using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Searcher.SearcherWindow.Alignment;
using static UnityEngine.TerrainTools.PaintContext;

public class MiniMapManager : MonoBehaviour
{
    #region Serialized Fields
    [Header("References")]
    [SerializeField] private Transform cabbin;
    [SerializeField] private Transform playerMap;
    [Header("Prefabs")]
    [SerializeField] private GameObject cabbinTokenPrefab;
    [SerializeField] private GameObject[] mapObjectTokenPrefabs;
    [Header("Settings")]
    [Tooltip("The scale factor for the minimap. If its a larger value, the minimap will be more zoomed out. Ex: 5 means a map in 1:5 scale")]
    [SerializeField] private float scale = 110;
    [SerializeField] private Item mapItem;
    [SerializeField] private GameObject mapPrompt;
    #endregion

    #region Animation Varibles and Presets
    private Transform playerCamera;

    private float degreesForTriggeringLookAtMap = 15;

    private float xRotationWhenlooking = -70;
    private float yPositionWhenLooking = 0.9f;
    private float xRotationWhenNotLooking = -50;
    private float yPositionWhenNotLooking = 0.2f;

    private float lerpDuration = 0.5f;
    private float lerpTimer = 0f;
    private bool inLerp;
    #endregion

    private float size = 0.9f;
    private List<GameObject> mapObjects = new List<GameObject>();
    private bool isOpen, lookingAtMap;   

    public bool IsUnlocked => Inventory.Instance.HasItem(mapItem);

    private TerrainManager terrainManager;
    private GameObject biomeGameObject;
    private Mesh biomeMesh;
    private Vector3[] vertices;
    private int[] triangles;
    private Vector2[] uvs;
    private Color[] colors;
    private int biomeSize;

    private void Start()
    {
        if(ReferenceManager.Instance.playerCameraRoot)
            playerCamera = ReferenceManager.Instance.playerCameraRoot;
        else
            Debug.LogWarning("Player camera root is not assigned in ReferenceManager.");
        if(ReferenceManager.Instance.terrainManager)
            terrainManager = ReferenceManager.Instance.terrainManager;
        else
            Debug.LogWarning("Terrain manager is not assigned in ReferenceManager.");

        biomeGameObject = new GameObject("BiomeMap");
        biomeMesh = new Mesh();
    }

    private void FixedUpdate()
    {
        if (!IsUnlocked || !isOpen || !playerCamera) return;

        if(inLerp)
        {
            lerpTimer += Time.fixedDeltaTime / lerpDuration;
            if (lookingAtMap)
                LerpMapPositionAndRotation(xRotationWhenlooking, yPositionWhenLooking, lerpTimer);
            else
                LerpMapPositionAndRotation(xRotationWhenNotLooking, yPositionWhenNotLooking, lerpTimer);

            return;
        }

        if (playerCamera.transform.localRotation.eulerAngles.x < degreesForTriggeringLookAtMap || playerCamera.transform.localRotation.eulerAngles.x > 270)
        {
            if(lookingAtMap)
            {
                lookingAtMap = false;
                StartlerpingOfMapPositionAndRotation();
            }
        }
        else if (!lookingAtMap)
        {
            lookingAtMap = true;
            StartlerpingOfMapPositionAndRotation();
        }
    }

    private void StartlerpingOfMapPositionAndRotation()
    {
        inLerp = true;
        lerpTimer = 0;
    }

    private void LerpMapPositionAndRotation(float xRotation, float yPosition, float timer)
    {
        playerMap.localRotation = Quaternion.Lerp(playerMap.localRotation, Quaternion.Euler(xRotation, playerMap.localRotation.y, playerMap.localRotation.z), timer);
        playerMap.localPosition = Vector3.Lerp(playerMap.localPosition, new Vector3(playerMap.localPosition.x, yPosition, playerMap.localPosition.z), timer);
        if(timer >= 1)
            inLerp = false;
    }

    public void CreateMap()
    {
        ViewMap(false);

        ClearMapOfObjects();
        Instantiate(cabbinTokenPrefab, playerMap.position, playerMap.rotation, playerMap);

        CreateMapObjects();
        CreateBiomeMap();

        mapObjects.Clear();
    }

    private void CreateMapObjects()
    {
        foreach (GameObject mapObject in mapObjects)
        {
            Vector3 mapObjectPosition = new Vector3(CalculateObjectCordinate(playerMap.position.x, cabbin.position.x, mapObject.transform.position.x), playerMap.position.y + 0.02f, CalculateObjectCordinate(playerMap.position.z, cabbin.position.z, mapObject.transform.position.z));
            //Later implement instantiation for POIs.
            ResourceNode node = mapObject.GetComponent<ResourceNode>();
            //Debug.Log((int)node.GetResourceType());
            if (Vector3.Distance(playerMap.position, mapObjectPosition) < size)
                Instantiate(mapObjectTokenPrefabs[(int)node.GetResourceType()], mapObjectPosition, playerMap.rotation, playerMap);
        }
    }
    private float CalculateObjectCordinate(float mapCordinate, float cabbinCordinate, float objectCordinate) { return mapCordinate - ((cabbinCordinate - objectCordinate) / scale); }

    private void CreateBiomeMap()
    {
        biomeMesh.Clear();
        
        biomeSize = terrainManager.TerrainInfo.TerrainSize;

        //Assign varibles
        CreateBiomeMeshShape();
        CreateBiomeTriangles();
        AssignBiomeUVs();

        //Assign varibles to mesh
        biomeMesh.vertices = vertices;
        biomeMesh.triangles = triangles;
        biomeMesh.RecalculateNormals();
        biomeMesh.RecalculateTangents();

        biomeMesh.uv = uvs;
        biomeMesh.colors = colors;

        Debug.Log("Biome map created with " + vertices.Length + " vertices and " + triangles.Length / 3 + " triangles." + "\nWith uv: " + uvs.Length + " and colors: " + colors.Length);

        //Create the biome map gameobject and assign the mesh to it
        GameObject biomOBJ = Instantiate(biomeGameObject, playerMap.position, playerMap.rotation, playerMap);
        biomOBJ.AddComponent<MeshFilter>().mesh = biomeMesh; 
        biomOBJ.AddComponent<MeshRenderer>().material = ReferenceManager.Instance.mapBiomeMaterial;

    }

    private void CreateBiomeMeshShape()
    {
        vertices = new Vector3[(biomeSize + 1) * (biomeSize + 1)];

        for (int i = 0, z = 0; z <= biomeSize; z++)
        {
            for (int x = 0; x <= biomeSize; x++)
            {
                int pos = ((z) * terrainManager.TerrainInfo.TerrainSize) + x;

                float y = 0;


                vertices[i] = new Vector3(x, y, z);
                i++;
            }
        }
    }

    private void CreateBiomeTriangles()
    {
        // 6 verts are used to create a square (which is 2 triangels)

        triangles = new int[biomeSize * biomeSize * 6];
        int vert = 0;
        int tris = 0;

        //loop through rows and create the triangles
        for (int z = 0; z < biomeSize; z++)
        {
            for (int x = 0; x < biomeSize; x++)
            {
                triangles[tris + 0] = vert + 0;
                triangles[tris + 1] = vert + biomeSize + 1;
                triangles[tris + 2] = vert + 1;
                triangles[tris + 3] = vert + 1;
                triangles[tris + 4] = vert + biomeSize + 1;
                triangles[tris + 5] = vert + biomeSize + 2;

                vert++;
                tris += 6;
            }
            vert++;
        }
    }
    private void AssignBiomeUVs()
    {
        colors = new Color[vertices.Length];
        uvs = new Vector2[vertices.Length];

        for (int i = 0, z = 0; z <= size; z++)
        {
            for (int x = 0; x <= size; x++)
            {
                uvs[i] = new Vector2((float)x / size, (float)z / size);


                int pos = ((z + (z * biomeSize)) * terrainManager.TerrainInfo.TerrainSize) + (x + (x * biomeSize));
                NormalizedBiomeWeights bp = terrainManager.TerrainInfo.BiomeMapNormalized[pos];
                //This is a crude implementation and only allows for using 3 different biomes (4 if alpha is also used)
                //The aim is to change this to something that allows for a larger number of biomes
                if (bp != null)
                    colors[i] = new Color(bp.weights[0], bp.weights[1], bp.weights[2], 0.5f);
                i++;
            }
        }
    }

    public void AddMapObject(GameObject mapObject) { if (!mapObjects.Contains(mapObject)) mapObjects.Add(mapObject); }

    public void RemoveMapObject(GameObject mapObject)
    {
        if (mapObjects.Contains(mapObject)) { mapObjects.Remove(mapObject); }

        foreach (Transform child in playerMap)
        {
            if (child.gameObject == mapObject)
            {
                Destroy(child.gameObject);
                break;
            }
        }
    }

    private void ClearMapOfObjects() { foreach (Transform child in playerMap) Destroy(child.gameObject); }

    public void ActiveteOrDeactivateMap(InputAction.CallbackContext context)
    {
        if (!IsUnlocked) return;

        mapPrompt.SetActive(false);

        if (isOpen)
        {
            isOpen = false;
            ViewMap(isOpen);
        }
        else
        {
            isOpen = true;
            ViewMap(isOpen);
        }
    }

    private void ViewMap(bool showMap)
    {
        if (showMap)
        {
            playerMap.localRotation = Quaternion.Euler(xRotationWhenlooking, playerMap.rotation.y, playerMap.rotation.z);
            playerMap.gameObject.SetActive(showMap);
        }
        else
        {
            playerMap.gameObject.SetActive(showMap);
            playerMap.localRotation = Quaternion.Euler(0, 0, playerMap.rotation.z);
        }
    }

    public void SetMapScale(float newScale) { scale = newScale; }
    private void OnItemChanged(Item item, int count, int change)
    {
        if (item == mapItem && change > 0)
        {
            mapPrompt.SetActive(true);
        }
    }

    private void OnEnable()
    {
        Inventory.OnItemChanged += OnItemChanged;
    }

    private void OnDisable()
    {
        Inventory.OnItemChanged -= OnItemChanged;
    }

}
