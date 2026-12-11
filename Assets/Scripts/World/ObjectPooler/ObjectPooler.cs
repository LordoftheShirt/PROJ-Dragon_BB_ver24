using UnityEngine;

//Contains and handles the objects that get instantiated
public class ObjectPooler : MonoBehaviour
{
    [SerializeField]
    private int initCount = 50; //how many should be initialized at start/first...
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

    #endregion

    //Creates the arrays with objects to be used
    public void InitPools() 
    {
        grassPool = new Pool(grass, initCount);
        treePool = new Pool(tree, initCount);
    }

    //Makes all items in the pools inactive
    public void ResetPools()
    {
        grassPool.ResetPool();
        treePool.ResetPool();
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
                result = grassPool.UseItem();
                break;
            case "tree":
            case "Tree":
                result = treePool.UseItem();
                break;
            default:
                Debug.LogError($"Did not find a pool with object of type: {type}");
                break;
        }
        return result;
    }
     
}
