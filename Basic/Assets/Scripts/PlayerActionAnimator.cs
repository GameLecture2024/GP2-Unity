using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerActionAnimator : MonoBehaviour
{
    [Header("Stats & Movement")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float actionLockDuration = 0.4f;

    [Header("Combat")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private float attackRange = 1.4f;
    [SerializeField] private Vector2 attackBoxSize = new Vector2(1.4f, 1.2f);
    [SerializeField] private LayerMask enemyLayer;

    [Header("Visual Child (Animator 대상)")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform visualTransform;

    private int currentHealth;
    private bool isDead;
    private bool isGuarding;
    private float actionLockTimer;
    private float moveInput;
    private int facingDirection = 1;
    private string currentState;

    private Rigidbody2D rb;

    private InputAction moveAction;
    private InputAction attackAction;
    private InputAction guardAction;

    private const string ANIM_IDLE = "Idle";
    private const string ANIM_WALK = "Walk";
    private const string ANIM_ATTACK = "Attack";
    private const string ANIM_HIT = "Hit";
    private const string ANIM_DEATH = "Death";
    private const string ANIM_GUARD = "Guard";

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (visualTransform == null && animator != null)
            visualTransform = animator.transform;

        SetupInputActions();
    }

    private void SetupInputActions()
    {
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");

        attackAction = new InputAction("Attack", InputActionType.Button, "<Keyboard>/f");
        attackAction.performed += OnAttackPerformed;

        guardAction = new InputAction("Guard", InputActionType.Button, "<Keyboard>/g");
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        attackAction?.Enable();
        guardAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        attackAction?.Disable();
        guardAction?.Disable();
    }

    private void OnDestroy()
    {
        if (attackAction != null)
            attackAction.performed -= OnAttackPerformed;

        moveAction?.Dispose();
        attackAction?.Dispose();
        guardAction?.Dispose();
    }

    private void Update()
    {
        if (isDead)
        {
            moveInput = 0f;
            return;
        }

        isGuarding = guardAction.IsPressed();

        if (actionLockTimer > 0f)
        {
            actionLockTimer -= Time.deltaTime;
            moveInput = 0f;
            return;
        }

        moveInput = isGuarding ? 0f : moveAction.ReadValue<float>();

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            facingDirection = moveInput > 0f ? 1 : -1;
            FlipCharacter(facingDirection);
            ChangeAnimationState(ANIM_WALK);
        }
        else
        {
            ChangeAnimationState(ANIM_IDLE);
        }
    }

    private void FixedUpdate()
    {
        if (isDead || actionLockTimer > 0f || isGuarding)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        if (isDead || actionLockTimer > 0f) return;

        actionLockTimer = actionLockDuration;
        moveInput = 0f;
        ChangeAnimationState(ANIM_ATTACK);
        PerformAttackHitCheck();
    }

    private void PerformAttackHitCheck()
    {
        Vector2 origin = (Vector2)transform.position + Vector2.right * (facingDirection * attackRange * 0.65f);
        Collider2D[] hits = enemyLayer.value == 0
            ? Physics2D.OverlapBoxAll(origin, attackBoxSize, 0f)
            : Physics2D.OverlapBoxAll(origin, attackBoxSize, 0f, enemyLayer);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            if (hit.TryGetComponent<SideViewMonster>(out SideViewMonster monster))
            {
                monster.TakeDamage(attackDamage, facingDirection);
            }
        }
    }

    public void TakeDamage(int damage, int knockbackDir = 0)
    {
        if (isDead) return;

        if (isGuarding)
        {
            actionLockTimer = actionLockDuration * 0.7f;
            ChangeAnimationState(ANIM_GUARD);
            if (knockbackDir != 0)
                rb.AddForce(new Vector2(knockbackDir * 2f, 0f), ForceMode2D.Impulse);
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            actionLockTimer = actionLockDuration;
            ChangeAnimationState(ANIM_HIT);
            if (knockbackDir != 0)
                rb.AddForce(new Vector2(knockbackDir * 3.5f, 1.5f), ForceMode2D.Impulse);
        }
    }

    private void Die()
    {
        isDead = true;
        moveInput = 0f;
        rb.linearVelocity = Vector2.zero;
        ChangeAnimationState(ANIM_DEATH);
    }

    private void FlipCharacter(int dir)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (dir < 0 ? -1f : 1f);
        transform.localScale = scale;
    }

    private void ChangeAnimationState(string newState)
    {
        if (animator == null) return;
        if (currentState == newState && newState != ANIM_ATTACK && newState != ANIM_HIT && newState != ANIM_GUARD)
            return;

        animator.Play(newState, 0, 0f);
        currentState = newState;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        int dir = facingDirection == 0 ? 1 : facingDirection;
        Vector3 origin = transform.position + Vector3.right * (dir * attackRange * 0.65f);
        Gizmos.DrawWireCube(origin, attackBoxSize);
    }
}
