using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FishingClicker
{
    public class TitleSceneController : MonoBehaviour
    {
        [SerializeField] private Button startButton;

        private void Start()
        {
            if (GameDataManager.Instance == null)
            {
                SceneManager.LoadScene(SceneFlowManager.SCENE_BOOTSTRAP);
                return;
            }

            if (startButton != null)
            {
                startButton.onClick.AddListener(OnClickStart);
            }
        }

        private void OnClickStart()
        {
            SceneFlowManager.Instance.LoadPlay();
        }
    }
}
