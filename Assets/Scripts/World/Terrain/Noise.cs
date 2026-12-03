using Unity.Mathematics;
using UnityEngine;

// menial comment to modify file and possibly get it pushable to main
public enum NoiseType
{
    None,
    Perlin,
    Simplex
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
        }

        if(cutoffPoint != 0 && y > cutoffPoint)
        {
            y = cutoffPoint;
        }

        return y;
    }

}
