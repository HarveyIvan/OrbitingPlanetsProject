using UnityEngine;

public class Planet : CelestialBody
{
    [Header("Planet Settings")]
    public float influenceRadius = 10f;

    protected override void Awake()
    {
        base.Awake();

        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }
    }

    public Vector3 GetGravityDirection(Vector3 moonPosition)
    {
        return (transform.position - moonPosition).normalized;
    }

    public float GetDistanceToBody(Vector3 otherPosition)
    {
        return Vector3.Distance(transform.position, otherPosition);
    }
}