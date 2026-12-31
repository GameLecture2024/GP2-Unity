using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace MiningGame
{
    public class ResultSceneController : MonoBehaviour
    {
        [Header("UI References")]
        public TMP_Text earnedGoldText;
        public TMP_Text totalGoldText;
        public Button toShopButton;
        public Button retryButton;

        private void Start()
        {
            if (earnedGoldText != null)
            {
                earnedGoldText.text = $"EARNED: +{GameSessionData.LastEarnedGold} G";
            }

            if (totalGoldText != null)
            {
                totalGoldText.text = $"TOTAL GOLD: {GameSessionData.TotalGold} G";
            }

            if (toShopButton != null)
            {
                toShopButton.onClick.AddListener(() => SceneManager.LoadScene(GameSessionData.ShopSceneName));
            }

            if (retryButton != null)
            {
                retryButton.onClick.AddListener(() => SceneManager.LoadScene(GameSessionData.GameSceneName));
            }
        }
    }
}
