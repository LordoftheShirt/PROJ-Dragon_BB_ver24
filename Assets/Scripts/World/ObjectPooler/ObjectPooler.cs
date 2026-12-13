using UnityEngine;

//Contains and handles the objects that get instantiated
public class ObjectPooler : MonoBehaviour
{
    [SerializeField]
    private int initCount = 250; //how many should be initialized at start/first...
                                //could be useful if each pool had it's own initCounter...


    //Make a pool for every object that should be instantiated
    #region Pool variables
    [Header("Grass settings")]
    [SerializeField]
    private GameObject[] grass;
    Pool grassPool;

    [Header("Tree settings")]
    [SerializeField]
    private GameObject[] tree;
    Pool treePool;

    [Header("Stone settings")]
    [SerializeField]
    private GameObject[] stone;
    Pool stonePool;

    [Header("Crystal settings")]
    [SerializeField]
    private GameObject[] crystal;
    Pool crystalPool;

    #endregion

    //Creates the arrays with objects to be used
    public void InitPools() 
    {
        if(grass != null && grass.Length >= 1) 
            grassPool = new Pool("grass", grass, initCount);
        if (tree != null && tree.Length >= 1)
            treePool = new Pool("tree", tree, initCount);
        if (stone != null && stone.Length >= 1)
            stonePool = new Pool("stone", stone, initCount);
        if (crystal != null && crystal.Length >= 1)
            crystalPool = new Pool("crystal", crystal, initCount);
    }

    //Makes all items in the pools inactive
    public void ResetPools()
    {
        grassPool?.ResetPool();
        treePool?.ResetPool();
        stonePool?.ResetPool();
        crystalPool?.ResetPool();
    }

    //Picks an unused item of specified type
    //from its pool, and returns it.
    //Returns null as a sentinel when specified type
    //doesn't exist or isn't found.
    public GameObject GetFromPool(string type)
    {
        GameObject result = null;
        switch (type)
        {
            case "grass":
            case "Grass":
                    result = grassPool?.UseItem();
                break;
            case "tree":
            case "Tree":
                    result = treePool?.UseItem();
                break;
            case "stone":
            case "Stone":
                    result = stonePool?.UseItem();
                break;
            case "crystal":
            case "Crystal":
                    result = crystalPool?.UseItem();
                break;
            default:
                Debug.LogError($"Did not find a pool with object of type: {type}");
                break;
        }
        return result;
    }
     
}
