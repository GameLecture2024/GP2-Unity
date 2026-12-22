using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MonsterChase2D : MonoBehaviour
{
    [field: Header("추적 대상 및 설정")]
    [field: SerializeField] public Transform Target { get; set; }
    [field: SerializeField] public float MoveSpeed { get; set; } = 3f;
    [field: SerializeField] public float DetectionRange { get; set; } = 12f;
    [field: SerializeField] public float StopDistance { get; set; } = 0.5f;

    public Rigidbody2D Rb { get; private set; }

    private void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Rb.gravityScale = 0f;
        Rb.freezeRotation = true;
    }

    private void Start()
    {
        if (Target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                Target = playerObj.transform;
            }
        }
    }

    private void FixedUpdate()
    {
        if (Target == null)
        {
            Rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toTarget = (Vector2)Target.position - Rb.position;
        float distance = toTarget.magnitude;

        if (distance <= DetectionRange && distance > StopDistance)
        {
            Vector2 direction = toTarget.normalized;
            Rb.linearVelocity = direction * MoveSpeed;
        }
        else
        {
            Rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, DetectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, StopDistance);
    }
}
