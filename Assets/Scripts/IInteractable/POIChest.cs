using DG.Tweening;
using UnityEngine;

public class POIChest : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform chestRoof;
    private bool hasInteracted = false;

    [SerializeField]
    public Item[] possibleItems;
    private Blueprint blueprint;
    private Item item;

    public void SetBlueprint(Blueprint blueprint)
    {
        this.blueprint = blueprint;
    }

    public void SetItem(Item item)
    {
        this.item = item;
    }


    public void Interact()
    {
        if(!hasInteracted)
        {
            hasInteracted = true;
            chestRoof.DOKill();
            chestRoof.DOLocalRotateQuaternion(Quaternion.Euler(-180, 0, 0), 1).SetEase(Ease.OutSine).SetUpdate(true);

            Inventory inv = Inventory.Instance;

            if(item != null)
                inv.AddItem(item, 1);

            if(blueprint != null )
            {
                //get blueprint
            }

        }
    }


    public string GetDescription()
    {
        return "Open chest";
    }
}
