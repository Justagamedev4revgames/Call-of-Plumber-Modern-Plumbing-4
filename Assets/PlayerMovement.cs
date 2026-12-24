using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Jump Settings")]
    [SerializeField] private bool canJump = true;
    [SerializeField] private float groundCheckRadius = 0.25f;
    [SerializeField] private LayerMask groundLayer = ~0;

    [Header("First-Person Camera")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float eyeHeight = 0.7f;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float maxLookAngle = 85f;

    private Rigidbody rb;
    private CapsuleCollider capsule;

    private Vector2 moveInput;
    private bool jumpQueued;

    private float yaw;
    private float pitch;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (cameraTransform != null)
        {
            cameraTransform.SetParent(transform, false);
            cameraTransform.localPosition =
                new Vector3(0f, eyeHeight, 0f);

            yaw = transform.eulerAngles.y;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (kb == null) return;

        // Cursor toggle
        if (kb.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState =
                Cursor.lockState == CursorLockMode.Locked
                ? CursorLockMode.None
                : CursorLockMode.Locked;

            Cursor.visible =
                Cursor.lockState == CursorLockMode.None;
        }

        // Mouse look
        if (mouse != null &&
            Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 delta = mouse.delta.ReadValue();

            yaw += delta.x * mouseSensitivity;
            pitch -= delta.y * mouseSensitivity;

            pitch = Mathf.Clamp(
                pitch, -maxLookAngle, maxLookAngle);
        }

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        if (cameraTransform != null)
            cameraTransform.localRotation =
                Quaternion.Euler(pitch, 0f, 0f);

        // Movement input
        float x =
            (kb.dKey.isPressed ? 1f : 0f) -
            (kb.aKey.isPressed ? 1f : 0f);

        float z =
            (kb.wKey.isPressed ? 1f : 0f) -
            (kb.sKey.isPressed ? 1f : 0f);

        moveInput = new Vector2(x, z).normalized;

        // Jump input
        if (canJump && kb.spaceKey.wasPressedThisFrame)
            jumpQueued = true;
    }

    private void FixedUpdate()
    {
        // Horizontal movement
        Vector3 dir = WorldMoveDirection();

        rb.linearVelocity = new Vector3(
            dir.x * speed,
            rb.linearVelocity.y,
            dir.z * speed
        );

        // Jump
        if (jumpQueued)
        {
            if (canJump && IsGrounded())
            {
                rb.AddForce(
                    Vector3.up * jumpForce,
                    ForceMode.Impulse
                );
            }

            jumpQueued = false;
        }
    }

    // Movement relative to player rotation
    private Vector3 WorldMoveDirection()
    {
        Vector3 forward =
            Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

        Vector3 right =
            Quaternion.Euler(0f, yaw, 0f) * Vector3.right;

        return forward * moveInput.y +
               right * moveInput.x;
    }

    // Ground detection
    private bool IsGrounded()
    {
        Vector3 bottom = capsule.bounds.center;

        bottom.y = capsule.bounds.min.y + groundCheckRadius;

        Collider[] hits = Physics.OverlapSphere(
            bottom,
            groundCheckRadius,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider hit in hits)
        {
            // Ignore the player's own colliders
            if (hit.transform == transform ||
                hit.transform.IsChildOf(transform))
                continue;

            return true;
        }

        return false;
    }

    // Visualize ground detection in the editor
    private void OnDrawGizmosSelected()
    {
        CapsuleCollider col = GetComponent<CapsuleCollider>();

        if (col == null) return;

        Vector3 bottom = col.bounds.center;
        bottom.y = col.bounds.min.y + groundCheckRadius;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(bottom, groundCheckRadius);
    }
}