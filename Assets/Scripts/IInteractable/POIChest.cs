using DG.Tweening;
using FMODUnity;
using QuickOutline;
using UnityEngine;

public class POIChest : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform chestRoof;
    private bool hasInteracted = false;

    [SerializeField] GameObject blueprintObject;
    [SerializeField] GameObject itemObject;

    [SerializeField]
    public Item[] possibleItems;
    [SerializeField] EventReference openSfx;

    private Blueprint blueprint;
    private Item item;

    public Blueprint Blueprint
    {
        get { return blueprint; }
    }

    private void Awake()
    {
        ReferenceManager.Instance.mapManager.AddMapObject(gameObject);
    }

    public void SetBlueprint(Blueprint blueprint)
    {
        this.blueprint = blueprint;
        SetObject();

    }

    public void SetItem(Item item)
    {
        this.item = item;
        SetObject();

    }

    private void SetObject()
    {
        GameObject obj = Instantiate(blueprint == null ? itemObject : blueprintObject, transform.position + new Vector3(0,0.3f,0), Quaternion.Euler(new Vector3(0,90,0)),transform);
        PickupableObject po = obj.GetComponent<PickupableObject>();
        po.item = item;
        po.blueprint = blueprint;

        if(item != null)
        {
            obj.GetComponent<MeshFilter>().sharedMesh = item.GetItemComponent<PickupableComponent>().Mesh;
            //obj.GetComponent<MeshCollider>().sharedMesh = item.GetItemComponent<PickupableComponent>().Mesh;
        }
    }


    public void Interact()
    {
        if(!hasInteracted)
        {
            hasInteracted = true;
            chestRoof.DOKill();
            chestRoof.DOLocalRotateQuaternion(Quaternion.Euler(-180, 0, 0), 1).SetEase(Ease.OutSine).SetUpdate(true);

            RuntimeManager.PlayOneShot(openSfx, transform.position);

            DeActivate();

            /*
            Inventory inv = Inventory.Instance;

            if(item != null)
                inv.AddItem(item, 1);

            if(blueprint != null )
            {
                //get blueprint
                Inventory.BlueprintsUnlocked.Add(blueprint);
            }*/

            TaskEventBus.Publish(TaskEventType.FindPOI);
        }
    }


    public string GetDescription()
    {
        return "Open chest";
    }

    private void DeActivate()
    {
        gameObject.GetComponent<Outline>().OutlineMode = Outline.Mode.OutlineHidden;
        gameObject.GetComponent<BoxCollider>().enabled = false;
        Destroy(this);
    }
}
