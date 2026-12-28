using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class SideViewMonster : MonoBehaviour
{
    [Header("Monster Stats")]
    [SerializeField] private int maxHealth = 75;
    [SerializeField] private float moveSpeed = 2.2f;
    [SerializeField] private float detectRange = 8f;
    [SerializeField] private float attackRange = 1.35f;

    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 15;
    [SerializeField] private float attackCooldown = 1.6f;
    [SerializeField] private float windupDelay = 0.35f;

    private int currentHealth;
    private float attackTimer;
    private float stunTimer;
    private bool isPreparingAttack;
    private float windupTimer;

    private Transform playerTransform;
    private PlayerActionAnimator playerAction;
    private Rigidbody2D rb;
    private Renderer[] renderers;
    private Color[] originalColors;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        renderers = GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].material.HasProperty("_BaseColor"))
                originalColors[i] = renderers[i].material.GetColor("_BaseColor");
            else if (renderers[i].material.HasProperty("_Color"))
                originalColors[i] = renderers[i].material.color;
        }
        currentHealth = maxHealth;
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerAction = playerObj.GetComponent<PlayerActionAnimator>();
        }
    }

    private void Update()
    {
        if (playerTransform == null || (playerAction != null && playerAction.IsDead))
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (attackTimer > 0f) attackTimer -= Time.deltaTime;

        if (stunTimer > 0f)
        {
            stunTimer -= Time.deltaTime;
            return;
        }

        float distanceX = playerTransform.position.x - transform.position.x;
        float absDist = Mathf.Abs(distanceX);
        int dir = distanceX >= 0f ? 1 : -1;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * dir;
        transform.localScale = scale;

        if (isPreparingAttack)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            windupTimer -= Time.deltaTime;
            SetTint(Color.yellow);

            if (windupTimer <= 0f)
            {
                isPreparingAttack = false;
                attackTimer = attackCooldown;
                ResetColor();

                if (absDist <= attackRange + 0.3f && playerAction != null)
                    playerAction.TakeDamage(attackDamage, dir);
            }
            return;
        }

        if (absDist <= attackRange)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (attackTimer <= 0f)
            {
                isPreparingAttack = true;
                windupTimer = windupDelay;
            }
        }
        else if (absDist <= detectRange)
        {
            rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    public void TakeDamage(int damage, int hitDirection)
    {
        currentHealth = Mathf.Max(0, currentHealth - damage);
        stunTimer = 0.25f;
        isPreparingAttack = false;

        SetTint(Color.white);
        Invoke(nameof(ResetColor), 0.12f);

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(hitDirection * 3f, 1.5f), ForceMode2D.Impulse);

        if (currentHealth <= 0)
            Destroy(gameObject, 0.15f);
    }

    private void SetTint(Color c)
    {
        foreach (Renderer r in renderers)
        {
            if (r == null) continue;
            if (r.material.HasProperty("_BaseColor"))
                r.material.SetColor("_BaseColor", c);
            if (r.material.HasProperty("_Color"))
                r.material.color = c;
        }
    }

    private void ResetColor()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            if (renderers[i].material.HasProperty("_BaseColor"))
                renderers[i].material.SetColor("_BaseColor", originalColors[i]);
            if (renderers[i].material.HasProperty("_Color"))
                renderers[i].material.color = originalColors[i];
        }
    }
}
