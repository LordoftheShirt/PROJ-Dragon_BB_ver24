using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

// menial comment to modify file and possibly get it pushable to main
public enum NoiseType
{
    None,
    Perlin,
    Simplex,
    DeformationSimplex,
    Plateaus
}


[CreateAssetMenu(fileName = "New Noise", menuName = "Custom/Noise")]
public class Noise : ScriptableObject
{
    public int strength;
    [Range(0f, 1f)]
    public float zoom;

    public float cutoffPoint;

    public NoiseType type;

    public float GetHeight(int x, int z)
    {
        float y = 0f;

        switch(type)
        {
            case NoiseType.None:
                break;
            case NoiseType.Perlin:
                y = Mathf.PerlinNoise((x) * zoom, (z) * zoom) * strength;
                break;
            case NoiseType.Simplex:
                y = noise.snoise(new float2(z * zoom, x * zoom)) * strength;
                break;
            case NoiseType.DeformationSimplex:

                float2 pos = new float2(x, z);
                float value = noise.srnoise(pos / 5 * 1, ReferenceManager.Instance.seedManager.Seed());
                value = value * 0.5f;// + 0.5f;
                float absValue = Mathf.Abs(value);
                absValue *= 5;
                absValue += strength / 2;
                absValue += Mathf.PerlinNoise((x) * .06f, (z) * .06f) * (strength / 4);
                if (absValue > 15f)
                {
                    //absValue = noise.snoise(new float2(z * .03f, x * .03f));
                    absValue = 1;
                }
                //float perlin = Mathf.PerlinNoise((x) * zoom, (z) * zoom) * strength;

                y = absValue; //perlin * absValue;
                break;
            case NoiseType.Plateaus:
                y = Mathf.PerlinNoise((x) * zoom, (z) * zoom) * strength;
                if (y > 20) y = 20; else if (y > 20) y = 20; else if (y > 15) y = 15; else if (y > 10) y = 10; else if (y > 5) y = 5;
                break;
        }

        if(cutoffPoint != 0 && y > cutoffPoint)
        {
            y = cutoffPoint;
        }

        return y;
    }

}
