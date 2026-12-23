
using UnityEngine;

public class Movement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;

    [Header("Arena Boundaries")]
    public float minX = -8f;
    public float maxX = 8f;
    public float minZ = -5f;
    public float maxZ = 5f;

    private Rigidbody rb;

    private float horizontal;
    private float vertical;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(horizontal, 0f, vertical).normalized;
        Vector3 nextPosition = rb.position + speed * Time.fixedDeltaTime * movement;
        nextPosition.x = Mathf.Clamp(nextPosition.x, minX, maxX);
        nextPosition.z = Mathf.Clamp(nextPosition.z, minZ, maxZ);

      rb.MovePosition(nextPosition);
    }
}
