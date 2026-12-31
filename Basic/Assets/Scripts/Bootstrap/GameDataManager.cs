using UnityEngine;

namespace FishingClicker
{
    public class GameDataManager : MonoBehaviour
    {
        public static GameDataManager Instance { get; private set; }

        [Header("보유 재화 및 인벤토리")]
        public int Gold = 0;
        public int InventoryFishCount = 0;
        public int InventoryFishTotalValue = 0;

        [Header("직전 라운드 정산 기록")]
        public int LastRoundFishCount = 0;
        public int LastRoundFishValue = 0;

        [Header("낚시 장비 스탯")]
        public float FishingDuration = 15f;
        public int RodPower = 1;
        public float RareFishChance = 0.10f;

        [Header("상점 강화 비용")]
        public int TimeUpgradeCost = 50;
        public int PowerUpgradeCost = 50;
        public int RareUpgradeCost = 80;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void ResetRoundRecord()
        {
            LastRoundFishCount = 0;
            LastRoundFishValue = 0;
        }

        public void AddCaughtFish(int unitValue)
        {
            InventoryFishCount += 1;
            InventoryFishTotalValue += unitValue;
            LastRoundFishCount += 1;
            LastRoundFishValue += unitValue;
        }

        public int SellAllFish()
        {
            int earned = InventoryFishTotalValue;
            Gold += earned;
            InventoryFishCount = 0;
            InventoryFishTotalValue = 0;
            return earned;
        }

        public bool TryUpgradeTime()
        {
            if (Gold < TimeUpgradeCost) return false;
            Gold -= TimeUpgradeCost;
            FishingDuration += 3f;
            TimeUpgradeCost = Mathf.RoundToInt(TimeUpgradeCost * 1.4f);
            return true;
        }

        public bool TryUpgradePower()
        {
            if (Gold < PowerUpgradeCost) return false;
            Gold -= PowerUpgradeCost;
            RodPower += 1;
            PowerUpgradeCost = Mathf.RoundToInt(PowerUpgradeCost * 1.5f);
            return true;
        }

        public bool TryUpgradeRareChance()
        {
            if (Gold < RareUpgradeCost || RareFishChance >= 0.85f) return false;
            Gold -= RareUpgradeCost;
            RareFishChance = Mathf.Min(0.85f, RareFishChance + 0.05f);
            RareUpgradeCost = Mathf.RoundToInt(RareUpgradeCost * 1.5f);
            return true;
        }
    }
}
