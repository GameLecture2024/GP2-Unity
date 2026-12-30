using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    public int maxHp = 30;
    public float moveSpeed = 2.5f;
    public int scoreValue = 100;

    [Header("Attack")]
    public GameObject enemyBulletPrefab;
    public float fireInterval = 1.8f;

    [Header("VFX Prefabs")]
    public GameObject hitVfxPrefab;
    public GameObject deathVfxPrefab;

    private int currentHp;
    private float fireTimer;
    private HitFeedback2D hitFeedback;

    private void Awake()
    {
        hitFeedback = GetComponent<HitFeedback2D>();
    }

    private void Start()
    {
        currentHp = maxHp;
        fireTimer = Random.Range(0.5f, fireInterval);
    }

    private void Update()
    {
        transform.Translate(Vector2.down * moveSpeed * Time.deltaTime, Space.World);

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f && enemyBulletPrefab != null)
        {
            fireTimer = fireInterval;
            GameObject bulletObj = Instantiate(enemyBulletPrefab, transform.position + Vector3.down * 0.4f, Quaternion.identity);
            BulletController bullet = bulletObj.GetComponent<BulletController>();
            if (bullet != null)
            {
                bullet.isEnemyBullet = true;
                bullet.SetDirection(Vector2.down);
            }
        }

        if (transform.position.y < -6.0f)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;

        if (hitFeedback != null)
        {
            hitFeedback.PlayHitFeedback();
        }

        if (hitVfxPrefab != null)
        {
            Instantiate(hitVfxPrefab, transform.position, Quaternion.identity);
        }

        if (currentHp <= 0)
        {
            if (JuiceManager.Instance != null)
            {
                JuiceManager.Instance.ShakeCamera(0.12f, 0.14f);
            }

            if (deathVfxPrefab != null)
            {
                Instantiate(deathVfxPrefab, transform.position, Quaternion.identity);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(scoreValue);
            }

            Destroy(gameObject);
        }
    }
}
