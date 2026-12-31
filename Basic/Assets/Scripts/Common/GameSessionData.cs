namespace MiningGame
{
    public static class GameSessionData
    {
        public const string TitleSceneName = "TitleScene";
        public const string GameSceneName = "GameScene";
        public const string ResultSceneName = "ResultScene";
        public const string ShopSceneName = "ShopScene";

        public static int TotalGold = 0;
        public static int LastEarnedGold = 0;

        public static int TimeLevel = 1;
        public static int PowerLevel = 1;
        public static int RangeLevel = 1;

        public static float MasterVolume = 0.8f;
        public static bool HitEffectEnabled = true;

        public static float GetMaxTime() => 15f + (TimeLevel - 1) * 3f;
        public static float GetPickaxePower() => 10f + (PowerLevel - 1) * 5f;
        public static float GetPickaxeRange() => 0.8f + (RangeLevel - 1) * 0.25f;

        public static int GetTimeCost() => 50 * TimeLevel;
        public static int GetPowerCost() => 40 * PowerLevel;
        public static int GetRangeCost() => 60 * RangeLevel;
    }
}
