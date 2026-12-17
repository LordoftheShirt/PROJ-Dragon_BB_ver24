//using Mono.Cecil;
//using NUnit.Framework;
using System;
using System.Collections.Generic;
//using System.Threading;
//using System.Threading.Tasks;
using UnityEngine;

// menial comment to modify file and possibly get it pushable to main
public class ResourceHandler : MonoBehaviour
{
    //FOR RESOURCES
    private ResourceClusterSpawner resourceClusterSpawner;
    private TerrainInfo terrainInfo;

    //FOR POINTS OF INTEREST
    [SerializeField]
    private GameObject POI;
    [SerializeField] 
    private List<Blueprint> lockedBlueprints = new();
    private List<Blueprint> spawnedBlueprints = new();
    [SerializeField]
    private int poiRange = 200;
    [SerializeField]
    private int poiVariation = 20;

    private void Start()
    {
        resourceClusterSpawner = this.GetComponent<ResourceClusterSpawner>();
        if (resourceClusterSpawner == null)
            Debug.LogError("A resource cluster spawner is missing on " + gameObject.name + " fix this by adding the resourceClusterSpawner script to " + gameObject.name + "!");
    }

    public void Init(TerrainInfo terrainInfo)
    {
        this.terrainInfo = terrainInfo;
        //apply seed
        //UnityEngine.Random.InitState(ReferenceManager.Instance.seedManager.Seed());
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

        EnsureCriticalResourcesNearCentre();

        //go through the biome origin points
        foreach (Vector2Int pos in terrainInfo.PointPositions)
        {

            //skip placing resources on outer edge
            float dist = Vector2.Distance(pos, new Vector2(ReferenceManager.Instance.terrainManager.TerrainInfo.CenterPoint, ReferenceManager.Instance.terrainManager.TerrainInfo.CenterPoint));
            if (dist > 620)
            {
                //Debug.Log($"dist  {dist}");
                continue;
            }
            //create an array with the resource types that should be spawned at the current point
            int amountOfResourceClustersToSpawn = UnityEngine.Random.Range(1, 3);
            ResourceType[] resourcesToSpawn = new ResourceType[amountOfResourceClustersToSpawn];

            int i = (terrainInfo.TerrainSize * pos.y) + pos.x;
            Biome biome = terrainInfo.ChosenBiomes[terrainInfo.BiomeMap[i]];
            for (int j = 0; j < amountOfResourceClustersToSpawn; j++)
            {
                int resource = GetWeightedResource(biome);
                if (resource == -1) //SENTINEL
                { continue; }

                resourcesToSpawn[j] = (ResourceType)resource;
            }
            Vector3 vecPos = new Vector3(pos.x - terrainInfo.TerrainSize / 2, 0, pos.y - terrainInfo.TerrainSize / 2);
            resourceClusterSpawner.SpawnResourceClusterWithSpecificResource(resourcesToSpawn, vecPos, transform);
        }
    }

    private void EnsureCriticalResourcesNearCentre()
    {
        ResourceType[] criticalResourcesToSpawn = new ResourceType[2];
        criticalResourcesToSpawn[0] = ResourceType.Wood;
        criticalResourcesToSpawn[1] = ResourceType.Wood;
        resourceClusterSpawner.SpawnResourceClusterWithSpecificResource(criticalResourcesToSpawn, new Vector3(20, 20, 10), transform);

        criticalResourcesToSpawn[0] = ResourceType.Scrap;
        criticalResourcesToSpawn[1] = ResourceType.Scrap;
        resourceClusterSpawner.SpawnResourceClusterWithSpecificResource(criticalResourcesToSpawn, new Vector3(-20, 20, -10), transform);

        criticalResourcesToSpawn = new ResourceType[1];
        criticalResourcesToSpawn[0] = ResourceType.Fabric;
        resourceClusterSpawner.SpawnResourceClusterWithSpecificResource(criticalResourcesToSpawn, new Vector3(-75, 75, -10), transform);
    }

    public void PlacePointsOfInterest()
    {
        //apply seed
        UnityEngine.Random.InitState(ReferenceManager.Instance.seedManager.Seed());

        spawnedBlueprints.Clear();
        float randomAngle = 0;
        int range = 0;
        int blueprintPos = 0; //keeps track of which poi blueprints to place where
        //place poi in outer biome circles
        for (int i = 3; i < 9; i++)
        {
            blueprintPos++;
            if (i % 3 == 0)
            {
                range += poiRange;
                randomAngle = UnityEngine.Random.value * 6.28f; 
            }
            else
            {
                //add 120 degrees in radians, so the poi's are regularly spaced
                randomAngle += ((2 * Mathf.PI) / 3);
            }

            // determine position
            float cX = Mathf.Sin(randomAngle);
            float cZ = Mathf.Cos(randomAngle);

            Vector2 direction = new Vector2(cX, cZ);

            direction *= UnityEngine.Random.Range(range, range + poiVariation);
            CreatePOI(direction, SelectBlueprint(blueprintPos));
        }

        //specific code to place a singular poi in the first biome
        float x = Mathf.Sin(randomAngle);
        float z = Mathf.Cos(randomAngle);

        Vector2 dir = new Vector2(x, z);

        dir *= UnityEngine.Random.Range(poiRange / 2, poiRange / 2 + poiVariation);
        CreatePOI(dir, SelectBlueprint(0));
    }

    private Blueprint SelectBlueprint(int index)
    {
        Blueprint blueprint = null;

        if(lockedBlueprints != null)
        {
            blueprint = lockedBlueprints[index];
            if (spawnedBlueprints.Contains(blueprint))
                return null;
            spawnedBlueprints.Add(blueprint);
        }
        //if player already has unlocked this bp, keep bp as null, so the player gets an item instead
        if (Inventory.Instance.HasBlueprint(blueprint))
        {
            Debug.Log("Player already has: " +  blueprint);
            return null;
        }
            
        return blueprint;
    }

    private void CreatePOI(Vector3 dir, Blueprint bp)
    {
        Tuple<Vector3, Transform> hit = RaycastForHeightPos(new Vector3(dir.x, 200, dir.y));
        if (hit == null) return;

        Vector3 pos = hit.Item1;
        var lookPos = Vector3.zero - pos;
        lookPos.y = 0;
        Quaternion rot = Quaternion.LookRotation(lookPos) * Quaternion.Euler(0, UnityEngine.Random.Range(-45f, 45f), 0f);
        GameObject obj = Instantiate(POI, pos, rot, hit.Item2);
        POIChest script = obj.GetComponent<POIChest>();

        if (bp != null)
            script.SetBlueprint(bp);
        else
            script.SetItem(script.possibleItems[UnityEngine.Random.Range(0, script.possibleItems.Length)]);

    }


    private Tuple<Vector3, Transform> RaycastForHeightPos(Vector3 pos)
    {
        Tuple<Vector3, Transform> result = null;
        int layer_mask = LayerMask.GetMask("Terrain");

        //Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask)
        if (Physics.Raycast(pos, Vector3.down, out RaycastHit hit, 300, layer_mask))
        {
            result = new Tuple<Vector3, Transform>(hit.point, hit.transform);
        }

        return result;
    }

}
