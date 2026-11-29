using UnityEngine;

public class TerrainInfo 
{
    private int terrainSize; //length of one size of the terrain
    private int centerPoint; //centre of the terrain
    private int houseSize = 6;
    private NormalizedBiomeWeights[] biomeMap;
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
    public NormalizedBiomeWeights[] BiomeMap
    {
        get { return biomeMap; }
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
    public TerrainInfo(int size, NormalizedBiomeWeights[] map, Biome[] biomes, Material mat, GameObject house, GameObject tree)
    {
        terrainSize = size;
        centerPoint = terrainSize / 2;
        biomeMap = map;
        chosenBiomes = biomes;
        material = mat;
        this.house = house;
        this.tree = tree;
    }
}
