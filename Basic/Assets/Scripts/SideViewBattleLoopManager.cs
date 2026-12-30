using System.Collections.Generic;
using UnityEngine;

public class SideViewBattleLoopManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform playerTransform;
    public float spawnInterval = 3.5f;
    public int maxActiveEnemies = 5;
    public float leftSpawnX = -9f;
    public float rightSpawnX = 9f;
    public float spawnY = -1.5f;

    private float _nextSpawnTime;
    private readonly List<GameObject> _activeEnemies = new List<GameObject>();

    private void Start()
    {
        _nextSpawnTime = Time.time + 1.0f;
    }

    private void Update()
    {
        for (int i = _activeEnemies.Count - 1; i >= 0; i--)
        {
            if (_activeEnemies[i] == null)
            {
                _activeEnemies.RemoveAt(i);
            }
        }

        if (Time.time >= _nextSpawnTime && _activeEnemies.Count < maxActiveEnemies)
        {
            _nextSpawnTime = Time.time + spawnInterval;
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        float spawnX = Random.value > 0.5f ? rightSpawnX : leftSpawnX;
        Vector3 pos = new Vector3(spawnX, spawnY, 0f);
        GameObject enemyObj = Instantiate(enemyPrefab, pos, Quaternion.identity);

        SideViewEnemy2D enemy = enemyObj.GetComponent<SideViewEnemy2D>();
        if (enemy != null && playerTransform != null)
        {
            enemy.SetPlayerTarget(playerTransform);
        }

        _activeEnemies.Add(enemyObj);
    }
}
