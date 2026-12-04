using UnityEngine;

public class PhysicsTest : MonoBehaviour
{
    [SerializeField] private float jumpImpulse = 5f;
    [SerializeField] private KeyCode impulseKey = KeyCode.Space;

    private Rigidbody rb;
    private bool jumpQueued;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(impulseKey))
        {
            jumpQueued = true;
        }
    }

    private void FixedUpdate()
    {
        if (jumpQueued && rb != null && !rb.isKinematic)
        {
            rb.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
            jumpQueued = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"{gameObject.name} collided with {collision.gameObject.name}");
    }
}