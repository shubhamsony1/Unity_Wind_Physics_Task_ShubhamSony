using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FallingLeaf : MonoBehaviour
{
    private Rigidbody rb;

    private DynamicWindController windController;

    [Header("Wind")]
    public float windInfluence = 2f;

    [Header("Flutter")]
    public float flutterStrength = 0.5f;

    [Header("Rotation")]
    public float rotationSpeed = 2f;

    [Header("Lifetime")]
    public float destroyAfter = 15f;

    private Vector3 randomRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        windController = FindFirstObjectByType<DynamicWindController>();

        // Random spin direction
        randomRotation = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f)
        ) * rotationSpeed;

        Destroy(gameObject, destroyAfter);
    }

    void FixedUpdate()
    {
        if (windController == null)
            return;

        // Wind direction force
        Vector3 windForce =
            windController.GetWindDirection()
            * windController.GetWindStrength()
            * windInfluence;

        // Random flutter motion
        Vector3 flutter =
            new Vector3(
                Mathf.Sin(Time.time * 3f),
                0,
                Mathf.Cos(Time.time * 2f)
            ) * flutterStrength;

        // Apply movement
        rb.AddForce(windForce + flutter);

        // Rotate leaf while falling
        rb.angularVelocity = randomRotation;
    }
}