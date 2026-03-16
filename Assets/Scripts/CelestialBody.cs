using UnityEngine;

public abstract class CelestialBody : MonoBehaviour
{
    [Header("Common Body Settings")]
    public string bodyName;
    public float mass = 1f;
    public float gravityStrength = 1f;

    protected Rigidbody rb;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public virtual void SetupBody(string newName, float newMass, float newGravityStrength)
    {
        bodyName = newName;
        mass = newMass;
        gravityStrength = newGravityStrength;
    }
}