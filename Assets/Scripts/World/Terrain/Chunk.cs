using System.Threading.Tasks;
using UnityEngine;

// menial comment to modify file and possibly get it pushable to main
public class Chunk : MonoBehaviour
{
    //position in chunk grid
    private int chunkX;
    private int chunkZ;

    //offset used to look at the right part of the noise texture
    private int chunkOffsetX;
    private int chunkOffsetZ;

    //chunk & mesh information
    private Mesh mesh;
    private Vector3[] vertices;
    private int[] triangles;
    private int size;

    private Vector2[] uvs;
    private Color[] colors;

    private TerrainInfo terrainInfo;
    private bool isCentreChunk = false;

    private float[,] heightMap;

    private GameObject treeContainer;
    private GameObject decorContainer;



    public void InitChunk(TerrainInfo t, int chunkSize, int chunkX, int chunkZ)
    {
        terrainInfo = t;

        this.size = chunkSize;
        this.chunkX = chunkX;
        this.chunkZ = chunkZ;

        heightMap = new float[(size +1),(size +1)];

        chunkOffsetX = chunkX * size;
        chunkOffsetZ = chunkZ * size;

        treeContainer = new GameObject("Tree Container");
        treeContainer.transform.parent = this.transform;

        decorContainer = new GameObject("Decor Container");
        decorContainer.transform.parent = this.transform;

        gameObject.AddComponent<MeshFilter>();
        gameObject.AddComponent<MeshCollider>();
        gameObject.AddComponent<MeshRenderer>().material = terrainInfo.Material;// new Material(Shader.Find("Shader Graphs/BasicTerrainLitShaderGraph"));
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
        
        CreateChunk();
    }

    private bool IsCentreChunk()
    {
        if(terrainInfo.CenterPoint >= chunkOffsetX && terrainInfo.CenterPoint <= chunkOffsetX + size
            && terrainInfo.CenterPoint >= chunkOffsetZ && terrainInfo.CenterPoint <= chunkOffsetZ + size)
        {
            return true;
        }
        return false;
    }

    private void CreateChunk()
    {
        isCentreChunk = IsCentreChunk();

        CreateMeshShape();
        CreateTriangles();
        AssignUVs();
        UpdateMesh();
        PlaceChunk();
        PlaceTrees();
        PlaceGrass();
    }

    private void CreateMeshShape()
    {
        //getting the current seed from the referenceManager
        int seed = ReferenceManager.Instance.seedManager.Seed();

        UnityEngine.Random.InitState(seed);
        //adds offset to the noise to get a new terrain look with every seed
        int newNoise = UnityEngine.Random.Range(0, 10000);

        vertices = new Vector3[(size + 1) * (size + 1)];

        for (int i = 0, z = 0; z <= size; z++)
        {
            for (int x = 0; x <= size; x++)
            {
                int pos = ((z + chunkOffsetZ) * terrainInfo.TerrainSize) + x + chunkOffsetX;

                float y = 0;
                for(int c = 0; c < terrainInfo.ChosenBiomes.Length; c++) 
                {
                    y += (terrainInfo.BiomeMapNormalized[pos].weights[c] * terrainInfo.ChosenBiomes[c].GetNoise(x+ chunkOffsetX + newNoise, z + chunkOffsetZ + newNoise));
                }

                vertices[i] = new Vector3(x, y, z );
                heightMap[z,x] = y;
                i++;
            }
        }


    }

    //REFERENCE: https://www.youtube.com/watch?v=64NblGkAabk
    private void CreateTriangles()
    {
        // 6 verts are used to create a square (which is 2 triangels)

        triangles = new int[size * size * 6];
        int vert = 0;
        int tris = 0;

        //loop through rows and create the triangles
        for (int z = 0; z < size; z++)
        {
            for (int x = 0; x < size; x++)
            {
                triangles[tris + 0] = vert + 0;
                triangles[tris + 1] = vert + size + 1;
                triangles[tris + 2] = vert + 1;
                triangles[tris + 3] = vert + 1;
                triangles[tris + 4] = vert + size + 1;
                triangles[tris + 5] = vert + size + 2;

                vert++;
                tris += 6;
            }
            vert++;
        }
    }

