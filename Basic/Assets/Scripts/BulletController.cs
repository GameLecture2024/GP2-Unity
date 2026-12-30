using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 14f;
    public int damage = 10;
    public float lifeTime = 2.5f;
    public bool isEnemyBullet = false;

    [Header("VFX Prefab")]
    public GameObject hitVfxPrefab;

    private Vector2 moveDirection = Vector2.up;

    private void Start()
    {
        if (isEnemyBullet && moveDirection == Vector2.up)
        {
            moveDirection = Vector2.down;
        }
        Destroy(gameObject, lifeTime);
    }

    public void SetDirection(Vector2 dir)
    {
        moveDirection = dir.normalized;
    }

    private void Update()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isEnemyBullet)
        {
            if (other.CompareTag("Enemy"))
            {
                EnemyController enemy = other.GetComponent<EnemyController>();
                if (enemy != null) enemy.TakeDamage(damage);
                SpawnHitVfxAndDestroy();
            }
            else if (other.CompareTag("Boss"))
            {
                BossController boss = other.GetComponent<BossController>();
                if (boss != null) boss.TakeDamage(damage);
                SpawnHitVfxAndDestroy();
            }
        }
        else
        {
            if (other.CompareTag("Player"))
            {
                PlayerController player = other.GetComponent<PlayerController>();
                if (player != null) player.TakeDamage(1);
                SpawnHitVfxAndDestroy();
            }
        }
    }

    private void SpawnHitVfxAndDestroy()
    {
        if (hitVfxPrefab != null)
        {
            Instantiate(hitVfxPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
