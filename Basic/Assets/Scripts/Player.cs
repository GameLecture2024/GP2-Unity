using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [Header("2D Movement Settings")]
    [Tooltip("플레이어 이동 속도")]
    public float moveSpeed = 100f;

    [Tooltip("대각선 이동 시 속도 보정 여부")]
    public bool normalizeDiagonal = true;

    [Header("Input Action")]
    [Tooltip("WASD 입력 액션 (비워두면 자동으로 WASD가 바인딩됩니다)")]
    public InputAction moveAction;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // 탑다운 2D 이동 시 중력에 의해 아래로 떨어지지 않도록 Gravity Scale을 0으로 설정합니다.
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        // 별도의 Input Action 에셋이 없어도 바로 동작하도록 WASD 바인딩을 자동 생성합니다.
        if (moveAction == null || moveAction.bindings.Count == 0)
        {
            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
        }
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        // New Input System에서 WASD 입력값을 Vector2(X, Y)로 읽어옵니다.
        Vector2 rawInput = moveAction.ReadValue<Vector2>();
        moveInput = normalizeDiagonal ? rawInput.normalized : rawInput;
    }

    private void FixedUpdate()
    {
        // Rigidbody2D를 이용해 벽이나 장애물 충돌을 처리하며 부드럽게 이동합니다.
        rb.linearVelocity = moveInput * moveSpeed;
    }
}
