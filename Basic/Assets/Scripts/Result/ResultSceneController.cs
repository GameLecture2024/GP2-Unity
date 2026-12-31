using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace FishingClicker
{
    public class ResultSceneController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI summaryText;
        [SerializeField] private Button toShopButton;
        [SerializeField] private Button retryButton;

        private void Start()
        {
            if (GameDataManager.Instance == null)
            {
                SceneManager.LoadScene(SceneFlowManager.SCENE_BOOTSTRAP);
                return;
            }

            var data = GameDataManager.Instance;
            if (summaryText != null)
            {
                summaryText.text =
                    $"이번에 낚은 물고기: {data.LastRoundFishCount}마리\n" +
                    $"이번 조업 예상 가치: {data.LastRoundFishValue} G\n\n" +
                    $"현재 보유 물고기: {data.InventoryFishCount}마리 ({data.InventoryFishTotalValue} G)\n" +
                    $"현재 보유 골드: {data.Gold} G";
            }

            if (toShopButton != null)
            {
                toShopButton.onClick.AddListener(() => SceneFlowManager.Instance.LoadShop());
            }

            if (retryButton != null)
            {
                retryButton.onClick.AddListener(() => SceneFlowManager.Instance.LoadPlay());
            }
        }
    }
}
