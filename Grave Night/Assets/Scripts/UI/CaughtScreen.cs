using GraveNight.Core;
using TMPro;
using UnityEngine;

namespace GraveNight.UI
{
    /// <summary>Pantalla negra al ser atrapado.</summary>
    public class CaughtScreen : UIScreen
    {
        [SerializeField] private TMP_Text messageText;

        public override void Show()
        {
            base.Show();
            int remaining = GameManager.Instance.Nights.Remaining - 1;
            messageText.text = remaining > 0
                ? "Te ha atrapado...\nTe quedan " + remaining + (remaining == 1 ? " noche" : " noches")
                : "Te ha atrapado...";
        }
    }
}
