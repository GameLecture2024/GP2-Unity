using UnityEngine;

public class MonsterSpawner2D : MonoBehaviour
{
    [Header("몬스터 프리팹 (4종류)")]
    [SerializeField] private GameObject[] monsterPrefabs = new GameObject[4];

    [Header("소환 주기 및 제한")]
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxMonsterCount = 20;

    [Header("시간 경과 속도 증가 설정")]
    [SerializeField] private float speedIncreaseInterval = 15f;
    [SerializeField] private float speedIncreaseAmount = 0.5f;
    [SerializeField] private float maxBonusSpeed = 5f;

    [Header("소환 영역 설정 (중심 기준 반경)")]
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(18f, 12f);
    [SerializeField] private float minDistanceFromPlayer = 3.5f;

    [Header("빈자리 탐색 설정")]
    [SerializeField] private float checkRadius = 0.6f;
    [SerializeField] private LayerMask obstacleLayer = ~0;
    [SerializeField] private int maxSearchAttempts = 30;

    private Transform playerTransform;
    private float spawnTimer;
    private float speedTimer;
    private float currentBonusSpeed;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        spawnTimer = spawnInterval;
        speedTimer = speedIncreaseInterval;
        currentBonusSpeed = 0f;
    }

    private void Update()
    {
        if (monsterPrefabs == null || monsterPrefabs.Length == 0)
        {
            return;
        }

        UpdateSpeedScaling();

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            spawnTimer = spawnInterval;
            TrySpawnRandomMonster();
        }
    }

    private void UpdateSpeedScaling()
    {
        if (currentBonusSpeed >= maxBonusSpeed)
        {
            return;
        }

        speedTimer -= Time.deltaTime;
        if (speedTimer <= 0f)
        {
            speedTimer = speedIncreaseInterval;
            currentBonusSpeed = Mathf.Min(currentBonusSpeed + speedIncreaseAmount, maxBonusSpeed);
            Debug.Log($"[MonsterSpawner2D] 몬스터 추가 속도 증가: +{currentBonusSpeed}");
        }
    }

    private void TrySpawnRandomMonster()
    {
        if (transform.childCount >= maxMonsterCount)
        {
            return;
        }

        GameObject selectedPrefab = GetRandomValidPrefab();
        if (selectedPrefab == null)
        {
            return;
        }

        if (TryFindEmptyPosition(out Vector2 emptyPos))
        {
            GameObject spawnedObj = Instantiate(selectedPrefab, emptyPos, Quaternion.identity, transform);

            if (spawnedObj.TryGetComponent(out MonsterChase2D monsterChase))
            {
                monsterChase.MoveSpeed += currentBonusSpeed;
                if (playerTransform != null)
                {
                    monsterChase.Target = playerTransform;
                }
            }
        }
        else
        {
            Debug.LogWarning("[MonsterSpawner2D] 소환할 빈자리를 찾지 못했습니다.");
        }
    }

    private GameObject GetRandomValidPrefab()
    {
        int validCount = 0;
        for (int i = 0; i < monsterPrefabs.Length; i++)
        {
            if (monsterPrefabs[i] != null)
            {
                validCount++;
            }
        }

        if (validCount == 0)
        {
            return null;
        }

        int targetIndex = Random.Range(0, validCount);
        int currentIndex = 0;

        for (int i = 0; i < monsterPrefabs.Length; i++)
        {
            if (monsterPrefabs[i] != null)
            {
                if (currentIndex == targetIndex)
                {
                    return monsterPrefabs[i];
                }
                currentIndex++;
            }
        }

        return null;
    }

    private bool TryFindEmptyPosition(out Vector2 resultPos)
    {
        Vector2 center = transform.position;
        float halfWidth = spawnAreaSize.x * 0.5f;
        float halfHeight = spawnAreaSize.y * 0.5f;

        for (int i = 0; i < maxSearchAttempts; i++)
        {
            float randomX = Random.Range(center.x - halfWidth, center.x + halfWidth);
            float randomY = Random.Range(center.y - halfHeight, center.y + halfHeight);
            Vector2 candidatePos = new Vector2(randomX, randomY);

            if (playerTransform != null)
            {
                float distToPlayer = Vector2.Distance(candidatePos, playerTransform.position);
                if (distToPlayer < minDistanceFromPlayer)
                {
                    continue;
                }
            }

            Collider2D hit = Physics2D.OverlapCircle(candidatePos, checkRadius, obstacleLayer);
            if (hit == null)
            {
                resultPos = candidatePos;
                return true;
            }
        }

        resultPos = Vector2.zero;
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0f));
    }
}
