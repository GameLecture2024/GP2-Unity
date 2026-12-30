using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class SideViewEnemy2D : MonoBehaviour
{
    public int maxHp = 60;
    public float moveSpeed = 2.6f;
    public float detectRange = 12f;
    public float attackRange = 1.3f;
    public int contactDamage = 10;
    public float attackCooldown = 1.2f;

    public GameObject enemyHitVfxPrefab;
    public GameObject enemyDestroyVfxPrefab;

    private int _currentHp;
    private float _lastAttackTime = -10f;
    private Transform _player;
    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    private Color _baseColor;
    private float _flashTimer;

    private void Awake()
    {
        _currentHp = maxHp;
        _rb = GetComponent<Rigidbody2D>();
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        _sr = GetComponent<SpriteRenderer>();
        if (_sr != null) _baseColor = _sr.color;
    }

    public void SetPlayerTarget(Transform playerTransform)
    {
        _player = playerTransform;
    }

    private void Update()
    {
        if (_sr != null && _flashTimer > 0f)
        {
            _flashTimer -= Time.deltaTime;
            if (_flashTimer <= 0f)
            {
                _sr.color = _baseColor;
            }
        }
    }

    private void FixedUpdate()
    {
        if (_player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) _player = p.transform;
            return;
        }

        float dx = _player.position.x - transform.position.x;
        float dist = Mathf.Abs(dx);

        if (dist <= detectRange && dist > attackRange)
        {
            float dirX = Mathf.Sign(dx);
            _rb.linearVelocity = new Vector2(dirX * moveSpeed, _rb.linearVelocity.y);
            Vector3 sc = transform.localScale;
            sc.x = Mathf.Abs(sc.x) * dirX;
            transform.localScale = sc;
        }
        else
        {
            _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
            if (dist <= attackRange && Time.time - _lastAttackTime >= attackCooldown)
            {
                _lastAttackTime = Time.time;
                SideViewPlayerCombat2D playerCombat = _player.GetComponent<SideViewPlayerCombat2D>();
                if (playerCombat != null)
                {
                    playerCombat.TakeDamage(contactDamage);
                }
            }
        }
    }

    public void TakeDamage(int amount)
    {
        if (_currentHp <= 0) return;
        _currentHp -= amount;

        if (_sr != null)
        {
            _sr.color = Color.white;
            _flashTimer = 0.08f;
        }

        if (_currentHp > 0)
        {
            if (enemyHitVfxPrefab != null)
            {
                Instantiate(enemyHitVfxPrefab, transform.position, Quaternion.identity);
            }
        }
        else
        {
            if (enemyDestroyVfxPrefab != null)
            {
                Instantiate(enemyDestroyVfxPrefab, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}
