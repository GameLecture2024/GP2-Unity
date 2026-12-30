using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement & Bounds")]
    public float moveSpeed = 6.5f;
    public Vector2 minBounds = new Vector2(-2.4f, -4.5f);
    public Vector2 maxBounds = new Vector2(2.4f, 4.2f);

    [Header("Combat & Health")]
    public int maxHp = 5;
    public float fireRate = 0.15f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("VFX Prefabs")]
    public GameObject muzzleVfxPrefab;
    public GameObject hitVfxPrefab;
    public GameObject deathVfxPrefab;

    private int currentHp;
    private float fireTimer;
    private float invincibilityTimer;
    private HitFeedback2D hitFeedback;

    private InputAction moveAction;
    private InputAction fireAction;

    private void Awake()
    {
        hitFeedback = GetComponent<HitFeedback2D>();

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

        fireAction = new InputAction("Fire", InputActionType.Button);
        fireAction.AddBinding("<Keyboard>/space");
        fireAction.AddBinding("<Keyboard>/z");
        fireAction.AddBinding("<Mouse>/leftButton");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        fireAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        fireAction.Disable();
    }

    private void Start()
    {
        currentHp = maxHp;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdatePlayerHP(currentHp);
        }
    }

    private void Update()
    {
        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
        }

        HandleMovement();
        HandleShooting();
    }

    private void HandleMovement()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 nextPos = transform.position + (Vector3)(input.normalized * moveSpeed * Time.deltaTime);

        nextPos.x = Mathf.Clamp(nextPos.x, minBounds.x, maxBounds.x);
        nextPos.y = Mathf.Clamp(nextPos.y, minBounds.y, maxBounds.y);

        transform.position = nextPos;
    }

    private void HandleShooting()
    {
        fireTimer -= Time.deltaTime;

        if (fireAction.IsPressed() && fireTimer <= 0f)
        {
            fireTimer = fireRate;
            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up * 0.5f;

            if (bulletPrefab != null)
            {
                GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
                BulletController bullet = bulletObj.GetComponent<BulletController>();
                if (bullet != null)
                {
                    bullet.isEnemyBullet = false;
                    bullet.SetDirection(Vector2.up);
                }
            }

            if (muzzleVfxPrefab != null)
            {
                Instantiate(muzzleVfxPrefab, spawnPos, Quaternion.Euler(-90f, 0f, 0f));
            }

            if (hitFeedback != null)
            {
                hitFeedback.PlayRecoil(Vector3.down * 0.05f);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (invincibilityTimer > 0f || currentHp <= 0) return;

        currentHp = Mathf.Max(0, currentHp - damage);
        invincibilityTimer = 0.8f;

        if (hitFeedback != null)
        {
            hitFeedback.PlayHitFeedback();
        }

        if (JuiceManager.Instance != null)
        {
            JuiceManager.Instance.ShakeCamera(0.22f, 0.25f);
            JuiceManager.Instance.TriggerScreenFlash(new Color(1f, 0.1f, 0.2f, 0.35f), 0.25f);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdatePlayerHP(currentHp);
        }

        if (hitVfxPrefab != null)
        {
            Instantiate(hitVfxPrefab, transform.position, Quaternion.identity);
        }

        if (currentHp <= 0)
        {
            if (JuiceManager.Instance != null)
            {
                JuiceManager.Instance.ShakeCamera(0.45f, 0.38f);
                JuiceManager.Instance.HitStop(0.08f);
            }

            if (deathVfxPrefab != null)
            {
                Instantiate(deathVfxPrefab, transform.position, Quaternion.identity);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndGame(false);
            }

            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Boss"))
        {
            TakeDamage(1);
        }
    }
}
