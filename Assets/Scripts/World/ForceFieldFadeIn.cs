using UnityEngine;

public class ForceFieldFadeIn : Singleton<ForceFieldFadeIn>
{
    [SerializeField] private Renderer targetRenderer;
    //[SerializeField] private float closeOpacity = 1f;
    //[SerializeField] private float farOpacity = 0;
    [SerializeField] private float appearDistance = 20f;
    //[SerializeField] private float minDistance = 2f;

    [SerializeField] private Sprite distancePromptIcon;
    private static readonly int OpacityID = Shader.PropertyToID("_Opacity");
    private Material mat;
    private Collider[] colliders;

    [SerializeField] private bool promptCurrentlyActive = false;
    [SerializeField] private bool chargerSuitObtained = false;

    private void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        if (targetRenderer != null)
            mat = targetRenderer.material;

        colliders = GetComponentsInChildren<Collider>();
    }


    private void Update()
    {
        if (ReferenceManager.Instance == null || ReferenceManager.Instance.player == null || mat == null || colliders.Length == 0)
            return;

        Vector3 playerPos = ReferenceManager.Instance.player.transform.position;
        float closestDistance = GetClosestDistance(playerPos);

        ShieldPrompt(closestDistance);
    }

    private void ShieldPrompt(float closestDistance)
    {
        if (closestDistance < appearDistance)
        {
            //Debug.Log("in range: " + closestDistance);
            if (promptCurrentlyActive)
                return;

            Debug.Log("activated: " + closestDistance);
            promptCurrentlyActive = true;

            if(!chargerSuitObtained)
                AdditionalButtonPrompt.Appear(distancePromptIcon, "A suit of sorts is needed to pass through this shield...");
            else
                AdditionalButtonPrompt.Appear(distancePromptIcon, "The forcefield can no longer hold me back.");
        }
        else
        {
            //Debug.Log("too far: " + closestDistance);
            if (!promptCurrentlyActive)
                return;

            Debug.Log("deactivated: " + closestDistance);
            promptCurrentlyActive = false;
            AdditionalButtonPrompt.Disappear();
        }
    }

    private void ForceFieldFadeFromDistance()
    {
        /*
        if (closestDistance > appearDistance)
        {
            if (targetRenderer.enabled)
            {
                targetRenderer.enabled = false;
                mat.SetFloat(OpacityID, farOpacity);
            }
            return;
        }


        if (!targetRenderer.enabled)
            targetRenderer.enabled = true;

        float t = Mathf.InverseLerp(minDistance, appearDistance, closestDistance);
        float currentOpacity = Mathf.Lerp(closeOpacity, farOpacity, t);

        mat.SetFloat(OpacityID, currentOpacity); */
    }

    private float GetClosestDistance(Vector3 point)
    {
        float minSqrDist = float.MaxValue;

        for (int i = 0; i < colliders.Length; i++)
        {
            if (!colliders[i].enabled) continue;

            Vector3 closestPoint = colliders[i].ClosestPoint(point);
            float sqrDist = (closestPoint - point).sqrMagnitude;

            if (sqrDist < minSqrDist)
                minSqrDist = sqrDist;
        }

        return Mathf.Sqrt(minSqrDist);
    }

    public void TurnOffColliders()
    {
        chargerSuitObtained = true;
        int layerIndex = LayerMask.NameToLayer("Player");

        foreach (var col in colliders)
        {
            // Bitwise OR (|=) adds the layer to existing exclusions;
            col.excludeLayers |= (1 << layerIndex);
        }
    }


    public void AddExcludedLayer(string layerName)
    {

    }

}
