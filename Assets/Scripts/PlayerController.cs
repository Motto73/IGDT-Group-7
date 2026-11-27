using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] InputActionReference moveAction;
    [SerializeField] InputActionReference jumpAction;

    [Header("Refs")]
    [SerializeField] private Transform pivot;

    [Header("Movement")]
    [SerializeField] float sensitivity = 0.2f;
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float acceleration = 30f;
    [SerializeField] float jumpForce = 7f;
    [SerializeField] float maxSlopeAngle = 50f;

    [Header("Gravity")]
    [SerializeField] float gravity = 20f;

    [Header("Ground Probe")]
    [SerializeField] float groundProbeDistance = 0.15f;
    [SerializeField] LayerMask groundMask = ~0;

    public bool IsDisabled = false;

    Rigidbody rb;
    CapsuleCollider capsule;
    Camera cam;
    float fov;
    float fovtimer;
    float aimfovtimer;
    bool isSprinting;
    public bool isAiming;

    Vector2 moveInput;
    bool jumpPressed;

    bool grounded;
    public bool Grounded { get; private set; }

    Vector3 groundNormal = Vector3.up;

    float capsuleRadius;
    float capsuleHalfHeight;

    Vector3 resetPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.useGravity = false;

        cam = GetComponentInChildren<Camera>();
        fov = cam.fieldOfView;

        capsuleRadius = capsule.radius;
        capsuleHalfHeight = capsule.height * 0.5f;

        resetPos = transform.position;
    }

    void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();

        jumpAction.action.performed += OnJump;

        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Start()
    {
        GameManager.Singleton.LocalPlayer = this;
    }

    void OnDisable()
    {
        jumpAction.action.performed -= OnJump;

        moveAction.action.Disable();
        jumpAction.action.Disable();

        Cursor.lockState = CursorLockMode.Confined;
    }

    void OnJump(InputAction.CallbackContext context)
    {
        jumpPressed = true;
    }

    void Update()
    {
        if (IsDisabled) return;

        moveInput = moveAction.action.ReadValue<Vector2>();
        HandleCamera();

        fovtimer += Time.deltaTime * (isSprinting ? 4: -4);
        fovtimer = Mathf.Clamp01(fovtimer);
        aimfovtimer += Time.deltaTime * (isAiming ? 8 : -8);
        aimfovtimer = Mathf.Clamp01(aimfovtimer);

        if (aimfovtimer > fovtimer)
            cam.fieldOfView = Mathf.Lerp(fov, fov * .5f, aimfovtimer);
        else 
            cam.fieldOfView = Mathf.Lerp(fov, fov * 1.25f, fovtimer);
    }

    void FixedUpdate()
    {
        if (IsDisabled) return;

        ProbeGround();
        Move();
        ApplyGravity();

        Grounded = grounded;

        if (jumpPressed && grounded)
        {
            Vector3 velocity = rb.linearVelocity;

            // Don't let existing downward velocity weaken the jump.
            if (velocity.y < 0f)
                velocity.y = 0f;

            rb.linearVelocity = velocity;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);

            grounded = false;
        }

        jumpPressed = false;
    }

    float cameraPitch;

    void HandleCamera()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        // Horizontal look: rotate the pivot, not the Rigidbody.
        pivot.Rotate(Vector3.up, mouseDelta.x * sensitivity, Space.Self);

        // Vertical look: rotate the camera locally.
        cameraPitch -= mouseDelta.y * sensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);

        cam.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    void ProbeGround()
    {
        Vector3 center = transform.TransformPoint(capsule.center);

        // Put the probe just above the bottom of the capsule.
        Vector3 origin = center + Vector3.down * (capsuleHalfHeight - capsuleRadius);

        float radius = capsuleRadius * 0.95f;

        if (Physics.SphereCast(
            origin,
            radius,
            Vector3.down,
            out RaycastHit hit,
            groundProbeDistance + 0.05f,
            groundMask,
            QueryTriggerInteraction.Ignore))
        {
            float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);

            if (slopeAngle <= maxSlopeAngle)
            {
                grounded = true;
                groundNormal = hit.normal;
                return;
            }
        }

        grounded = false;
        groundNormal = Vector3.up;
    }

    public void AddImpact(Vector3 vec)
    {
        rb.AddForce(vec);
    }

    void Move()
    {
        //OOB
        if(transform.position.y < -100)
        {
            rb.linearVelocity = Vector3.zero;
            transform.position = resetPos;
        }


        Vector3 wishDir =
            pivot.forward * moveInput.y +
            pivot.right * moveInput.x;

        if (wishDir.sqrMagnitude > 1f)
            wishDir.Normalize();

        Vector3 velocity = rb.linearVelocity;

        Vector3 horizontalVelocity = new Vector3(
            velocity.x,
            0f,
            velocity.z
        );

        var sprint = Keyboard.current.leftShiftKey.isPressed;
        float mod = sprint ? 2f : 1f;

        if (grounded)
        {
            wishDir = Vector3.ProjectOnPlane(wishDir, groundNormal);

            if (wishDir.sqrMagnitude > 0.001f)
                wishDir.Normalize();

            Vector3 targetVelocity = wishDir * moveSpeed * mod;

            Vector3 velocityChange = targetVelocity - horizontalVelocity;

            velocityChange = Vector3.ClampMagnitude(
                velocityChange,
                acceleration * Time.fixedDeltaTime * mod
            );

            rb.AddForce(velocityChange, ForceMode.VelocityChange);
        }
        else if (wishDir.sqrMagnitude > 0.001f)
        {
            // Air control: only accelerate in the desired direction.
            Vector3 velocityChange = wishDir * 10 * Time.fixedDeltaTime;

            rb.AddForce(velocityChange, ForceMode.VelocityChange);
        }

        isSprinting = horizontalVelocity.magnitude > 0.1f && sprint;

    }

    public void Disable()
    {
        rb.isKinematic = true;
        IsDisabled = true;
    }

    public void Enable()
    {
        rb.isKinematic = false;
        IsDisabled = false;
    }

    void ApplyGravity()
    {
        if (!grounded)
        {
            rb.AddForce(
                Vector3.down * gravity,
                ForceMode.Acceleration
            );
        }
        else if (rb.linearVelocity.y < 0f)
        {
            // Prevent the player from accumulating downward velocity
            // while standing on a surface.
            Vector3 velocity = rb.linearVelocity;
            velocity.y = 0f;
            rb.linearVelocity = velocity;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (capsule == null)
            capsule = GetComponent<CapsuleCollider>();

        if (capsule == null)
            return;

        Vector3 center = transform.TransformPoint(capsule.center);
        float halfHeight = capsule.height * 0.5f;
        float radius = capsule.radius * 0.95f;

        Vector3 origin =
            center + Vector3.down * (halfHeight - capsule.radius);

        Gizmos.color = grounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(origin, radius);
        Gizmos.DrawWireSphere(
            origin + Vector3.down * groundProbeDistance,
            radius
        );
        Gizmos.DrawLine(
            origin + Vector3.down * radius,
            origin + Vector3.down * (groundProbeDistance + radius)
        );
    }
    
    /// <summary>
    /// Determines whether the player is currently moving based on the rigidbody's linear velocity.
    /// </summary>
    /// <returns>true if the player's linear velocity is not zero; otherwise, false.</returns>
    public bool IsPlayerMoving(float tolerance)
    {
        bool moving = false;

        Vector2 absVelocity = new Vector2(Mathf.Abs(rb.linearVelocity.x), Mathf.Abs(rb.linearVelocity.z));
        absVelocity = Vector2.Normalize(absVelocity);

        bool notMoving = absVelocity.x < tolerance || absVelocity.y < tolerance;

        if (notMoving)
        {
            return moving;
        }
        else
        {
            moving = true;
        }
        return moving;
    }

    public float ChecVelocity()
    {
        if (isSprinting == true)
        {
            return 2;
        }
        else
        {
            return 1;
        }
    }
}