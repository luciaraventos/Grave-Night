using GraveNight.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GraveNight.UI
{
    public class PauseScreen : UIScreen
    {
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button menuButton;

        private void Start()
        {
            resumeButton.onClick.AddListener(() => GameManager.Instance.TogglePause());
            menuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMenu());
        }
    }
}
