using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[DisallowMultipleComponent]
public class SkyPlayerController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8.5f;
    [SerializeField] private float boostMultiplier = 1.6f;
    [SerializeField] private float acceleration = 18f;
    [SerializeField] private float deceleration = 14f;

    [Header("Pitch Tilt Visual")]
    [SerializeField] private float maxTiltAngle = 22f;
    [SerializeField] private float tiltSmoothSpeed = 10f;

    [Header("Playfield Screen Bounds")]
    [SerializeField] private Vector2 minBounds = new Vector2(-8.0f, -4.2f);
    [SerializeField] private Vector2 maxBounds = new Vector2(8.0f, 4.2f);

    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction boostAction;

    private Vector2 moveInput;
    private bool isBoosting;
    private Vector2 currentVelocity;

    public Vector2 CurrentMoveInput => moveInput;
    public bool IsBoosting => isBoosting;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        SetupInputActions();
    }

    private void SetupInputActions()
    {
        // WASD + 방향키 2D 벡터 바인딩
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        // Left Shift 또는 Space 부스트 입력
        boostAction = new InputAction("Boost", InputActionType.Button);
        boostAction.AddBinding("<Keyboard>/leftShift");
        boostAction.AddBinding("<Keyboard>/space");
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        boostAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        boostAction?.Disable();
    }

    private void OnDestroy()
    {
        moveAction?.Dispose();
        boostAction?.Dispose();
    }

    private void Update()
    {
        if (moveAction != null)
        {
            moveInput = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        }

        if (boostAction != null)
        {
            isBoosting = boostAction.IsPressed();
        }

        // 상하 이동에 따른 기체 기울기(Pitch) 연출
        float targetAngle = moveInput.y * maxTiltAngle;
        float currentAngle = transform.eulerAngles.z;
        if (currentAngle > 180f) currentAngle -= 360f;
        float smoothedAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * tiltSmoothSpeed);
        transform.rotation = Quaternion.Euler(0f, 0f, smoothedAngle);
    }

    private void FixedUpdate()
    {
        float targetSpeed = moveSpeed * (isBoosting ? boostMultiplier : 1f);
        Vector2 targetVelocity = moveInput * targetSpeed;

        float accelRate = (moveInput.sqrMagnitude > 0.01f) ? acceleration : deceleration;
        currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, accelRate * Time.fixedDeltaTime);

        Vector2 nextPosition = rb.position + currentVelocity * Time.fixedDeltaTime;
        nextPosition.x = Mathf.Clamp(nextPosition.x, minBounds.x, maxBounds.x);
        nextPosition.y = Mathf.Clamp(nextPosition.y, minBounds.y, maxBounds.y);

        rb.MovePosition(nextPosition);
    }

    public void ConfigureBounds(Vector2 min, Vector2 max)
    {
        minBounds = min;
        maxBounds = max;
    }
}