    private void AssignUVs()
    {
        colors = new Color[vertices.Length];
        uvs = new Vector2[vertices.Length];

        for (int i = 0, z = 0; z <= size; z++)
        {
            for (int x = 0; x <= size; x++)
            {
                uvs[i] = new Vector2((float)x / size, (float)z / size);

                
                int pos = ((z + chunkOffsetZ) * terrainInfo.TerrainSize) + (x + chunkOffsetX);
                NormalizedBiomeWeights bp = terrainInfo.BiomeMapNormalized[pos];
                //This is a crude implementation and only allows for using 3 different biomes (4 if alpha is also used)
                //The aim is to change this to something that allows for a larger number of biomes
                if (bp != null)
                    colors[i] = new Color(bp.weights[0], bp.weights[1], bp.weights[2],0.5f);


                i++;
            }
        }
    }

    private void UpdateMesh()
    {
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();

        mesh.uv = uvs;
        mesh.colors = colors;
        GetComponent<MeshCollider>().sharedMesh = mesh;
    }

    //place the chunk where it should sit
    private void PlaceChunk()
    {
        transform.position = new Vector3(chunkX * size, 0, chunkZ * size);
    }


    private void PlaceTrees()
    {
        if (terrainInfo.Tree == null)
        {
            Debug.LogWarning("The Object to place 'objToPlace' on " + this.gameObject.name + " is NULL! It needs a gameobject to have anything to place.");
            return;
        }

        int centerPoint = terrainInfo.CenterPoint;
        int houseSize = terrainInfo.HouseSize;

        
        for (int i = 0, z = 0; z <= size; z++)
        {
            for (int x = 0; x <= size; x++)
            {
                if(isCentreChunk)
                {
                    //if trying to place tree in the house zone
                    if (x >= centerPoint - houseSize
                        && x <= centerPoint + houseSize
                        && z >= centerPoint - houseSize
                        && z <= centerPoint + houseSize)
                    {
                        i++;
                        continue;
                    }
                }


                
                float perlin = Mathf.PerlinNoise((x + chunkOffsetX) * .3f, (z + chunkOffsetZ) * .3f);
                int pos = ((z + chunkOffsetZ) * terrainInfo.TerrainSize) + (x + chunkOffsetX);

                if (terrainInfo.BiomeMapNormalized[pos].weights[0] == 1)
                {
                    if (perlin < 0.09f)
                    {
                        Instantiate(terrainInfo.Tree, transform.position + vertices[i] + new Vector3(UnityEngine.Random.Range(-0.8f, 0.8f), UnityEngine.Random.Range(-0.3f, 0.3f), UnityEngine.Random.Range(-0.8f, 0.8f)), terrainInfo.Tree.transform.rotation, treeContainer.transform);
                    }
                }
                
                i++;
            }
        }
    }

    private void PlaceGrass()
    {
        for (int i = 0, z = 0; z <= size; z++)
        {
            for (int x = 0; x <= size; x++)
            {
                int chance = UnityEngine.Random.Range(0, 100);

                int pos = ((z + chunkOffsetZ) * terrainInfo.TerrainSize) + (x + chunkOffsetX);
                float weight = terrainInfo.BiomeMapNormalized[pos].weights[0];

                if (weight > 0.5f)
                {
                    if (chance % 17 == 0)
                    {
                        Instantiate(ReferenceManager.Instance.decorationPrefabs[0],  new Vector3(x + (chunkX * size), heightMap[z,x],z+ (chunkZ * size)), transform.rotation * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), decorContainer.transform);
                    }
                }

                i++;
            }
        }
    }

}
