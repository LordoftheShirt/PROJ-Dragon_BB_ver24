using FMODUnity;
using UnityEngine;

public class FlagMarker : MonoBehaviour, IInteractable
{
    private static int TIME_OFFSET_PROP = Shader.PropertyToID("_TimeOffset");

    [SerializeField] private Renderer flagPlane;
    [SerializeField] private EventReference placeSfx;
    [SerializeField] private EventReference pickupSfx;

    private void Awake()
    {
        flagPlane.material.SetFloat(TIME_OFFSET_PROP, Random.Range(0, 60));

        RuntimeManager.PlayOneShot(placeSfx, transform.position);
    }

    public void Interact()
    {
        if (ConsumablesManager.Instance.AddFlag())
        {
            RuntimeManager.PlayOneShot(pickupSfx, transform.position);

            // Successfully picked up flag
            Destroy(gameObject);
        }
    }

    public string GetDescription()
    {
        return "Recollect Flag";
    }
}
