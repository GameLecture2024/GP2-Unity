using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Wave Configuration")]
    public int totalWaves = 3;
    public int enemiesPerWave = 5;
    public float spawnInterval = 1.1f;

    [Header("Spawn Bounds")]
    public float minSpawnX = -2.2f;
    public float maxSpawnX = 2.2f;
    public float spawnY = 5.8f;

    [Header("Prefabs")]
    public GameObject[] enemyPrefabs;
    public GameObject bossPrefab;

    private void Start()
    {
        StartCoroutine(WaveRoutine());
    }

    private IEnumerator WaveRoutine()
    {
        yield return new WaitForSeconds(1.0f);

        for (int wave = 1; wave <= totalWaves; wave++)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.UpdateWaveText(wave, false);
                GameManager.Instance.ShowWaveAlert(string.Format("WAVE {0} START", wave));
            }

            yield return new WaitForSeconds(1.5f);

            int count = enemiesPerWave + (wave - 1) * 2;
            for (int i = 0; i < count; i++)
            {
                SpawnRandomEnemy();
                yield return new WaitForSeconds(spawnInterval);
            }

            while (GameObject.FindGameObjectsWithTag("Enemy").Length > 0)
            {
                yield return new WaitForSeconds(0.5f);
            }

            yield return new WaitForSeconds(1.0f);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateWaveText(totalWaves + 1, true);
            GameManager.Instance.ShowWaveAlert("WARNING: BOSS APPROACH", 2.2f);
        }

        yield return new WaitForSeconds(2.0f);

        if (bossPrefab != null)
        {
            Instantiate(bossPrefab, new Vector3(0f, spawnY + 1.0f, 0f), Quaternion.identity);
        }
    }

    private void SpawnRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        int idx = Random.Range(0, enemyPrefabs.Length);
        float randomX = Random.Range(minSpawnX, maxSpawnX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        Instantiate(enemyPrefabs[idx], spawnPos, Quaternion.identity);
    }
}
