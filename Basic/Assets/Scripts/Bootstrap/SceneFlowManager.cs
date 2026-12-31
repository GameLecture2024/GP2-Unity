using UnityEngine;
using UnityEngine.SceneManagement;

namespace FishingClicker
{
    public class SceneFlowManager : MonoBehaviour
    {
        public static SceneFlowManager Instance { get; private set; }

        public const string SCENE_BOOTSTRAP = "0_BootstrapScene";
        public const string SCENE_TITLE = "1_TitleScene";
        public const string SCENE_PLAY = "2_PlayScene";
        public const string SCENE_RESULT = "3_ResultScene";
        public const string SCENE_SHOP = "4_ShopScene";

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

        public void LoadTitle() => SceneManager.LoadScene(SCENE_TITLE);
        public void LoadPlay() => SceneManager.LoadScene(SCENE_PLAY);
        public void LoadResult() => SceneManager.LoadScene(SCENE_RESULT);
        public void LoadShop() => SceneManager.LoadScene(SCENE_SHOP);
    }
}
