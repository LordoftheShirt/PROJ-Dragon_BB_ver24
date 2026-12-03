using System.Collections.Generic;
using UnityEngine;

// menial comment to modify file and possibly get it pushable to main
public class SeedManager : MonoBehaviour
{
    [SerializeField]
    private int seed;
    private int minSeedValue = 0;
    private int maxSeedValue = 10000;
    private List<int> previousSeeds = new List<int>();

    public int Seed()
    {
        return seed;
    }

    public void NewSeed()
    {
        seed = UnityEngine.Random.Range(minSeedValue, maxSeedValue);

        //safety precaution
        if (previousSeeds.Count >= maxSeedValue)
        {
            Debug.Log("All available seeds have been used. Clearing seed list.");
            previousSeeds.Clear();
        }

        //if seed has already been used, pick a new one
        if (previousSeeds.Contains(seed))
        {
            Debug.Log("Seed: " + seed + " has already been used, picking a new one.");
            NewSeed();
            return;
        }
        previousSeeds.Add(seed);
    }
}
