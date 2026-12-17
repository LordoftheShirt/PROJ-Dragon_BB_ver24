//using Mono.Cecil;
using FMODUnity;
using UnityEngine;

public class ResourceNode : MonoBehaviour, IInteractable
{
    [SerializeField] private int resourceMin = 1;
    [SerializeField] private int resourceMax = 5;
    [SerializeField] private int maxResourceAmountPerCluster = 10;

    [Space]
    [SerializeField] private EventReference collectSfx;
    [SerializeField] private EventReference collectNonDestroySfx;
    [SerializeField] private EventReference collectDestroySfx;

    private int resourceAmount = 100;
    private int resourceMaxAmount;
    private ResourceType resourceType;

    private void Awake()
    {
        ReferenceManager.Instance.mapManager.AddMapObject(gameObject);
    }

    public void SetResourceType(ResourceType newResourceType, int newResourceAmount)
    {
        resourceType = newResourceType;
        resourceAmount = newResourceAmount;
        resourceMaxAmount = resourceAmount;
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
        float pitch = 1 - (resourceAmount / resourceMaxAmount);
        //kan ändra ettan till en stat på spelaren
        Inventory.Instance.AddResource(resourceType, CollectResource(1));

        if(resourceType == ResourceType.Crystal)
            TaskEventBus.Publish(TaskEventType.FindCrystals);

        if (resourceType == ResourceType.Tech)
            TaskEventBus.Publish(TaskEventType.FindElectronics);

        if(resourceType == ResourceType.Wood)
            TaskEventBus.Publish(TaskEventType.FindWood);

        RuntimeManager.PlayOneShot(collectSfx, transform.position);

        if (resourceAmount <= 0)
        {
            RuntimeManager.PlayOneShot(collectDestroySfx, transform.position);

            //move to seperate function ---
            ParticleSystem particleSystem = gameObject.GetComponentInChildren<ParticleSystem>();

            if (particleSystem)
                particleSystem.Play();

            //hide mesh
            transform.GetChild(0).gameObject.SetActive(false);
            foreach (var c in gameObject.GetComponents<Collider>())
            {
                c.enabled = false;
            }
            //---

            Destroy(gameObject,0.8f); 
        }
        else
        {
            var inst = RuntimeManager.CreateInstance(collectNonDestroySfx);
            inst.setParameterByName("Pitch", pitch);
            inst.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position));
            inst.start();
            inst.release();

            if (gameObject.TryGetComponent(out SquashAndStretch comp))
            {
                comp.Animate();
            }
        }
    }

    public virtual ResourceType GetResourceType() { return resourceType; }

    public virtual string GetDescription() { return "Collect Resource " + resourceType.GetDisplayString(); }

    public virtual int GetResourceMin() { return resourceMin; }

    public virtual int GetResourceMax() { return resourceMax; }

    public int GetMaxResourceAmountPerCluster() { return maxResourceAmountPerCluster; }

}
