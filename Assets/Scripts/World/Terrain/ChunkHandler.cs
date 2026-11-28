using System.Collections;
using UnityEngine;

public class ChunkHandler : MonoBehaviour
{
    //mock buttons
    public bool generateChunks;
    public bool activateChunkLoading;
    public bool newSeed;

    //chunk loader/unloader
    [SerializeField]
    GameObject dummyPlayer;
    float activationDistance = 100f;
    float checkInterval = 1f;


    //terrain settings
    public int terrainSize = 20;

    private GameObject[,] chunks;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateChunks();
    }

    // Update is called once per frame
    void Update()
    {
        if(generateChunks)
        {
            GenerateChunks();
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

    void GenerateChunks()
    {
        ClearChunks();

        chunks = new GameObject[terrainSize,terrainSize];
        for (int x = 0; x < terrainSize; x++) 
        { 
            for(int z = 0; z < terrainSize; z++)
            {
                GameObject obj = new GameObject("Chunk (" + x + ", " + z + ")");
                obj.AddComponent<Chunk>();
                obj.GetComponent<Chunk>().InitChunk(x, z);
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
