using GraveNight.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GraveNight.UI
{
    /// <summary>Pantalla final de victoria o derrota, con tiempo y salida usada.</summary>
    public class EndScreen : UIScreen
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text detailText;
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button menuButton;

        private void Start()
        {
            playAgainButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
            menuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMenu());
        }

        public void ShowResult(bool victory)
        {
            GameManager manager = GameManager.Instance;
            titleText.text = victory ? "Has escapado" : "No has sobrevivido a la noche";

            string time = FormatTime(manager.ElapsedTime);
            if (victory)
            {
                string route = manager.LastEscapeRoute == EscapeRoute.MainGate ? "por la verja principal" : "en el tractor";
                detailText.text = "Escapaste " + route + " en " + time;
            }
            else
            {
                detailText.text = "Aguantaste " + time;
            }
            Show();
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.FloorToInt(seconds);
            return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }
    }
}
