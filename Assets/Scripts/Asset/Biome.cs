using UnityEngine;

[CreateAssetMenu(fileName = "New Biome", menuName = "Custom/Biome")]
 class Biome : ScriptableObject
{
    /*
    public abstract int ChanceForScrapMetal { get; }
    public abstract int ChanceForPlanks { get; }
    public abstract int ChanceForFabric { get; }
    public abstract int ChanceForMagnets { get; }
    public abstract int ChanceForElectronics { get; }
    public abstract int ChanceForThermalCrystals { get; }

        public int GetTotal()
    {
        return ChanceForScrapMetal + ChanceForPlanks
            + ChanceForFabric + ChanceForMagnets
            + ChanceForElectronics + ChanceForThermalCrystals;
    }

    */

    public int chanceForScrapMetal;
    public int chanceForPlanks;
    public int chanceForFabric;
    public int chanceForMagnets;
    public int chanceForElectronics;
    public int chanceForThermalCrystals;

    public int GetTotal()
    {
        return chanceForScrapMetal + chanceForPlanks
            + chanceForFabric + chanceForMagnets
            + chanceForElectronics + chanceForThermalCrystals;
    }

}
