using System;
using System.Collections;
using UnityEngine;

// menial comment to modify file and possibly get it pushable to main
public class ChunkHandler : MonoBehaviour
{
    //mock buttons
    public bool generateChunks;
    public bool doChunkLoading;
    public bool newSeed;
    public bool placeResources;


    [SerializeField]
    private BiomeHandler biomeHandler;
    [SerializeField]
    private ResourceHandler resourceHandler;

    //chunk loader/unloader
    float activationDistance = 100f;
    float checkInterval = 1f;
    float timer;
    public bool generatingTerrain;


    //terrain settings
    public int chunkCount = 20;
    public int chunkSize = 50;
    private int terrainSize; //terrain size = (chunkCount * chunkSize)

    private GameObject[,] chunks;
    TerrainInfo terrainInfo;
    [SerializeField]
    Material terrainMaterial;
    [SerializeField]
    GameObject house;
    [SerializeField]
    GameObject tree;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateTerrain();
        PlaceInvisibleWalls();
    }

    // Update is called once per frame
    void Update()
    {

        if (generateChunks)
        {
            CreateTerrain();
            generateChunks = false;
        }

        if (newSeed)
        {
            ReferenceManager.Instance.seedManager.NewSeed();
            newSeed = false;
        }
        if (placeResources)
        {
            resourceHandler.Init(terrainInfo);
            resourceHandler.PlaceResources();
            resourceHandler.PlacePointsOfInterest();
            placeResources = false;
        }

        if (doChunkLoading)
        {
            timer += Time.deltaTime;
            if (timer >= checkInterval)
            {
                LoadUnloadChunks();
                timer = 0;
            }
        }


    }

    private void CentreTerrain()
    {
        transform.position -= new Vector3(terrainSize / 2, 0, terrainSize / 2);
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

    void CreateTerrain()
    {
        if (chunkCount <= 0)
        {
            Debug.LogWarning("ChunkSize is too small on " + this.gameObject.name + " it needs to be larger than 0.");
            return;
        }

        System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
        Debug.Log("Generating chunks...");
        stopwatch.Start();

        //create seed
        UnityEngine.Random.InitState(ReferenceManager.Instance.seedManager.Seed());

        terrainSize = (chunkCount * chunkSize);
        Tuple<Biome[], NormalizedBiomeWeights[], int[], Vector2Int[,]> results = biomeHandler.GenerateBiomes(terrainSize);
        terrainInfo = new TerrainInfo(terrainSize, results.Item4, results.Item3, results.Item2, results.Item1, terrainMaterial, house, tree);


        GenerateChunks();
        CentreTerrain();


        stopwatch.Stop();
        Debug.Log("Chunk-generation finished.\nTime taken to generate chunks: " + (stopwatch.Elapsed));
        stopwatch.Reset();
    }

    void GenerateChunks()
    {
        ClearChunks();

        chunks = new GameObject[chunkCount, chunkCount];
        for (int x = 0; x < chunkCount; x++)
        {
            for (int z = 0; z < chunkCount; z++)
            {
                GameObject obj = new GameObject("Chunk (" + x + ", " + z + ")");
                obj.AddComponent<Chunk>();
                obj.GetComponent<Chunk>().InitChunk(terrainInfo, chunkSize, x, z);
                obj.transform.parent = gameObject.transform;
                obj.layer = LayerMask.NameToLayer("Terrain");
                chunks[x, z] = obj;
            }
        }
    }

    void ClearChunks()
    {
        if (chunks == null) return;
        foreach (GameObject obj in chunks)
        {
            Destroy(obj);
        }
    }


    //REFERENCE: https://www.youtube.com/watch?v=QJOi8Jyn5ck
    private void LoadUnloadChunks()
    {
        if (ReferenceManager.Instance.player == null) return;

        foreach (GameObject chunk in chunks)
        {
            float distToPlayer = Vector3.Distance(ReferenceManager.Instance.player.transform.position, chunk.transform.position);

            if (distToPlayer <= activationDistance)
            {
                chunk.SetActive(true);
            }
            else
            {
                chunk.SetActive(false);
            }
        }
    }


    private Biome GetCurrentBiome()
    {
        Vector3 playerPos = ReferenceManager.Instance.player.transform.position;
        int half = (terrainSize / 2);
        int x = (int)playerPos.x + half;
        int z = (int)playerPos.z + half;

        if (x > terrainSize || z > terrainSize)
            return null;

        int i = (z * terrainSize) + x;
        Biome biome = terrainInfo.ChosenBiomes[terrainInfo.BiomeMap[i]];
        Debug.Log("Current biome: " + terrainInfo.ChosenBiomes[terrainInfo.BiomeMap[i]]);
        return biome;
    }


}
