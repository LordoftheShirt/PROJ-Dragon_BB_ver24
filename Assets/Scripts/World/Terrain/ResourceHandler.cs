using UnityEngine;

public class ResourceHandler : MonoBehaviour
{
    private GameObject resourceContainer; //holds all cluster gameobjects in the inspector (for resources)
    private ResourceClusterSpawner resourceClusterSpawner;
    private TerrainInfo terrainInfo;
    //script for triggering the placement of resources



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Init(TerrainInfo terrainInfo)
    {
        resourceClusterSpawner = this.GetComponent<ResourceClusterSpawner>();
        this.terrainInfo = terrainInfo;
    }

    int GetWeightedResource(Biome b)
    {
        int maxChance = b.GetTotal();
        int rand = UnityEngine.Random.Range(0, maxChance);

        if (rand < b.chanceForScrapMetal)
        {
            return 0;
        }
        else if (rand < b.chanceForScrapMetal + b.chanceForPlanks)
        {
            return 1;
        }
        else if (rand < b.chanceForScrapMetal + b.chanceForPlanks + b.chanceForFabric)
        {
            return 2;
        }
        else if (rand < b.chanceForScrapMetal + b.chanceForPlanks + b.chanceForFabric + b.chanceForMagnets)
        {
            return 3;
        }
        else if (rand < b.chanceForScrapMetal + b.chanceForPlanks + b.chanceForFabric + b.chanceForMagnets + b.chanceForElectronics)
        {
            return 4;
        }
        else if (rand < b.chanceForScrapMetal + b.chanceForPlanks + b.chanceForFabric + b.chanceForMagnets + b.chanceForElectronics + b.chanceForThermalCrystals)
        {
            return 5;
        }
        return -1;
    }

    public void PlaceResources()
    {
        if (resourceClusterSpawner == null)
        {
            Debug.LogError("resourceClusterSpawner on " + this.name + " is unnassigned, put the resourceclusterspawner-script on the terrain gameobject!");
            return;
        }

        Destroy(resourceContainer);
        resourceContainer = new GameObject("Resource Container");

        EnsureCriticalResourcesNearCentre();


        //go through the biome origin points
        foreach (Vector2Int pos in terrainInfo.PointPositions)
        {
            //create an array with the resource types that should be spawned at the current point
            int amountOfResourceClustersToSpawn = UnityEngine.Random.Range(1, 3);
            ResourceType[] resourcesToSpawn = new ResourceType[amountOfResourceClustersToSpawn];

            
            int i = (terrainInfo.TerrainSize * pos.y) + pos.x;
            Vector3 vecPos = new Vector3(pos.x - terrainInfo.TerrainSize / 2, 0, pos.y - terrainInfo.TerrainSize / 2);
            for (int j = 0; j < amountOfResourceClustersToSpawn; j++)
            {
                int resource = -1;

                Biome biome = terrainInfo.ChosenBiomes[terrainInfo.BiomeMap[i]];
                resource = GetWeightedResource(biome);

                if (resource == -1) //SENTINEL
                { continue; }

                resourcesToSpawn[j] = (ResourceType)resource;
            }
            resourceClusterSpawner.SpawnResourceClusterWithSpecificResource(resourcesToSpawn, vecPos, resourceContainer.transform);
        }
    }

    private void EnsureCriticalResourcesNearCentre()
    {
        ResourceType[] criticalResourcesToSpawn = new ResourceType[2];
        criticalResourcesToSpawn[0] = ResourceType.Wood;
        criticalResourcesToSpawn[1] = ResourceType.Wood;
        resourceClusterSpawner.SpawnResourceClusterWithSpecificResource(criticalResourcesToSpawn, new Vector3(20, 20, 10), resourceContainer.transform);

        criticalResourcesToSpawn[0] = ResourceType.Scrap;
        criticalResourcesToSpawn[1] = ResourceType.Scrap;
        resourceClusterSpawner.SpawnResourceClusterWithSpecificResource(criticalResourcesToSpawn, new Vector3(-20, 20, -10), resourceContainer.transform);

        criticalResourcesToSpawn = new ResourceType[1];
        criticalResourcesToSpawn[0] = ResourceType.Fabric;
        resourceClusterSpawner.SpawnResourceClusterWithSpecificResource(criticalResourcesToSpawn, new Vector3(-75, 75, -10), resourceContainer.transform);
    }

}
