//using Mono.Cecil;
//using System;
//using System.Collections;
//using System.ComponentModel;
//using Unity.Burst;
//using Unity.Collections;
//using Unity.Jobs;
//using Unity.Jobs.LowLevel.Unsafe;
//using Unity.Mathematics;
//using UnityEditor.PackageManager;
using UnityEngine;

//[BurstCompile]
public class ResourceClusterSpawner : MonoBehaviour
{
    [SerializeField] private float spawnRadius = 30f;
    [SerializeField] private float clusterRadius = 15f;

    private int maxResourceAmount;
    private int layer_mask;

    private ResourceNode tempResource;

    private void Start()
    {
        layer_mask = LayerMask.GetMask("Terrain");
    }

    public void SpawnResourceClusterWithSpecificResource(ResourceType[] resourcesToSpawn, Vector3 centerPosition, Transform parent)
    {
        foreach(ResourceType type in resourcesToSpawn)
        {
            //SpawnResourceClusterJob spawnJob = new SpawnResourceClusterJob
            //{
            //    resourcePrefab = ReferenceManager.Instance.resourceNodePrefabs[(int)type].gameObject,
            //    resourceType = type,
            //    centerPosition = centerPosition,
            //    maxResourceAmount = -1,
            //    clusterRadius = clusterRadius
            //};
            //// Schedule the job to run in parallel
            //JobHandle jobHandle = spawnJob.Schedule(ReferenceManager.Instance.resourceNodePrefabs[(int)type].GetMaxResourceAmountPerCluster(), 1);
            //jobHandle.Complete();

            SpawnAResourceCluster(centerPosition, type);
        }
    }

    private void SpawnAResourceCluster(Vector3 centerPosition, ResourceType resourceType)
    { 
        //Selects position
        Vector2 randomPosition = UnityEngine.Random.insideUnitCircle * spawnRadius;

        //Sets the spawn position of cluster
        Vector3 clusterSpawnPosition = centerPosition + new Vector3(randomPosition.x, 0f, randomPosition.y);

        //Ucomment if we use old system ---------------
        //ResourceCluster resourceCluster = Instantiate(ReferenceManager.Instance.resourceClusterPrefab, clusterSpawnPosition, Quaternion.identity);
        //resourceCluster.
        SpawnResources(ReferenceManager.Instance.resourceNodePrefabs[(int)resourceType], resourceType, clusterSpawnPosition);
        //---------------------------------------------
    }

    #region Old resource cluster spawning system
    //----------------------------------Start of resource cluster script--------------------------------------------
    
    public void SpawnResources(ResourceNode resourcePrefab, ResourceType resourceType, Vector3 centerPosition)
    {
        Vector3 spawnPosition;

        //Sets to sentinel value
        maxResourceAmount = -1;

        do
        {
            //Selects position
            Vector2 randomPosition = UnityEngine.Random.insideUnitCircle * clusterRadius;
            //Calculates position
            spawnPosition = centerPosition + new Vector3(randomPosition.x, 0, randomPosition.y);
            //Resetts Y cordinate
            spawnPosition = new Vector3(spawnPosition.x, -100, spawnPosition.z);

            tempResource = Instantiate(resourcePrefab, spawnPosition, Quaternion.identity);

            SetResourcePositionAndRotation(tempResource.transform);

            if (maxResourceAmount == -1)
                maxResourceAmount = tempResource.GetMaxResourceAmountPerCluster();

            SetResourceStats(tempResource, resourceType, UnityEngine.Random.Range(tempResource.GetResourceMin(), tempResource.GetResourceMax() + 1));

        }
        while (maxResourceAmount >= 0);
    }

    private void SetResourcePositionAndRotation(Transform resource)
    {
        if (Physics.Raycast(new Vector3(resource.position.x, 100, resource.position.z), Vector3.down, out RaycastHit hitInfo, 200, layer_mask))
        {
            resource.rotation = Quaternion.FromToRotation(Vector3.up, hitInfo.normal) * Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
            resource.position = new Vector3(resource.position.x, hitInfo.point.y, resource.position.z);
            resource.SetParent(hitInfo.transform);
        }
    }

    private void SetResourceStats(ResourceNode resource, ResourceType resourceType, int addedResourceAmount)
    {
        resource.SetResourceType(resourceType, addedResourceAmount);

        maxResourceAmount -= addedResourceAmount;
    }
    
    //----------------------------------End of resource cluster script---------------------------------------------

    #endregion
}


//////Job implementation
//[BurstCompile]
//struct SpawnResourceClusterJob : IJobParallelFor
//{
//    [Unity.Collections.ReadOnly] public GameObject resourcePrefab;
//    [Unity.Collections.ReadOnly] public ResourceType resourceType;
//    [Unity.Collections.ReadOnly] public float3 centerPosition;
//    [Unity.Collections.ReadOnly] public int maxResourceAmount;
//    [Unity.Collections.ReadOnly] public float clusterRadius;

//    public void Execute(int i)
//    {

//        int layer_mask = LayerMask.GetMask("Terrain");
//        Vector3 spawnPosition;

//        ////Sets to sentinel value
//        maxResourceAmount = -1;

//        do
//        {
//            //Selects position
//            Vector2 randomPosition = UnityEngine.Random.insideUnitCircle * clusterRadius;

//            spawnPosition = centerPosition + new float3(randomPosition.x, 0, randomPosition.y);

//            if (Physics.Raycast(new float3(spawnPosition.x, 100, spawnPosition.z), Vector3.down, out RaycastHit hitInfo, 200, layer_mask))
//            {

//                spawnPosition = new float3(spawnPosition.x, hitInfo.point.y, spawnPosition.z);

//                GameObject resource = resourcePrefab;
//                resource.transform.position = spawnPosition;
//                resource.transform.SetParent(hitInfo.transform);
//                resource.transform.rotation = Quaternion.FromToRotation(Vector3.up, hitInfo.normal) * Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);

//                if (maxResourceAmount == -1)
//                    maxResourceAmount = resource.GetComponent<ResourceNode>().GetMaxResourceAmountPerCluster();

//                SetResourceStats(resource, resourceType, UnityEngine.Random.Range(resource.GetComponent<ResourceNode>().GetResourceMin(), resource.GetComponent<ResourceNode>().GetResourceMax() + 1));
//            }
//        }
//        while (maxResourceAmount >= 0);
//    }

//    private void SetResourceStats(GameObject resource, ResourceType resourceType, int addedResourceAmount)
//    {
//        resource.GetComponent<ResourceNode>().SetResourceType(resourceType, addedResourceAmount);

//        maxResourceAmount -= addedResourceAmount;
//    }
//}