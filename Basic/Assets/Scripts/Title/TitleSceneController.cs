using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MiningGame
{
    public class TitleSceneController : MonoBehaviour
    {
        [Header("UI References")]
        public Button startButton;
        public Button settingsButton;
        public GameObject settingsModal;
        public Button closeSettingsButton;
        public Slider volumeSlider;
        public Toggle hitEffectToggle;

        private void Start()
        {
            AudioListener.volume = GameSessionData.MasterVolume;

            if (settingsModal != null)
            {
                settingsModal.SetActive(false);
            }

            if (startButton != null)
            {
                startButton.onClick.AddListener(OnStartClicked);
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(() => SetSettingsVisible(true));
            }

            if (closeSettingsButton != null)
            {
                closeSettingsButton.onClick.AddListener(() => SetSettingsVisible(false));
            }

            if (volumeSlider != null)
            {
                volumeSlider.value = GameSessionData.MasterVolume;
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }

            if (hitEffectToggle != null)
            {
                hitEffectToggle.isOn = GameSessionData.HitEffectEnabled;
                hitEffectToggle.onValueChanged.AddListener(OnHitEffectChanged);
            }
        }

        private void OnStartClicked()
        {
            SceneManager.LoadScene(GameSessionData.GameSceneName);
        }

        private void SetSettingsVisible(bool visible)
        {
            if (settingsModal != null)
            {
                settingsModal.SetActive(visible);
            }
        }

        private void OnVolumeChanged(float value)
        {
            GameSessionData.MasterVolume = value;
            AudioListener.volume = value;
        }

        private void OnHitEffectChanged(bool isOn)
        {
            GameSessionData.HitEffectEnabled = isOn;
        }
    }
}
