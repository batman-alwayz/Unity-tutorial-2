
using UnityEngine;
using UnityEngine.InputSystem;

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
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            horizontal = vertical = 0f;
            return;
        }

        horizontal = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
                   - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
        vertical = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
                 - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
    }

    void FixedUpdate()
    {
        if (Stage2Game.Instance != null && Stage2Game.Instance.IsGameOver) return;
        Vector3 movement = new Vector3(horizontal, 0f, vertical).normalized;
        Vector3 nextPosition = rb.position + speed * Time.fixedDeltaTime * movement;
        nextPosition.x = Mathf.Clamp(nextPosition.x, minX, maxX);
        nextPosition.z = Mathf.Clamp(nextPosition.z, minZ, maxZ);

        rb.MovePosition(nextPosition);
    }
}
