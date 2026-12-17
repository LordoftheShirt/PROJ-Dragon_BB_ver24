using FMODUnity;
using System.Collections.Generic;

using UnityEngine;

public class MiniMapManager : MonoBehaviour
{
    #region Serialized Fields
    [Header("References")]
    [SerializeField] private Transform cabbin;
    [SerializeField] private Transform playerMap;
    [Header("Prefabs")]
    [SerializeField] private GameObject cabbinTokenPrefab;
    [SerializeField] private GameObject[] mapObjectTokenPrefabs;
    [SerializeField] public Blueprint[] blueprints;
    [SerializeField] public Sprite[] blueprintSprites;
    [Header("Settings")]
    [SerializeField] private int biomeReselutionRatio = 250;
    [SerializeField] private Item mapItem;
    [SerializeField] private List<ResourceType> resourceTypesToShow = new List<ResourceType>();

    [Header("Sfx")]
    [SerializeField] private EventReference openSfx;
    [SerializeField] private EventReference closeSfx;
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

    private int scale;
    private float size = 0.85f;
    float newBiomeScale;
    private List<GameObject> mapObjects = new List<GameObject>();
    private List<GameObject> backupMapObjects = new List<GameObject>();
    private List<GameObject> notPlacedObjects = new List<GameObject>();
    private bool isOpen, lookingAtMap;   

    public bool IsUnlocked => Inventory.Instance.HasItem(mapItem);
    private bool isFullSize = false;

    private TerrainManager terrainManager;
    private GameObject biomeGameObject;
    private Mesh biomeMesh;
    private int biomeMapResolution = 5;
    private Vector3[] vertices;
    private int[] triangles;
    private Vector2[] uvs;
    private Color[] colors;
    private bool _promptOpen;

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

