using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace FishingClicker
{
    public class PlaySceneController : MonoBehaviour
    {
        [Header("UI 참조")]
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI fishCountText;
        [SerializeField] private TextMeshProUGUI catchLogText;

        [Header("낚시 연출 오브젝트")]
        [SerializeField] private Transform bobberTransform;

        [Header("낚시 설정 수치")]
        [SerializeField] private int requiredProgress = 5;
        [SerializeField] private int normalFishValue = 15;
        [SerializeField] private int rareFishValue = 60;

        private float _remainingTime;
        private int _currentProgress;
        private bool _isPlaying;
        private Vector3 _bobberBasePos;

        private void Start()
        {
            if (GameDataManager.Instance == null)
            {
                SceneManager.LoadScene(SceneFlowManager.SCENE_BOOTSTRAP);
                return;
            }

            GameDataManager.Instance.ResetRoundRecord();
            _remainingTime = GameDataManager.Instance.FishingDuration;
            _currentProgress = 0;
            _isPlaying = true;

            if (bobberTransform != null)
            {
                _bobberBasePos = bobberTransform.position;
            }

            if (FishingInputManager.Instance != null)
            {
                FishingInputManager.Instance.OnLeftClickPerformed += OnFishingClick;
            }

            RefreshUI();
        }

        private void OnDestroy()
        {
            if (FishingInputManager.Instance != null)
            {
                FishingInputManager.Instance.OnLeftClickPerformed -= OnFishingClick;
            }
        }

        private void Update()
        {
            if (!_isPlaying) return;

            _remainingTime -= Time.deltaTime;
            if (_remainingTime <= 0f)
            {
                _remainingTime = 0f;
                _isPlaying = false;
                RefreshUI();
                SceneFlowManager.Instance.LoadResult();
                return;
            }

            if (bobberTransform != null)
            {
                float offset = Mathf.Sin(Time.time * 6f) * 0.1f;
                bobberTransform.position = _bobberBasePos + new Vector3(0f, offset, 0f);
            }

            RefreshUI();
        }

        private void OnFishingClick()
        {
            if (!_isPlaying) return;

            int power = GameDataManager.Instance.RodPower;
            _currentProgress += power;

            if (bobberTransform != null)
            {
                bobberTransform.position = _bobberBasePos + new Vector3(0f, -0.35f, 0f);
            }

            if (_currentProgress >= requiredProgress)
            {
                _currentProgress = 0;
                bool isRare = UnityEngine.Random.value <= GameDataManager.Instance.RareFishChance;
                int value = isRare ? rareFishValue : normalFishValue;
                string fishName = isRare ? "황금 참치 (희귀)" : "은빛 고등어 (일반)";

                GameDataManager.Instance.AddCaughtFish(value);

                if (catchLogText != null)
                {
                    catchLogText.text = $"{fishName} 획득! (+{value}G 가치)";
                }
            }
            else
            {
                if (catchLogText != null)
                {
                    catchLogText.text = $"릴 감는 중... ({_currentProgress} / {requiredProgress})";
                }
            }

            RefreshUI();
        }

        private void RefreshUI()
        {
            if (timerText != null)
            {
                timerText.text = $"남은 시간: {_remainingTime:F1}초";
            }

            if (fishCountText != null && GameDataManager.Instance != null)
            {
                fishCountText.text = $"이번 조업 물고기: {GameDataManager.Instance.LastRoundFishCount}마리";
            }
        }
    }
}
