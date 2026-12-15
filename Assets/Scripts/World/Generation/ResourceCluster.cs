//using Mono.Cecil;
//using UnityEditor.PackageManager;
//using DG.Tweening;
//using Mono.Cecil;
using UnityEngine;

public class ResourceCluster : MonoBehaviour
{
    [SerializeField] private float clusterRadius = 15f;

    private int maxResourceAmount;
    private static int layer_mask;

    private void Start()
    {
        if(layer_mask  == 0)
            layer_mask = LayerMask.GetMask("Terrain");
    }

    public void SpawnResources(ResourceNode resourcePrefab, ResourceType resourceType)
    {
        Vector3 spawnPosition;

        maxResourceAmount = -1;

        do
        {
            //Selects position
            Vector2 randomPosition = Random.insideUnitCircle * clusterRadius;

            spawnPosition = transform.position + new Vector3(randomPosition.x, 0, randomPosition.y);


            spawnPosition = new Vector3(spawnPosition.x, -100 , spawnPosition.z);

            ResourceNode resource = Instantiate(resourcePrefab, spawnPosition, Quaternion.identity);
            SetResourceStats(resource, resourceType, Random.Range(resource.GetResourceMin(), resource.GetResourceMax() + 1));

            PlaceResource(resource.gameObject);

            if (maxResourceAmount == -1)
                maxResourceAmount = resource.GetMaxResourceAmountPerCluster();
        }
        while (maxResourceAmount >= 0);
        
        Destroy(gameObject);
    }

    public void PlaceResource(GameObject resource)
    {
        if (Physics.Raycast(new Vector3(resource.transform.position.x, 100, resource.transform.position.z), Vector3.down, out RaycastHit hitInfo, 200, layer_mask))
        {
            resource.transform.position = new Vector3(resource.transform.position.x, hitInfo.point.y, resource.transform.position.z);
            resource.transform.rotation = Quaternion.FromToRotation(Vector3.up, hitInfo.normal) * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        }
    }


    private void SetResourceStats(ResourceNode resource, ResourceType resourceType, int addedResourceAmount)
    {
        resource.SetResourceType(resourceType, addedResourceAmount);

        maxResourceAmount -= addedResourceAmount;
    }
}

