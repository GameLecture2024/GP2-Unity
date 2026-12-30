using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("Boss Stats")]
    public string bossName = "OMEGA CORE";
    public int maxHp = 800;
    public int scoreValue = 5000;

    [Header("Movement")]
    public float enterTargetY = 3.0f;
    public float enterSpeed = 2.0f;
    public float horizontalSpeed = 2.0f;
    public float horizontalRange = 1.6f;

    [Header("Attack Patterns")]
    public GameObject enemyBulletPrefab;
    public float patternInterval = 2.0f;

    [Header("VFX Prefabs")]
    public GameObject hitVfxPrefab;
    public GameObject phaseBuffVfxPrefab;
    public GameObject bossDeathVfxPrefab;

    private int currentHp;
    private bool isReady;
    private bool isPhaseTwo;
    private float patternTimer;
    private int patternIndex;
    private int moveDir = 1;
    private HitFeedback2D hitFeedback;

    private void Awake()
    {
        hitFeedback = GetComponent<HitFeedback2D>();
    }

    private void Start()
    {
        currentHp = maxHp;
        patternTimer = 1.0f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetupBossUI(true, bossName);
        }
    }

    private void Update()
    {
        if (!isReady)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                new Vector3(0f, enterTargetY, 0f),
                enterSpeed * Time.deltaTime
            );

            if (Mathf.Abs(transform.position.y - enterTargetY) < 0.05f)
            {
                isReady = true;
            }
            return;
        }

        transform.Translate(Vector2.right * moveDir * horizontalSpeed * Time.deltaTime, Space.World);
        if (transform.position.x >= horizontalRange) moveDir = -1;
        else if (transform.position.x <= -horizontalRange) moveDir = 1;

        patternTimer -= Time.deltaTime;
        if (patternTimer <= 0f)
        {
            patternTimer = isPhaseTwo ? patternInterval * 0.7f : patternInterval;
            FirePattern();
        }
    }

    private void FirePattern()
    {
        if (enemyBulletPrefab == null) return;

        patternIndex = (patternIndex + 1) % 2;
        if (patternIndex == 0)
        {
            int count = isPhaseTwo ? 7 : 5;
            float startAngle = -45f;
            float step = 90f / (count - 1);
            for (int i = 0; i < count; i++)
            {
                float rad = (startAngle + step * i) * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Sin(rad), -Mathf.Cos(rad));
                SpawnBullet(dir);
            }
        }
        else
        {
            int radialCount = isPhaseTwo ? 12 : 8;
            for (int i = 0; i < radialCount; i++)
            {
                float rad = (360f / radialCount * i) * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                SpawnBullet(dir);
            }
        }
    }

    private void SpawnBullet(Vector2 direction)
    {
        GameObject bulletObj = Instantiate(enemyBulletPrefab, transform.position + Vector3.down * 0.6f, Quaternion.identity);
        BulletController bullet = bulletObj.GetComponent<BulletController>();
        if (bullet != null)
        {
            bullet.isEnemyBullet = true;
            bullet.SetDirection(direction);
        }
    }

    public void TakeDamage(int damage)
    {
        if (!isReady) return;

        currentHp -= damage;
        float hpRatio = (float)currentHp / maxHp;

        if (hitFeedback != null)
        {
            hitFeedback.PlayHitFeedback();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateBossHP(hpRatio);
        }

        if (hitVfxPrefab != null)
        {
            Instantiate(hitVfxPrefab, transform.position + (Vector3)Random.insideUnitCircle * 0.5f, Quaternion.identity);
        }

        if (!isPhaseTwo && hpRatio <= 0.5f)
        {
            isPhaseTwo = true;
            horizontalSpeed *= 1.4f;

            if (JuiceManager.Instance != null)
            {
                JuiceManager.Instance.ShakeCamera(0.35f, 0.3f);
                JuiceManager.Instance.HitStop(0.06f);
                JuiceManager.Instance.TriggerScreenFlash(new Color(0.8f, 0.2f, 1f, 0.35f), 0.3f);
            }

            if (phaseBuffVfxPrefab != null)
            {
                GameObject buff = Instantiate(phaseBuffVfxPrefab, transform.position, Quaternion.identity);
                buff.transform.SetParent(transform);
            }
        }

        if (currentHp <= 0)
        {
            if (JuiceManager.Instance != null)
            {
                JuiceManager.Instance.ShakeCamera(0.65f, 0.45f);
                JuiceManager.Instance.HitStop(0.12f);
                JuiceManager.Instance.TriggerScreenFlash(new Color(1f, 1f, 1f, 0.6f), 0.45f);
            }

            if (bossDeathVfxPrefab != null)
            {
                Instantiate(bossDeathVfxPrefab, transform.position, Quaternion.identity);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(scoreValue);
                GameManager.Instance.EndGame(true);
            }

            Destroy(gameObject);
        }
    }
}
