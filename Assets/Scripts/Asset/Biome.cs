using UnityEngine;
// menial comment to modify file and possibly get it pushable to main

[CreateAssetMenu(fileName = "New Biome", menuName = "Custom/Biome")]
 public class Biome : ScriptableObject
 {
    public int chanceForScrapMetal;
    public int chanceForPlanks;
    public int chanceForFabric;
    public int chanceForMagnets;
    public int chanceForElectronics;
    public int chanceForThermalCrystals;

    public Noise noise;
    public Color vfxColor;

    public float temperatureMultiplier;
    public int musicStyle;

    public Biome()
    { }

    public int GetTotal()
    {
        return chanceForScrapMetal + chanceForPlanks
            + chanceForFabric + chanceForMagnets
            + chanceForElectronics + chanceForThermalCrystals;
    }


    public float GetNoise(int x, int y)
    {
        return noise.GetHeight(x,y);
    }

 }
