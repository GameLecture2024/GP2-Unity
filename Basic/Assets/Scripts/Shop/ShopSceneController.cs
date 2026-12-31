using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace FishingClicker
{
    public class ShopSceneController : MonoBehaviour
    {
        [Header("상태 표시 UI")]
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI feedbackText;

        [Header("버튼 참조")]
        [SerializeField] private Button sellAllButton;
        [SerializeField] private Button upgradeTimeButton;
        [SerializeField] private Button upgradePowerButton;
        [SerializeField] private Button upgradeRareButton;
        [SerializeField] private Button nextPlayButton;

        [Header("버튼 라벨 텍스트")]
        [SerializeField] private TextMeshProUGUI sellAllLabel;
        [SerializeField] private TextMeshProUGUI upgradeTimeLabel;
        [SerializeField] private TextMeshProUGUI upgradePowerLabel;
        [SerializeField] private TextMeshProUGUI upgradeRareLabel;

        private void Start()
        {
            if (GameDataManager.Instance == null)
            {
                SceneManager.LoadScene(SceneFlowManager.SCENE_BOOTSTRAP);
                return;
            }

            sellAllButton?.onClick.AddListener(OnClickSellAll);
            upgradeTimeButton?.onClick.AddListener(OnClickUpgradeTime);
            upgradePowerButton?.onClick.AddListener(OnClickUpgradePower);
            upgradeRareButton?.onClick.AddListener(OnClickUpgradeRare);
            nextPlayButton?.onClick.AddListener(() => SceneFlowManager.Instance.LoadPlay());

            if (feedbackText != null)
            {
                feedbackText.text = "물고기를 팔아 골드를 얻고 장비를 강화하세요.";
            }

            RefreshUI();
        }

        private void OnClickSellAll()
        {
            var data = GameDataManager.Instance;
            if (data.InventoryFishCount <= 0)
            {
                if (feedbackText != null) feedbackText.text = "판매할 물고기가 없습니다.";
                return;
            }

            int earned = data.SellAllFish();
            if (feedbackText != null) feedbackText.text = $"물고기 판매 완료! +{earned} G 획득!";
            RefreshUI();
        }

        private void OnClickUpgradeTime()
        {
            if (GameDataManager.Instance.TryUpgradeTime())
            {
                if (feedbackText != null) feedbackText.text = "낚시 제한 시간이 +3초 증가했습니다!";
            }
            else
            {
                if (feedbackText != null) feedbackText.text = "골드가 부족합니다.";
            }
            RefreshUI();
        }

        private void OnClickUpgradePower()
        {
            if (GameDataManager.Instance.TryUpgradePower())
            {
                if (feedbackText != null) feedbackText.text = "낚싯대 파워가 +1 증가했습니다!";
            }
            else
            {
                if (feedbackText != null) feedbackText.text = "골드가 부족합니다.";
            }
            RefreshUI();
        }

        private void OnClickUpgradeRare()
        {
            if (GameDataManager.Instance.TryUpgradeRareChance())
            {
                if (feedbackText != null) feedbackText.text = "희귀 어종 확률이 +5% 증가했습니다!";
            }
            else
            {
                if (feedbackText != null) feedbackText.text = "골드가 부족하거나 최대 확률입니다.";
            }
            RefreshUI();
        }

        private void RefreshUI()
        {
            var data = GameDataManager.Instance;
            if (statusText != null)
            {
                statusText.text =
                    $"보유 골드: {data.Gold} G  |  보유 물고기: {data.InventoryFishCount}마리 ({data.InventoryFishTotalValue} G)\n" +
                    $"제한시간: {data.FishingDuration:F0}초  |  파워: {data.RodPower}  |  희귀확률: {data.RareFishChance * 100f:F0}%";
            }

            if (sellAllLabel != null)
                sellAllLabel.text = $"보유 물고기 일괄 판매 (+{data.InventoryFishTotalValue} G)";

            if (upgradeTimeLabel != null)
                upgradeTimeLabel.text = $"조업 시간 연장 (+3초) - {data.TimeUpgradeCost} G";

            if (upgradePowerLabel != null)
                upgradePowerLabel.text = $"낚싯대 파워 강화 (+1) - {data.PowerUpgradeCost} G";

            if (upgradeRareLabel != null)
                upgradeRareLabel.text = $"희귀 미끼 강화 (+5%) - {data.RareUpgradeCost} G";
        }
    }
}
