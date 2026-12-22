using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RandomGoalPoint2D : MonoBehaviour
{
    [Header("목표 지점 랜덤 배치 범위")]
    [SerializeField] private Vector2 mapAreaSize = new Vector2(16f, 10f);
    [SerializeField] private float minDistanceFromPlayer = 4f;
    [SerializeField] private float checkRadius = 0.6f;
    [SerializeField] private LayerMask obstacleLayer = ~0;
    [SerializeField] private int maxSearchAttempts = 40;

    [Header("목표 도달 옵션")]
    [SerializeField] private bool relocateOnReach = true;

    private Transform playerTransform;
    private int clearCount;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        MoveToRandomPosition();
    }

    public void MoveToRandomPosition()
    {
        float halfWidth = mapAreaSize.x * 0.5f;
        float halfHeight = mapAreaSize.y * 0.5f;

        for (int i = 0; i < maxSearchAttempts; i++)
        {
            float rx = Random.Range(-halfWidth, halfWidth);
            float ry = Random.Range(-halfHeight, halfHeight);
            Vector2 candidate = new Vector2(rx, ry);

            if (playerTransform != null && Vector2.Distance(candidate, playerTransform.position) < minDistanceFromPlayer)
            {
                continue;
            }

            Collider2D hit = Physics2D.OverlapCircle(candidate, checkRadius, obstacleLayer);
            if (hit == null)
            {
                transform.position = candidate;
                return;
            }
        }

        transform.position = new Vector2(halfWidth * 0.7f, halfHeight * 0.7f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            clearCount++;
            Debug.Log($"[목표 도달!] 클리어 횟수: {clearCount}회");

            if (relocateOnReach)
            {
                MoveToRandomPosition();
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(mapAreaSize.x, mapAreaSize.y, 0f));
    }
}
