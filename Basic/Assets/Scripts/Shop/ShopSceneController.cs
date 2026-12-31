using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace MiningGame
{
    public class ShopSceneController : MonoBehaviour
    {
        [Header("Gold Display")]
        public TMP_Text shopGoldText;

        [Header("Upgrade Buttons")]
        public Button upgradeTimeButton;
        public TMP_Text upgradeTimeText;

        public Button upgradePowerButton;
        public TMP_Text upgradePowerText;

        public Button upgradeRangeButton;
        public TMP_Text upgradeRangeText;

        [Header("Navigation Buttons")]
        public Button titleButton;
        public Button nextMineButton;

        private void Start()
        {
            if (upgradeTimeButton != null) upgradeTimeButton.onClick.AddListener(BuyTimeUpgrade);
            if (upgradePowerButton != null) upgradePowerButton.onClick.AddListener(BuyPowerUpgrade);
            if (upgradeRangeButton != null) upgradeRangeButton.onClick.AddListener(BuyRangeUpgrade);

            if (titleButton != null)
            {
                titleButton.onClick.AddListener(() => SceneManager.LoadScene(GameSessionData.TitleSceneName));
            }

            if (nextMineButton != null)
            {
                nextMineButton.onClick.AddListener(() => SceneManager.LoadScene(GameSessionData.GameSceneName));
            }

            RefreshUI();
        }

        public void RefreshUI()
        {
            if (shopGoldText != null)
            {
                shopGoldText.text = $"GOLD: {GameSessionData.TotalGold} G";
            }

            int timeCost = GameSessionData.GetTimeCost();
            if (upgradeTimeText != null)
            {
                upgradeTimeText.text = $"MINING TIME +3.0s\nLv.{GameSessionData.TimeLevel} ({GameSessionData.GetMaxTime():F0}s)\nCost: {timeCost} G";
            }
            if (upgradeTimeButton != null) upgradeTimeButton.interactable = GameSessionData.TotalGold >= timeCost;

            int powerCost = GameSessionData.GetPowerCost();
            if (upgradePowerText != null)
            {
                upgradePowerText.text = $"PICKAXE POWER +5\nLv.{GameSessionData.PowerLevel} ({GameSessionData.GetPickaxePower():F0})\nCost: {powerCost} G";
            }
            if (upgradePowerButton != null) upgradePowerButton.interactable = GameSessionData.TotalGold >= powerCost;

            int rangeCost = GameSessionData.GetRangeCost();
            if (upgradeRangeText != null)
            {
                upgradeRangeText.text = $"PICKAXE RANGE +0.25\nLv.{GameSessionData.RangeLevel} ({GameSessionData.GetPickaxeRange():F2})\nCost: {rangeCost} G";
            }
            if (upgradeRangeButton != null) upgradeRangeButton.interactable = GameSessionData.TotalGold >= rangeCost;
        }

        private void BuyTimeUpgrade()
        {
            int cost = GameSessionData.GetTimeCost();
            if (GameSessionData.TotalGold >= cost)
            {
                GameSessionData.TotalGold -= cost;
                GameSessionData.TimeLevel++;
                RefreshUI();
            }
        }

        private void BuyPowerUpgrade()
        {
            int cost = GameSessionData.GetPowerCost();
            if (GameSessionData.TotalGold >= cost)
            {
                GameSessionData.TotalGold -= cost;
                GameSessionData.PowerLevel++;
                RefreshUI();
            }
        }

        private void BuyRangeUpgrade()
        {
            int cost = GameSessionData.GetRangeCost();
            if (GameSessionData.TotalGold >= cost)
            {
                GameSessionData.TotalGold -= cost;
                GameSessionData.RangeLevel++;
                RefreshUI();
            }
        }
    }
}
