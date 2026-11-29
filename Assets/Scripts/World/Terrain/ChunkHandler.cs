using System;
using System.Collections;
using UnityEngine;

public class ChunkHandler : MonoBehaviour
{
    //mock buttons
    public bool generateChunks;
    public bool activateChunkLoading;
    public bool newSeed;


    [SerializeField]
    private BiomeHandler biomeHandler;

    //chunk loader/unloader
    [SerializeField]
    GameObject dummyPlayer;
    float activationDistance = 100f;
    float checkInterval = 1f;


    //terrain settings
    public int chunkCount = 20;
    public int chunkSize = 50;
    private int terrainSize; //terrain size = (chunkCount * chunkSize)

    private GameObject[,] chunks;
    private NormalizedBiomeWeights[] biomeMap; //with blended biomes
    private Biome[] chosenBiomes;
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
    }

    // Update is called once per frame
    void Update()
    {
        if(generateChunks)
        {
            CreateTerrain();
            generateChunks = false;
        }

        if(activateChunkLoading)
        {
            StartCoroutine(LoadChunks());
            activateChunkLoading = false;
        }

        if(newSeed)
        {
            ReferenceManager.Instance.seedManager.NewSeed();
            newSeed = false;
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

        terrainSize = (chunkCount * chunkSize);
        Tuple<Biome[], NormalizedBiomeWeights[]> results = biomeHandler.GenerateBiomes(terrainSize);
        chosenBiomes = results.Item1;
        biomeMap = results.Item2;

        GenerateChunks();

        stopwatch.Stop();
        Debug.Log("Chunk-generation finished.\nTime taken to generate chunks: " + (stopwatch.Elapsed));
        stopwatch.Reset();
    }

    void GenerateChunks()
    {
        ClearChunks();

        chunks = new GameObject[chunkCount,chunkCount];
        for (int x = 0; x < chunkCount; x++) 
        { 
            for(int z = 0; z < chunkCount; z++)
            {
                GameObject obj = new GameObject("Chunk (" + x + ", " + z + ")");
                obj.AddComponent<Chunk>();
                obj.GetComponent<Chunk>().InitChunk(new TerrainInfo(terrainSize,biomeMap,chosenBiomes,terrainMaterial,house,tree), chunkSize, x, z);
                obj.transform.parent = gameObject.transform;
                obj.layer = LayerMask.NameToLayer("Terrain");
                chunks[x,z] = obj;
            }
        }
    }

    void ClearChunks()
    {
        if (chunks == null) return;
        foreach(GameObject obj in chunks)
        {
            Destroy(obj);
        }
    }


    //REFERENCE: https://www.youtube.com/watch?v=QJOi8Jyn5ck
    private void LoadUnloadChunks()
    {
        if (dummyPlayer == null) return;

        foreach(GameObject chunk in chunks)
        {
            float distToPlayer = Vector3.Distance(dummyPlayer.transform.position, chunk.transform.position);
        
            if(distToPlayer <= activationDistance)
            {
                chunk.SetActive(true);
            }
            else
            {
                chunk.SetActive(false);
            }
        }
    }

    IEnumerator LoadChunks()
    {
        while(true)
        {
            LoadUnloadChunks();
            yield return new WaitForSeconds(checkInterval);
        }
    }
}
