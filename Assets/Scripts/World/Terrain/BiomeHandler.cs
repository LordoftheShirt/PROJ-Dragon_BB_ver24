using System;
using System.Threading.Tasks;
using UnityEngine;
// menial comment to modify file and possibly get it pushable to main
public class BiomeHandler : MonoBehaviour
{
    [Header("Biome Settings")]
    [Tooltip("This determines how much the biomes will blend. For no blending use 0.")]
    [Range(0, 20)]
    public int biomeBlendRadius = 5;
    public int biomeInnerRadius = 200;
    public int biomeMiddleRadius = 350;

    [Tooltip("This determines how much the terrain will be divided for biomes. A higher number gives more detail, with many smaller biome pieces added together. 8 is a solid number for this.")]
    private int voronoiGridSize;
    private int terrainSizeToVoronoiGridRatio = 125;
    private int verticesPerCell;

    [Tooltip("This adds randomness to the biome placement in regards to the distance from origo (0,0). For no added randomness use 0.")]
    public float biomePlacementRandomness = 1.5f; //added randomness to biome placement

    private Vector2Int[,] pointPositions;
    private int[,] biomes;
    private int[] biomeMap;
    private NormalizedBiomeWeights[] biomeMapBlended;
    float[,] biomeBlendingWeightMatrix;

    int terrainSize;
    int verticesLength;

    [SerializeField]
    private Biome[] possibleBiomes; //all biomes that exist
    private Biome[] chosenBiomes; //the biomes in use for the current terrain

    public void InitBiomeBlendingMatrix()
    {
        biomeBlendingWeightMatrix = new float[biomeBlendRadius * 2 + 1, biomeBlendRadius * 2 + 1];

        //looks at the biomes in a circle
        for (int a = -biomeBlendRadius; a < biomeBlendRadius + 1; a++)
        {
            for (int b = -biomeBlendRadius; b < biomeBlendRadius + 1; b++)
            {
                //using the cells distance from the midpoint to assign a weight
                //calculating distance with pythagoras
                float c = Mathf.Sqrt((a * a) + (b * b));

                if (c > biomeBlendRadius)
                    continue;

                c = c == 0 ? 1 : c; //set c = 1 if c = 0, else c = c

                float weight = 1 / c;

                biomeBlendingWeightMatrix[a + biomeBlendRadius, b + biomeBlendRadius] = weight;
            }
        }
    }


    public Tuple<Biome[], NormalizedBiomeWeights[], int[], Vector2Int[,]> GenerateBiomes(int terrainSize)
    {
        this.terrainSize = terrainSize;
        this.verticesLength = (terrainSize + 1) * (terrainSize + 1);
        voronoiGridSize = (int)(terrainSize / terrainSizeToVoronoiGridRatio);

        CreateBiomes();

        //BlendBiomes();
        BlendBiomesParallel();

        Tuple<Biome[], NormalizedBiomeWeights[], int[], Vector2Int[,]> results = new Tuple<Biome[], NormalizedBiomeWeights[], int[], Vector2Int[,]>(chosenBiomes, biomeMapBlended, biomeMap, pointPositions);

        return results;
    }

    private void ChooseBiomes()
    {
        //Should pick what biomes to use
        //but currently always picks the only 3 existing
        //in the same order

        chosenBiomes = new Biome[3];

        for (int i = 0; i < 3; i++)
        {
            //int j = Random.Range(0, possibleBiomes.Length); 
            int j = i;
            chosenBiomes[i] = possibleBiomes[j];
        }

        
    }


    //the centre points from which Biome segments will be created
    private void GenerateBiomePoints()
    {
        ChooseBiomes();

        Vector2 centre = new Vector2((voronoiGridSize / 2), (voronoiGridSize / 2));

        //solves distance favouring one side when the grid is evenly divided
        if (voronoiGridSize % 2 == 0) 
            centre -= new Vector2(0.5f, 0.5f);


        pointPositions = new Vector2Int[voronoiGridSize, voronoiGridSize];
        biomes = new int[voronoiGridSize, voronoiGridSize];
        for (int i = 0; i < voronoiGridSize; i++)
        {
            for (int j = 0; j < voronoiGridSize; j++)
            {
                //placing points randomly within the biome cells
                pointPositions[i, j] = new Vector2Int(i * verticesPerCell + UnityEngine.Random.Range(0, verticesPerCell), j * verticesPerCell + UnityEngine.Random.Range(0, verticesPerCell));

                float dist = Vector2.Distance(new Vector2(i, j), centre);

                //adding a random number to the distance to get some more randomness in the selected biomes
                dist += UnityEngine.Random.Range(-biomePlacementRandomness, biomePlacementRandomness);
                dist *= 100; //translated for an easier distance value to work with


                

                int biome = -1;
                if (dist < biomeInnerRadius)
                {
                    //biome snowfield
                    biome = 0;
                }
                else if (dist < biomeMiddleRadius)
                {
                    //biome highlands
                    biome = 2;
                }
                else
                {
                    //biome ice crystal fields
                    biome = 1;
                }

                biomes[i, j] = biome;
            }
        }
    }



