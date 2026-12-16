using System;
using UnityEngine;
using System.Collections;

public class TerrainManager : MonoBehaviour
{

    public bool chunkloading;

    //the script which manages all of the terrain generation

    private ChunkHandler chunkHandler;
    private BiomeHandler biomeHandler;
    private ResourceHandler resourceHandler;

    //terrain settings
    public int chunkCount = 20;
    public int chunkSize = 50;
    private int terrainSize; //terrain size = (chunkCount * chunkSize)
    private TerrainInfo terrainInfo;
    [SerializeField]
    Material terrainMaterial;

    [SerializeField]
    GameObject house;
    [SerializeField]
    GameObject tree;

    //research station settings 
    [SerializeField]
    private GameObject researchStation;
    Vector2Int researchStationPos;
    [SerializeField]
    private int researchStationSpawningMinRadius = 200;
    [SerializeField]
    private int researchStationSpawningMaxRadius = 250;


    public TerrainInfo TerrainInfo
    {  get { return terrainInfo; } }

    #region Current Biome Checking
    public bool doCurrentBiomeChecks = true;
    private float checkBiomeInterval = 1f;
    private float currentBiomeTimer;

    public delegate void EventHandler(Biome biome);
    public static event EventHandler OnCurrentBiomeChanged;
    private Biome currentBiome;
    public Biome CurrentBiome
    {
        get { return currentBiome; }
        set
        {
            if(value != currentBiome)
            {
                currentBiome = value;
                OnCurrentBiomeChanged(value);
            }
        }
    }
    public Biome GetCurrentBiome()
    {
        Vector3 playerPos = ReferenceManager.Instance.player.transform.position;
        int half = (terrainSize / 2);
        int x = (int)playerPos.x + half;
        int z = (int)playerPos.z + half;

        if (x > terrainSize || z > terrainSize)
            return null;

        int i = (z * terrainSize) + x;
        Biome biome = terrainInfo.ChosenBiomes[terrainInfo.BiomeMap[i]];
        return biome;
    }
    #endregion



    #region setup methods
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnCurrentBiomeChanged += this.Test;

        chunkHandler = GetComponent<ChunkHandler>();
        biomeHandler = GetComponent<BiomeHandler>();
        resourceHandler = GetComponent<ResourceHandler>();

        InitTerrainGeneration();
    }

    private void Test(Biome biome)
    {
        Debug.Log("Biome was changed!! The current biome is: " + biome);
    }

    private void Update()
    {
        if(chunkloading)
        {
            chunkHandler.DoChunkLoading = !chunkHandler.DoChunkLoading;
            chunkloading = false;
        }

        if (doCurrentBiomeChecks)// && should probably check if the player is moving
        {
            currentBiomeTimer += Time.deltaTime;
            if (currentBiomeTimer >= checkBiomeInterval)
            {
                CurrentBiome = GetCurrentBiome();
                currentBiomeTimer = 0;
            }
        }
    }

    //initializes all values and things needed for all terrain generations this session
    private void InitTerrainGeneration()
    {
        biomeHandler.InitBiomeBlendingMatrix();
        ReferenceManager.Instance.objectPooler.InitPools();
        terrainSize = chunkCount * chunkSize;
        PlaceInvisibleWalls();
        PickResearchStationPosition();
    }

    //measure to prevent player from falling off the terrain
    private void PlaceInvisibleWalls()
    {
        GameObject wallContainer = new GameObject("Invisible Wall Container");

        for (int i = -1; i < 2; i += 2)
        {
            GameObject wall = new GameObject("Invisible Wall");
            wall.AddComponent<BoxCollider>();
            wall.transform.localScale = new Vector3(1, 200, terrainSize);
            wall.transform.position = new Vector3(i * (terrainSize / 2), 0, 0);
            wall.transform.parent = wallContainer.transform;
        }

        for (int i = -1; i < 2; i += 2)
        {
            GameObject wall = new GameObject("Invisible Wall");
            wall.AddComponent<BoxCollider>();
            wall.transform.localScale = new Vector3(terrainSize, 200, 1);
            wall.transform.position = new Vector3(0, 0, i * (terrainSize / 2));
            wall.transform.parent = wallContainer.transform;
        }
    }

    #endregion

    public void GenerateTerrain()
    {
        //set seed
        UnityEngine.Random.InitState(ReferenceManager.Instance.seedManager.Seed());

        terrainSize = chunkCount * chunkSize;

        ReferenceManager.Instance.objectPooler.ResetPools();

        //generate the biomes
        Tuple<Biome[], NormalizedBiomeWeights[], int[], Vector2Int[,]> results = biomeHandler.GenerateBiomes(terrainSize);
        terrainInfo = new TerrainInfo(terrainSize, results.Item4, results.Item3, results.Item2, results.Item1, terrainMaterial, house, tree);

        //generate the chunks & terrain
        chunkHandler.InitChunkHandler(chunkCount, chunkSize);
        FuncTimer.TimeAction(chunkHandler.CreateTerrain, terrainInfo);
        CentreTerrain();

        //started from a co-routine with a delay
        //because moving terrain bugs out the raycasts for a little while
        StartCoroutine(PlaceResources());
    }

    IEnumerator PlaceResources()
    {
        yield return new WaitForSeconds(0.01f);

        //place resources & POIs
        resourceHandler.Init(terrainInfo);
        FuncTimer.TimeAction(resourceHandler.PlaceResources);
        FuncTimer.TimeAction(resourceHandler.PlacePointsOfInterest);

        //place fixed structures
        PlaceResearchStation();
        PlaceHouse();


        //TEMPORARY SOLUTION for player falling through the terrain
        ReferenceManager.Instance.gameManager.ResetPlayer();
    }

    private void CentreTerrain()
    {
        transform.position -= new Vector3(terrainSize / 2, 0, terrainSize / 2);
    }

    private void PickResearchStationPosition()
    {
        //source: https://discussions.unity.com/t/finding-random-position-in-torus/175282/2
        // get a random angle around the ring
        float rndAngle = UnityEngine.Random.value * 6.28f; // use radians, saves converting degrees to radians

        // determine position
        float cX = Mathf.Sin(rndAngle);
        float cZ = Mathf.Cos(rndAngle);


        Vector2 direction = new Vector2(cX, cZ);
        direction *= UnityEngine.Random.Range(researchStationSpawningMinRadius, researchStationSpawningMaxRadius);

        researchStationPos = new Vector2Int((int)direction.x, (int)direction.y);
    }

    private void PlaceResearchStation()
    {
        if (researchStation == null) return;
        Vector3 pos = new Vector3(researchStationPos.x, 100, researchStationPos.y);
        researchStation.transform.position = new Vector3(researchStationPos.x, RaycastForHeightPos(pos).y + researchStation.transform.lossyScale.y / 2, researchStationPos.y);
    }

    private void PlaceHouse()
    {
        if(house == null) return;
        Vector3 pos = new Vector3(0,100,0);
        house.transform.position = new Vector3(0, RaycastForHeightPos(pos).y + house.transform.lossyScale.y / 2, 0);
    }

    private Vector3 RaycastForHeightPos(Vector3 pos)
    {
        Vector3 result = new Vector3();
        int layer_mask = LayerMask.GetMask("Terrain");
        //Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask)
        if (Physics.Raycast(pos, Vector3.down, out RaycastHit hit, 200, layer_mask))
        {
            result = hit.point;
        }

        return result;
    }



}
