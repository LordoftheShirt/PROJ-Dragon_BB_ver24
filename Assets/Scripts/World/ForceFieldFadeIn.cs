using UnityEngine;

public class ForceFieldFadeIn : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private float closeOpacity = 1f;
    [SerializeField] private float farOpacity = 0;
    [SerializeField] private float appearDistance = 20f;
    [SerializeField] private float minDistance = 2f;

    private static readonly int OpacityID = Shader.PropertyToID("_Opacity");
    private Material mat;
    private Collider[] colliders;

    private void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        if (targetRenderer != null)
            mat = targetRenderer.material;

        colliders = GetComponentsInChildren<Collider>();
    }


    private void FixedUpdate()
    {
        if (ReferenceManager.Instance == null || ReferenceManager.Instance.player == null || mat == null || colliders.Length == 0)
            return;

        Vector3 playerPos = ReferenceManager.Instance.player.transform.position;
        float closestDistance = GetClosestDistance(playerPos);

        /*
        if (closestDistance > appearDistance)
        {
            if (targetRenderer.enabled)
            {
                targetRenderer.enabled = false;
                mat.SetFloat(OpacityID, farOpacity);
            }
            return;
        } */

        /*
        if (!targetRenderer.enabled)
            targetRenderer.enabled = true; */

        float t = Mathf.InverseLerp(minDistance, appearDistance, closestDistance);
        float currentOpacity = Mathf.Lerp(closeOpacity, farOpacity, t);

        mat.SetFloat(OpacityID, currentOpacity);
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
        foreach (var col in colliders)
        {
            col.enabled = false;
        }
    }

}
