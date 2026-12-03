using System;
using System.Collections;
using UnityEngine;

// menial comment to modify file and possibly get it pushable to main
public class ChunkHandler : MonoBehaviour
{
    //chunk loader/unloader
    float activationDistance = 100f;
    float checkInterval = 1f;
    float timer;

    private GameObject[,] chunks;
    private int chunkCount;
    private int chunkSize;

    private bool doChunkLoading;

    public bool DoChunkLoading
    {
        get { return doChunkLoading; }
        set { doChunkLoading = value; }
    }

    // Update is called once per frame
    void Update()
    {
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

    public void InitChunkHandler(int chunkCount, int chunkSize)
    {
        this.chunkCount = chunkCount;
        this.chunkSize = chunkSize;
    }


    public void CreateTerrain(TerrainInfo terrainInfo)
    {
        if (chunkCount <= 0)
        {
            Debug.LogWarning("ChunkCount is too small on " + this.gameObject.name + " it needs to be larger than 0.");
            return;
        }

        System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
        Debug.Log("Generating chunks...");
        stopwatch.Start();

        //create seed
        UnityEngine.Random.InitState(ReferenceManager.Instance.seedManager.Seed());

        GenerateChunks(terrainInfo);

        stopwatch.Stop();
        Debug.Log("Chunk-generation finished.\nTime taken to generate chunks: " + (stopwatch.Elapsed));
        stopwatch.Reset();
    }

    void GenerateChunks(TerrainInfo terrainInfo)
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

}
