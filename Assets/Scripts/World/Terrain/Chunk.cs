using UnityEngine;
using UnityEngine.UIElements;

public class Chunk : MonoBehaviour
{
    //position in chunk grid
    private int chunkX;
    private int chunkZ;

    private Mesh mesh;
    private Vector3[] vertices;
    private int[] triangles;
    private int size = 50;

    Vector2[] uvs;
    Color[] colors;


    public void InitChunk(int chunkX, int chunkZ)
    {
        this.chunkX = chunkX;
        this.chunkZ = chunkZ;

        gameObject.AddComponent<MeshFilter>();
        gameObject.AddComponent<MeshCollider>();
        gameObject.AddComponent<MeshRenderer>().material = new Material(Shader.Find("Shader Graphs/BasicTerrainLitShaderGraph"));
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
        
        CreateChunk();
    }

    private void CreateChunk()
    {
        CreateMeshShape();
        CreateTriangles();
        AssignUVs();
        UpdateMesh();
        PlaceChunk();
    }

    private void CreateMeshShape()
    {
        //offset used to look at the right part of the noise texture
        float offsetX = chunkX * size;
        float offsetZ = chunkZ * size;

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
                //set the height for each vertice
                float y = Mathf.PerlinNoise((x + offsetX + newNoise) * .01f, (z + offsetZ + newNoise) * .01f) * 25;

                vertices[i] = new Vector3(x, y, z );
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

                //placeholder color currently used
                colors[i] = new Color(0.2f, 0.2f, 0.2f, 0.5f);

                i++;
            }
        }
    }

    private void UpdateMesh()
    {
        mesh.Clear();
        //mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; //la till för att man ska kunna ha 1000 i storlek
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
}
