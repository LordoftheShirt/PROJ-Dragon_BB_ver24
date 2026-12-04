using UnityEngine;

public class PickupableObject : MonoBehaviour, IInteractable
{
    public Item item;
    public Blueprint blueprint;
    Inventory inv;

    private void Awake()
    {
        inv = Inventory.Instance;
    }

    public void Interact()
    {
        //if item
        if (item != null )
        {
            //try to add item 
            if(inv.AddItem(item, 1))
            {
                //if succeded
                CompletePickup();
            }
            else
            {
                NotifyInventoryFull();
            }
        }
        //else should be bp
        else if(blueprint != null ) 
        {
            inv.UnlockBlueprint(blueprint);
            CompletePickup();
        }
        else
            Debug.LogWarning("Object " + name + " was neither an Item nor a Blueprint. Can't handle the type!");

    }


    public string GetDescription()
    {
        string name;
        if (item != null) name = item.Name;
        else name = "???";
        return "Pick up " + name;
    }

    private void NotifyInventoryFull()
    {
        //tell the player inventory is full with some kind of effekt or animation
    }

    private void CompletePickup()
    {
        Destroy(gameObject);
    }
}
