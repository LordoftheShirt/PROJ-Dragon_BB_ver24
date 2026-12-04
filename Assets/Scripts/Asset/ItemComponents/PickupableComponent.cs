using UnityEngine;

public class PickupableComponent : ItemComponent
{
    [SerializeField] Mesh mesh;

    public Mesh Mesh
    { get { return mesh; } }
}
