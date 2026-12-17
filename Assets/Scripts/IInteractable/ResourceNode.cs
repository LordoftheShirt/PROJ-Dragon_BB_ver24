//using Mono.Cecil;
using System;
using Unity.VisualScripting;
using UnityEngine;

public class ResourceNode : MonoBehaviour, IInteractable
{
    [SerializeField] private int resourceMin = 1;
    [SerializeField] private int resourceMax = 5;
    [SerializeField] private int maxResourceAmountPerCluster = 10;

    private int resourceAmount = 100;
    private ResourceType resourceType;

    private void Awake()
    {
        ReferenceManager.Instance.mapManager.AddMapObject(gameObject);
    }

    public void SetResourceType(ResourceType newResourceType, int newResourceAmount)
    {
        resourceType = newResourceType;
        resourceAmount = newResourceAmount;
    }

    public int CollectResource(int amount)
    {
        int collectedAmount = Mathf.Min(amount, resourceAmount);
        resourceAmount -= collectedAmount;
        //resourceType.AddResourceAmmount(collectedAmount); // flytta till spelaren
        return collectedAmount;
    }

    public virtual void Interact()
    {
        Debug.Log("Interacted with resource!");
        //kan ändra ettan till en stat på spelaren
        Inventory.Instance.AddResource(resourceType, CollectResource(1));

        if(resourceType == ResourceType.Crystal)
            TaskEventBus.Publish(TaskEventType.FindCrystals);

        if (resourceType == ResourceType.Tech)
            TaskEventBus.Publish(TaskEventType.FindElectronics);

        if(resourceType == ResourceType.Wood)
            TaskEventBus.Publish(TaskEventType.FindWood);


        if (resourceAmount <= 0)
        {
            //move to seperate function ---
            ParticleSystem particleSystem = gameObject.GetComponentInChildren<ParticleSystem>();

            if (particleSystem)
                particleSystem.Play();

            //hide mesh
            transform.GetChild(0).gameObject.SetActive(false);
            gameObject.GetComponent<Collider>().enabled = false;
            //---

            Destroy(gameObject,0.8f); 
        }
        else if (gameObject.TryGetComponent<SquashAndStretch>(out SquashAndStretch comp))
            comp.Animate();
    }

    public virtual ResourceType GetResourceType() { return resourceType; }

    public virtual string GetDescription() { return "Collect Resource " + resourceType.GetDisplayString(); }

    public virtual int GetResourceMin() { return resourceMin; }

    public virtual int GetResourceMax() { return resourceMax; }

    public int GetMaxResourceAmountPerCluster() { return maxResourceAmountPerCluster; }

}
