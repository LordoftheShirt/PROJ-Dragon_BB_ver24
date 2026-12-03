using UnityEngine;

// menial comment to modify file and possibly get it pushable to main
public class TerrainInfo 
{
    private int terrainSize; //length of one size of the terrain
    private int centerPoint; //centre of the terrain
    private int houseSize = 6;
    private Vector2Int[,] pointPositions;
    private int[] biomeMap;
    private NormalizedBiomeWeights[] biomeMapNormalized;
    private Biome[] chosenBiomes;
    private Material material;

    private GameObject house;
    private GameObject tree;

    public int TerrainSize
    {
        get { return terrainSize; }
    }

    public int CenterPoint
    {
        get { return centerPoint; }
    }

    public int HouseSize
    {
        get { return houseSize; }
    }
    public Vector2Int[,] PointPositions
    {
        get { return pointPositions; }
    }
    public int[] BiomeMap
    { 
        get { return biomeMap; } 
    }

    public NormalizedBiomeWeights[] BiomeMapNormalized
    {
        get { return biomeMapNormalized; }
    }

    public Biome[] ChosenBiomes
    {
        get { return chosenBiomes; }
    }

    public Material Material 
    { 
        get { return material; } 
    }

    public GameObject House
    {
        get { return house; }
    }
    public GameObject Tree
    { 
        get { return tree; } 
    }
    public TerrainInfo(int size, Vector2Int[,] biomePoints,int[] biomeMap,NormalizedBiomeWeights[] map, Biome[] biomes, Material mat, GameObject house, GameObject tree)
    {
        terrainSize = size;
        centerPoint = terrainSize / 2;
        pointPositions = biomePoints;
        this.biomeMap = biomeMap;
        biomeMapNormalized = map;
        chosenBiomes = biomes;
        material = mat;
        this.house = house;
        this.tree = tree;
    }
}
