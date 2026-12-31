using UnityEngine;
using UnityEngine.SceneManagement;

namespace FishingClicker
{
    public class BootstrapRunner : MonoBehaviour
    {
        [SerializeField] private string initialSceneName = "1_TitleScene";

        private void Start()
        {
            if (SceneFlowManager.Instance != null)
            {
                SceneManager.LoadScene(initialSceneName);
            }
        }
    }
}