    private void CreateBiomes()
    {
        biomeMap = new int[verticesLength];        
        verticesPerCell = terrainSize / voronoiGridSize;

        if (verticesPerCell <= 0)
        {
            Debug.LogWarning("Too small map for biomes");
            return;
        }

        //create voronoi noise, and place a biome index at every point
        GenerateBiomePoints();

        for (int x = 0; x <= terrainSize; x++)
        {
            for (int z = 0; z <= terrainSize; z++)
            {

                int gridX = x / verticesPerCell;
                int gridZ = z / verticesPerCell;

                float nearestDistance = Mathf.Infinity;
                Vector2Int nearestPoint = new Vector2Int();
                
                for (int a = -1; a < 2; a++)
                {
                    for (int b = -1; b < 2; b++)
                    {
                        int X = gridX + a;
                        int Z = gridZ + b;
                        if (X < 0 || Z < 0 || X >= voronoiGridSize || Z >= voronoiGridSize)
                            continue;

                        float distance = Vector2Int.Distance(new Vector2Int(x, z), pointPositions[X, Z]);
                        if (distance < nearestDistance)
                        {
                            nearestDistance = distance;
                            nearestPoint = new Vector2Int(X, Z);
                        }
                    }
                }

                int pos = x * terrainSize + z;

                if (pos >= 0 && pos < biomeMap.Length)
                    biomeMap[pos] = biomes[nearestPoint.x, nearestPoint.y];
                else
                    Debug.LogWarning("too large pos!!");
            }
        }

    }


    private void BlendBiomes()
    {
        //create temporary map with the size of the biomeMap
        NormalizedBiomeWeights[] tempBiomeMap = new NormalizedBiomeWeights[biomeMap.Length];
        biomeMapBlended = new NormalizedBiomeWeights[verticesLength];

        //go through the biome map
        for (int x = 0; x <= terrainSize; x++)
        {
            for (int z = 0; z <= terrainSize; z++)
            {
                int pos = x * terrainSize + z;

                float[] biomeWeights = new float[chosenBiomes.Length];
                float divideWeight = 0;

                //check the biome distribution around the current cell
                for (int a = -biomeBlendRadius; a < biomeBlendRadius + 1; a++)
                {
                    for (int b = -biomeBlendRadius; b < biomeBlendRadius + 1; b++)
                    {
                        if (Mathf.Abs(a) + Mathf.Abs(b) > biomeBlendRadius + 2)
                            continue;

                        int tempX = x + a;
                        int tempZ = z + b;
                        int tempPos = (tempX * terrainSize) + tempZ;

                        if (tempX < 0 || tempZ < 0 || tempPos >= biomeMap.Length)
                        {
                            continue;
                        }

                        //float weight = LinearBiomeWeight();
                        //float weight = GaussianLikeBiomeWeight(a, b);
                        float weight = GaussianLikeBiomeWeightFromMatrix(a, b);

                        int biome = biomeMap[tempPos];

                        biomeWeights[biome] += weight;
                        divideWeight += weight;

                    }
                }

                if (divideWeight == 0)
                    divideWeight = 1;

                //normalise weights
                for(int i = 0; i < biomeWeights.Length; i++)
                {
                    biomeWeights[i] /= divideWeight; 
                }


                //and save these values
                NormalizedBiomeWeights biomePercent = new NormalizedBiomeWeights(chosenBiomes.Length);
                biomePercent.weights = biomeWeights;

                if (pos >= 0 && pos < biomeMap.Length)
                    tempBiomeMap[pos] = biomePercent;
            }
        }

        biomeMapBlended = tempBiomeMap;
    }


    private void BlendBiomesParallel()
    {

        // Parallel.For(
        // 0, array.Length, i => { array[i] = array[i] * factor; });

        //create temporary map with the size of the biomeMap
        NormalizedBiomeWeights[] tempBiomeMap = new NormalizedBiomeWeights[biomeMap.Length];
        biomeMapBlended = new NormalizedBiomeWeights[verticesLength];

        //+1 because toMaxExclusive
        Parallel.For(0, terrainSize+1 , x => 
        {
            for (int z = 0; z <= terrainSize; z++)
            {
                int pos = x * terrainSize + z;

                float[] biomeWeights = new float[chosenBiomes.Length];
                float divideWeight = 0;

                //check the biome distribution around the current cell
                for (int a = -biomeBlendRadius; a < biomeBlendRadius + 1; a++)
                {
                    for (int b = -biomeBlendRadius; b < biomeBlendRadius + 1; b++)
                    {
                        if (Mathf.Abs(a) + Mathf.Abs(b) > biomeBlendRadius + 2)
                            continue;

                        int tempX = x + a;
                        int tempZ = z + b;
                        int tempPos = (tempX * terrainSize) + tempZ;

                        if (tempX < 0 || tempZ < 0 || tempPos >= biomeMap.Length)
                        {
                            continue;
                        }

                        //float weight = LinearBiomeWeight();
                        //float weight = GaussianLikeBiomeWeight(a, b);
                        float weight = GaussianLikeBiomeWeightFromMatrix(a, b);

                        int biome = biomeMap[tempPos];

                        biomeWeights[biome] += weight;
                        divideWeight += weight;

                    }
                }

                if (divideWeight == 0)
                    divideWeight = 1;

                //normalise weights
                for (int i = 0; i < biomeWeights.Length; i++)
                {
                    biomeWeights[i] /= divideWeight;
                }


                //and save these values
                NormalizedBiomeWeights biomePercent = new NormalizedBiomeWeights(chosenBiomes.Length);
                biomePercent.weights = biomeWeights;

                if (pos >= 0 && pos < biomeMap.Length)
                    tempBiomeMap[pos] = biomePercent;
            }
        });

        biomeMapBlended = tempBiomeMap;
    }

    #region biome blending modes
    private float GaussianLikeBiomeWeightFromMatrix(int a, int b)
    {
        return biomeBlendingWeightMatrix[a + biomeBlendRadius, b + biomeBlendRadius];
    }


    private float GaussianLikeBiomeWeight(int a, int b)
    {
        //pythagoras for distance
        float c = Mathf.Sqrt((a * a) + (b * b));
        c = c == 0 ? 1 : c; 

        float weight = 1 / c;
        return weight;
    }


    private float LinearBiomeWeight()
    {
        return 1;
    }

    #endregion


}
