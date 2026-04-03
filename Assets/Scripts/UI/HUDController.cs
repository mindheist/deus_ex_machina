using TMPro;
using UnityEngine;

namespace DuesExMachina.UI
{
    public sealed class HUDController : MonoBehaviour
    {
        [SerializeField] private TMP_Text chapterText;
        [SerializeField] private TMP_Text resourceText;
        [SerializeField] private TMP_Text objectiveText;
        [SerializeField] private TMP_Text statusText;

        private DuesExMachina.Core.GameState gameState;

        public void Bind(DuesExMachina.Core.GameState state)
        {
            gameState = state;
            Refresh();
            gameState.OnResourceChanged += HandleResourceChanged;
            gameState.OnChapterChanged += HandleChapterChanged;
            gameState.OnGameWon += HandleGameWon;
        }

        private void OnDestroy()
        {
            if (gameState == null)
            {
                return;
            }

            gameState.OnResourceChanged -= HandleResourceChanged;
            gameState.OnChapterChanged -= HandleChapterChanged;
            gameState.OnGameWon -= HandleGameWon;
        }

        public void SetObjective(string objective)
        {
            if (objectiveText != null)
            {
                objectiveText.text = objective;
            }
        }

        private void HandleResourceChanged(int resources)
        {
            if (resourceText != null)
            {
                resourceText.text = $"Aether: {resources}";
            }
        }

        private void HandleChapterChanged(int chapter)
        {
            if (chapterText != null)
            {
                chapterText.text = $"Chapter {chapter}";
            }
        }

        private void HandleGameWon()
        {
            if (statusText != null)
            {
                statusText.text = "System stabilized. You win.";
            }
        }

        private void Refresh()
        {
            if (gameState == null)
            {
                return;
            }

            HandleChapterChanged(gameState.Chapter);
            HandleResourceChanged(gameState.ResourceCount);

            if (statusText != null)
            {
                statusText.text = "Collect enough Aether to stabilize the machine.";
            }
        }
    }
}