        biomeMesh = new Mesh();
    }

    #region LerpAnimation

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
    #endregion

    public void CreateMap()
    {
        ViewMap(false, false);

        ClearMapOfObjects();

        //Create cabbin in center of map
        Instantiate(cabbinTokenPrefab, playerMap.position, playerMap.rotation, playerMap);

        CreateBiomeMap();
        CreateMapObjects();

        backupMapObjects.Clear();

        //have backup in case of map getting upgraded
        if (!isFullSize)
            backupMapObjects = new List<GameObject>(mapObjects);

        mapObjects.Clear();
    }

    private void CreateMapObjects()
    {
        notPlacedObjects.Clear();

        foreach (GameObject mapObject in mapObjects)
        {
            if (!mapObject)
                continue;
            Vector3 mapObjectPosition = new Vector3(CalculateObjectCordinate(playerMap.position.x, cabbin.position.x, mapObject.transform.position.x), playerMap.position.y + 0.02f, CalculateObjectCordinate(playerMap.position.z, cabbin.position.z, mapObject.transform.position.z));

            ResourceNode node = mapObject.GetComponent<ResourceNode>();
            POIChest POI = mapObject.GetComponent<POIChest>();

            if (Vector3.Distance(playerMap.position, mapObjectPosition) < size)
            {
                if (node != null && resourceTypesToShow.Contains(node.GetResourceType()))                
                    InstantiateMapToken((int)node.GetResourceType(), mapObjectPosition, true, mapObject);                
                else if (POI != null)
                    InstantiateMapToken(mapObjectTokenPrefabs.Length - 1, mapObjectPosition, false, mapObject);
                else
                    notPlacedObjects.Add(mapObject);

            }
            else
                notPlacedObjects.Add(mapObject);
        }
    }

    private void InstantiateMapToken(int prefab, Vector3 position, bool isResource, GameObject mapObject)
    {
        GameObject objToSpawn = mapObjectTokenPrefabs[prefab];
        bool found = false;
        
        if (!isResource)
        {
            POIChest token = mapObject.GetComponent<POIChest>();

            for (int i = 0; i < blueprints.Length; i++)
            {
                if (token.Blueprint && token.Blueprint == blueprints[i])
                {
                    objToSpawn.GetComponentInChildren<SpriteRenderer>().sprite = blueprintSprites[i];
                    found = true;
                    break;
                }
            }
        }
        if (!found && !isResource)
            objToSpawn.GetComponentInChildren<SpriteRenderer>().sprite = null;

        Instantiate(objToSpawn, position, playerMap.rotation, playerMap);
    }

    private float CalculateObjectCordinate(float mapCordinate, float cabbinCordinate, float objectCordinate) { return mapCordinate + ((objectCordinate * newBiomeScale) / (scale / 10f)); }

    private void CreateBiomeMap()
    {
        biomeMesh.Clear();

        biomeMapResolution = terrainManager.TerrainInfo.TerrainSize / biomeReselutionRatio;
        scale = terrainManager.TerrainInfo.TerrainSize / biomeMapResolution;

        //Calculates current scale of the biome map gameobject
        if(!isFullSize)
            CalculateNewBiomeScale(ReferenceManager.Instance.biomeHandler.biomeMiddleRadius);
        else
            CalculateNewBiomeScale(ReferenceManager.Instance.biomeHandler.biomeMiddleRadius * 2);
        
        //Create the biome map gameobject and assign the mesh to it
        biomeGameObject = new GameObject("BiomeMap");
        biomeGameObject.transform.parent = playerMap; 
        biomeGameObject.transform.localScale = new Vector3(newBiomeScale, 1f, newBiomeScale);
        biomeGameObject.transform.rotation = playerMap.rotation;
        biomeGameObject.transform.localPosition = new Vector3(-scale * newBiomeScale / 2f, 0.0001f, -scale * newBiomeScale / 2f);

        biomeGameObject.layer = LayerMask.NameToLayer("MinimapBiomeRenderLayer"); 

        biomeMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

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

        biomeGameObject.AddComponent<MeshFilter>().mesh = biomeMesh;
        biomeGameObject.AddComponent<MeshRenderer>().material = ReferenceManager.Instance.mapBiomeMaterial;

    }

    private void CreateBiomeMeshShape()
    {
        vertices = new Vector3[(scale + 1) * (scale + 1)];

        for (int i = 0, z = 0; z <= scale; z++)
        {
            for (int x = 0; x <= scale; x ++)
            {
                int pos = (z * scale) + x;
                float y = 0;

                vertices[i] = new Vector3(x, y, z);
                i ++;
            }
        }
    }

    private void CreateBiomeTriangles()
    {
        // 6 verts are used to create a square (which is 2 triangels)

        triangles = new int[scale * scale * 6];
        int vert = 0;
        int tris = 0;

        //loop through rows and create the triangles
        for (int z = 0; z < scale; z++)
        {
            for (int x = 0; x < scale; x++)
            {
                triangles[tris + 0] = vert + 0;
                triangles[tris + 1] = vert + scale + 1;
                triangles[tris + 2] = vert + 1;
                triangles[tris + 3] = vert + 1;
                triangles[tris + 4] = vert + scale + 1;
                triangles[tris + 5] = vert + scale + 2;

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

        for (int i = 0, z = 0; z <= scale; z++)
        {
            for (int x = 0; x <= scale; x++)
            {
                uvs[i] = new Vector2((float)x / scale, (float)z / scale);
                int pos = (z * biomeMapResolution * biomeMapResolution * scale) + (x * biomeMapResolution);
                int biome = terrainManager.TerrainInfo.BiomeMap[pos];

                colors[i] = new Color(1, 0, 0);

                switch(biome)
                {   
                    case 0:
                        colors[i] = new Color(1, 0, 0);
                        break;
                    case 1:
                        colors[i] = new Color(0, 1, 0);
                        break;
                    case 2:
                        colors[i] = new Color(0, 0, 1);
                        break;
                    default:
                        colors[i] = new Color(1, 0, 0);
                        break;
                }   
                i++;
            }
        }
    }

    private void CalculateNewBiomeScale(int range)
    {
        newBiomeScale = (float)scale / (range + ReferenceManager.Instance.terrainManager.chunkSize) / 10;

    }

    public void AddMapObject(GameObject mapObject) {if (!mapObjects.Contains(mapObject)) mapObjects.Add(mapObject); }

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

    private void ClearMapOfObjects() { foreach (Transform child in playerMap) if(child != playerMap.GetChild(0)) Destroy(child.gameObject); }

    public void ActiveteOrDeactivateMap()
    {
        if (!IsUnlocked) return;

        if (_promptOpen)
        {
            AdditionalButtonPrompt.Disappear();
            _promptOpen = false;
        }

        if (isOpen)
        {
            isOpen = false;
            ViewMap(isOpen, true);
        }
        else
        {
            isOpen = true;
            ViewMap(isOpen, true);
        }
    }

    private void ViewMap(bool showMap, bool playAudio)
    {
        if (showMap)
        {
            playerMap.localRotation = Quaternion.Euler(xRotationWhenlooking, playerMap.rotation.y, playerMap.rotation.z);
            playerMap.gameObject.SetActive(showMap);

            if (playAudio) RuntimeManager.PlayOneShot(openSfx);
        }
        else
        {
            playerMap.gameObject.SetActive(showMap);
            playerMap.rotation = Quaternion.Euler(0, 0, playerMap.rotation.z);

            if (playAudio) RuntimeManager.PlayOneShot(closeSfx);
        }
    }

    private void OnItemChanged(Item item, int count, int change)
    {
        if (item == mapItem && change > 0)
        {
            AdditionalButtonPrompt.Appear(item.Icon, "Press M to open/close the map", true);
            _promptOpen = true;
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

    public void SetFullSize(bool setTo)
    {
        isFullSize = setTo;

        //Reset map after upgrade
        mapObjects = new List<GameObject>(backupMapObjects);
        CreateMap();
    }

    public void AddResourcesToShow(ResourceType[] newResources)
    {
        foreach (ResourceType type in newResources)
            resourceTypesToShow.Add(type);

        //Reset map after upgrade
        mapObjects = new List<GameObject>(notPlacedObjects);
        CreateMapObjects();
    }

    public bool GetIsFullSize() {  return isFullSize; }
}
