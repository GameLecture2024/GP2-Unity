using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Car : MonoBehaviour
{
    [Header("Movement & Jump Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Fuel & Items")]
    public float currentFuel = 100f;
    public float maxFuel = 100f;
    public float fuelRefillAmount = 30f;
    public int drumCount = 0;

    [Header("Car Parts")]
    public Top topPart;
    public Bottom bottomPart;
    public Window windowPart;
    public BackWheel backWheelPart;
    public FrontWheel frontWheelPart;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction jumpAction;

    private float moveInput;
    private int groundContactCount = 0;
    private bool IsGrounded => groundContactCount > 0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // 좌우 이동 인풋 액션 자동 생성 (A/D, 좌/우 화살표)
        moveAction = new InputAction("Move", type: InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");

        // 점프 인풋 액션 자동 생성 (Space, W, 위쪽 화살표)
        jumpAction = new InputAction("Jump", type: InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Keyboard>/w");
        jumpAction.AddBinding("<Keyboard>/upArrow");
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        jumpAction?.Enable();
        if (jumpAction != null)
        {
            jumpAction.performed += OnJumpPerformed;
        }
    }

    private void OnDisable()
    {
        if (jumpAction != null)
        {
            jumpAction.performed -= OnJumpPerformed;
        }
        moveAction?.Disable();
        jumpAction?.Disable();
    }

    private void OnDestroy()
    {
        moveAction?.Dispose();
        jumpAction?.Dispose();
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        // 땅(Ground 또는 Object)에 닿아 있고 이동 가능 상태일 때 점프
        if (IsGrounded && moveSpeed > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate()
    {
        // 물리 기반 좌우 이동 (중력 및 점프 Y속도 유지)
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<float>();
        bool isMoving = Mathf.Abs(moveInput) > 0.01f && moveSpeed > 0f;

        // 각 부품의 흔들림 및 회전 효과 업데이트
        if (topPart != null) topPart.TopMove(isMoving);
        if (bottomPart != null) bottomPart.Shake(isMoving);
        if (windowPart != null) windowPart.WindowMove(isMoving);
        if (backWheelPart != null) backWheelPart.BackWheelMove(moveInput, moveSpeed);
        if (frontWheelPart != null) frontWheelPart.FrontWheelMove(moveInput, moveSpeed);
    }

    // Ground 또는 Object 태그를 가진 바닥에 닿았을 때 착지 판정
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Object"))
        {
            groundContactCount++;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Object"))
        {
            groundContactCount = Mathf.Max(0, groundContactCount - 1);
        }
    }

    // 연료통 및 드럼통 트리거 충돌 획득
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. 태그로 구분할 경우 ("Fuel", "Drum") 또는 이름에 포함될 경우 모두 지원
        if (other.CompareTag("Fuel") || other.gameObject.name.Contains("Fuel"))
        {
            currentFuel = Mathf.Min(maxFuel, currentFuel + fuelRefillAmount);
            Debug.Log($"연료통 획득! 현재 연료: {currentFuel}/{maxFuel}");
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Drum") || other.gameObject.name.Contains("Drum"))
        {
            drumCount++;
            Debug.Log($"드럼통 획득! 총 드럼통 개수: {drumCount}");
            Destroy(other.gameObject);
        }
    }
}
