using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("HUD UI (TMP & Image Only)")]
    public TMP_Text scoreText;
    public TMP_Text waveText;
    public TMP_Text waveAlertText;
    public Image[] playerHpIcons;

    [Header("Boss UI")]
    public GameObject bossHpPanel;
    public Image bossHpFill;
    public TMP_Text bossNameText;

    [Header("Result UI")]
    public GameObject resultPanel;
    public TMP_Text resultTitleText;
    public TMP_Text finalScoreText;

    private int score;
    private bool isGameOver;
    private InputAction restartAction;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        restartAction = new InputAction("Restart", InputActionType.Button);
        restartAction.AddBinding("<Keyboard>/r");
        restartAction.AddBinding("<Keyboard>/enter");
    }

    private void OnEnable()
    {
        restartAction.Enable();
    }

    private void OnDisable()
    {
        restartAction.Disable();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        score = 0;
        isGameOver = false;
        UpdateScoreUI();

        if (bossHpPanel != null) bossHpPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
        if (waveAlertText != null) waveAlertText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (isGameOver && restartAction.WasPressedThisFrame())
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = string.Format("SCORE: {0:D6}", score);
        }
    }

    public void UpdatePlayerHP(int currentHp)
    {
        if (playerHpIcons == null) return;

        for (int i = 0; i < playerHpIcons.Length; i++)
        {
            if (playerHpIcons[i] != null)
            {
                playerHpIcons[i].enabled = i < currentHp;
            }
        }
    }

    public void UpdateWaveText(int waveNumber, bool isBossWave)
    {
        if (waveText != null)
        {
            waveText.text = isBossWave ? "BOSS WAVE" : string.Format("WAVE {0}", waveNumber);
        }
    }

    public void ShowWaveAlert(string message, float duration = 1.8f)
    {
        if (waveAlertText != null)
        {
            StopCoroutine(nameof(AlertRoutine));
            StartCoroutine(AlertRoutine(message, duration));
        }
    }

    private IEnumerator AlertRoutine(string message, float duration)
    {
        waveAlertText.text = message;
        waveAlertText.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        waveAlertText.gameObject.SetActive(false);
    }

    public void SetupBossUI(bool active, string bossName = "OMEGA CORE")
    {
        if (bossHpPanel != null) bossHpPanel.SetActive(active);
        if (bossNameText != null && active) bossNameText.text = bossName;
        if (bossHpFill != null && active) bossHpFill.fillAmount = 1f;
    }

    public void UpdateBossHP(float ratio)
    {
        if (bossHpFill != null)
        {
            bossHpFill.fillAmount = Mathf.Clamp01(ratio);
        }
    }

    public void EndGame(bool isClear)
    {
        if (isGameOver) return;
        isGameOver = true;

        if (bossHpPanel != null) bossHpPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(true);

        if (resultTitleText != null)
        {
            resultTitleText.text = isClear ? "STAGE CLEAR" : "GAME OVER";
            resultTitleText.color = isClear ? Color.cyan : Color.red;
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = string.Format("FINAL SCORE: {0:D6}", score);
        }
    }
}
