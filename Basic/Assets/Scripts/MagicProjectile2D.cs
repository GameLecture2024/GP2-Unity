using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class MagicProjectile2D : MonoBehaviour
{
    public float speed = 12f;
    public int damage = 25;
    public float lifeTime = 2.5f;

    private float _direction = 1f;
    private float _spawnTime;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        GetComponent<CircleCollider2D>().isTrigger = true;
    }

    public void Launch(float directionX, int projectileDamage)
    {
        _direction = directionX >= 0f ? 1f : -1f;
        damage = projectileDamage;
        _spawnTime = Time.time;
        _rb.linearVelocity = new Vector2(_direction * speed, 0f);
    }

    private void Update()
    {
        if (Time.time - _spawnTime >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        SideViewEnemy2D enemy = other.GetComponent<SideViewEnemy2D>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
