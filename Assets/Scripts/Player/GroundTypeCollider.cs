using StarterAssets;
using UnityEngine;

public class GroundTypeCollider : MonoBehaviour
{
    private static GroundTypeCollider _hasControl;

    [SerializeField] private Vector3 size;
    [SerializeField] private int groundType;
    private FirstPersonController _player;

    private bool _inside;

    private void Start()
    {
        _player = FirstPersonController.Instance;
    }

    private void LateUpdate()
    {
        Vector3 p = _player.transform.position;

        Vector3 half = size / 2f;
        Vector3 min = transform.position - half;
        Vector3 max = transform.position + half;

        bool inside = p.x >= min.x && p.x <= max.x &&
            p.y >= min.y && p.y <= max.y &&
            p.z >= min.z && p.z <= max.z;

        if (inside != _inside && (_hasControl == null || _hasControl == this))
        {
            _inside = inside;

            if (_inside)
            {
                GroundTypeManager.Set(groundType);
                _hasControl = this;
            }
            else
            {
                GroundTypeManager.SetDefault();
                _hasControl = null;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, size);
    }
}
