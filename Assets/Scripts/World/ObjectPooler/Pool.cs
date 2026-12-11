using System;
using Unity.VisualScripting;
using UnityEngine;

public class Pool
{
    private GameObject[] item; //make this into an array for versions of an object!!!
    private GameObject[] items;
    private GameObject unusedContainer;
    private int currentUnusedIndex; //keeps track of from which index in the items array lies unused items

    private readonly int poolIncreaseFactor; //how much the pool should increase each time it needs to increase

    //baseInitCount = the count which the grassObjects array is instantiated with at the start
    public Pool(string name, GameObject[] item, int baseInitCount)
    {
        poolIncreaseFactor = (int)baseInitCount/2;
        this.item = item;
        this.items = new GameObject[baseInitCount];
        unusedContainer = new GameObject($"Unused {name} Pool Items");
        currentUnusedIndex = 0;
        InitItems();
    }

    private void InitItems()
    {
        for(int i = 0; i < items.Length; i++)
        {
            items[i] = GameObject.Instantiate(item[UnityEngine.Random.Range(0,item.Length)], Vector3.zero, Quaternion.identity,unusedContainer.transform);
        }
    }

    private void IncreasePoolSize()
    {
        GameObject[] temp = new GameObject[items.Length];
        Array.Copy(items, 0, temp, 0, temp.Length);
        items = new GameObject[temp.Length + poolIncreaseFactor];
        Array.Copy(temp,0,items,0,temp.Length);
        FillIncreasedPool(temp.Length);
    }

    private void FillIncreasedPool(int fromIndex)
    {
        for (int i = fromIndex; i < items.Length;i++)
        {
            GameObject item = GameObject.Instantiate(this.item[UnityEngine.Random.Range(0, this.item.Length)], Vector3.zero, Quaternion.identity,unusedContainer.transform);
            item.SetActive(false);
            items[i] = item;
        }
    }

    public GameObject UseItem()
    {
        if(currentUnusedIndex >= items.Length)
        {
            //size of pool/array is too small
            IncreasePoolSize();
        }

        GameObject result = items[currentUnusedIndex];
        result.SetActive(true);


        currentUnusedIndex++;

        return result;
    }

    public void ResetPool()
    {
        foreach(GameObject item in items)
        {
            item.transform.parent = unusedContainer.transform;
            item.SetActive(false);
        }
        currentUnusedIndex = 0;
    }
}
