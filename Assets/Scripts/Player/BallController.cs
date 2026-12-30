using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class BallController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float acceleration = 22f;
    [SerializeField] private float maxSpeed = 12f;
    [SerializeField] private float jumpImpulse = 7f;
    [SerializeField] private float airControl = 0.35f;
    [SerializeField] private float groundDrag = 1.8f;

    private Rigidbody body;
    private Vector2 moveInput;
    private Transform cameraTransform;
    private bool jumpQueued;

    public void Initialize(Transform cameraTarget)
    {
        cameraTransform = cameraTarget;
    }

    public void SetMoveInput(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);
    public void QueueJump() => jumpQueued = true;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.angularDamping = 0.15f;
        body.maxAngularVelocity = 30f;
    }

    private void FixedUpdate()
    {
        Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * moveInput.y + right * moveInput.x;
        float control = IsGrounded() ? 1f : airControl;
        body.AddForce(direction * acceleration * control, ForceMode.Acceleration);

        Vector3 horizontal = new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z);
        if (horizontal.magnitude > maxSpeed)
        {
            horizontal = horizontal.normalized * maxSpeed;
            body.linearVelocity = new Vector3(horizontal.x, body.linearVelocity.y, horizontal.z);
        }

        body.linearDamping = IsGrounded() ? groundDrag : 0.15f;

        if (jumpQueued && IsGrounded())
            body.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);

        jumpQueued = false;
    }

    private bool IsGrounded()
    {
        return Physics.SphereCast(transform.position, 0.48f, Vector3.down, out _, 0.62f);
    }
}
