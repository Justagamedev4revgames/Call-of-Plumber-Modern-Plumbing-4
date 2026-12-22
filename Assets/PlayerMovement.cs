using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [Header("First-Person Camera")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float eyeHeight = 0.7f;       // local Y of the camera inside the capsule
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float maxLookAngle = 85f;     // how far up/down you can look

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer = ~0;
    [SerializeField] private float groundCheckRadius = 0.25f;

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private Vector2 moveInput;
    private bool jumpQueued;

    private float yaw;    // left/right rotation (drives the body)
    private float pitch;  // up/down rotation (drives the camera)

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        // Make the camera a child of the player and pin it to eye height
        if (cameraTransform != null)
        {
            cameraTransform.SetParent(transform, false);
            cameraTransform.localPosition = new Vector3(0f, eyeHeight, 0f);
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

        // ESC toggles the cursor so you can click back into the editor
        if (kb.escapeKey.wasPressedThisFrame)
            Cursor.lockState = Cursor.lockState == CursorLockMode.Locked
                ? CursorLockMode.None : CursorLockMode.Locked;

        // --- Look (mouse) ---
        if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 delta = mouse.delta.ReadValue();
            yaw   += delta.x * mouseSensitivity;
            pitch -= delta.y * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);
        }

        // Apply yaw to the body, pitch to the camera
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // --- Move (WASD + arrows) ---
        float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
        float z = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
        moveInput = new Vector2(x, z).normalized;

        if (kb.spaceKey.wasPressedThisFrame) jumpQueued = true;
    }

    private void FixedUpdate()
    {
        Vector3 dir = WorldMoveDirection();
        rb.linearVelocity = new Vector3(dir.x * speed, rb.linearVelocity.y, dir.z * speed);

        if (jumpQueued)
        {
            if (IsGrounded())
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpQueued = false;
        }
    }

    // Movement is relative to where the player is facing (yaw only)
    private Vector3 WorldMoveDirection()
    {
        Vector3 fwd   = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        Vector3 right = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
        return fwd * moveInput.y + right * moveInput.x;
    }

    private bool IsGrounded()
    {
        Vector3 bottom = transform.TransformPoint(
            capsule.center - Vector3.up * (capsule.height * 0.5f));
        return Physics.CheckSphere(bottom, groundCheckRadius, groundLayer);
    }
}