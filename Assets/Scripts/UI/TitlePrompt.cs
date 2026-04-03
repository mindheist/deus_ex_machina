using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuesExMachina.UI
{
    /// <summary>
    /// Starts gameplay from a title/menu scene.
    /// </summary>
    public class TitlePrompt : MonoBehaviour
    {
        [SerializeField] private string gameplaySceneName = "MainScene";

        public void StartRun()
        {
            SceneManager.LoadScene(gameplaySceneName);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                StartRun();
            }
        }
    }
}
