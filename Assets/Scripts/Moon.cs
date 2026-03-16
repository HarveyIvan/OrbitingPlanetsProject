using UnityEngine;

public class Moon : CelestialBody
{
    [Header("Moon Orbit Settings")]
    public Planet targetPlanet;
    public float orbitForce = 8f;
    public float initialSideVelocity = 6f;
    public float stabilizationSpeed = 2f;

    private bool hasStartedOrbit = false;

    protected override void Awake()
    {
        base.Awake();

        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;
        }
    }

    void Start()
    {
        if (targetPlanet != null && rb != null)
        {
            // Give the moon an initial sideways push
            Vector3 toPlanet = (targetPlanet.transform.position - transform.position).normalized;
            Vector3 sideDirection = Vector3.Cross(toPlanet, Vector3.up).normalized;

            rb.linearVelocity = sideDirection * initialSideVelocity;
            hasStartedOrbit = true;
        }
    }

    void FixedUpdate()
    {
        if (!hasStartedOrbit || targetPlanet == null || rb == null)
            return;

        // Pull the moon toward the planet
        Vector3 gravityDirection = targetPlanet.GetGravityDirection(transform.position);
        rb.AddForce(gravityDirection * orbitForce, ForceMode.Force);

        // Stabilize the moon's speed slightly using Lerp
        Vector3 currentVelocity = rb.linearVelocity;
        float currentSpeed = currentVelocity.magnitude;

        if (currentSpeed > 0.01f)
        {
            Vector3 desiredVelocity = currentVelocity.normalized * initialSideVelocity;
            rb.linearVelocity = Vector3.Lerp(currentVelocity, desiredVelocity, stabilizationSpeed * Time.fixedDeltaTime);
        }
    }
}