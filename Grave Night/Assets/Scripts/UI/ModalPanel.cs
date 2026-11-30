using GraveNight.Core;
using UnityEngine;

namespace GraveNight.UI
{
    /// <summary>
    /// Panel que se abre encima del juego (código, post-it). Mientras está abierto
    /// libera el cursor y avisa para que el jugador deje de moverse.
    /// </summary>
    public abstract class ModalPanel : UIScreen
    {
        public override void Show()
        {
            base.Show();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            GameEvents.RaiseModalPanelChanged(true);
        }

        public override void Hide()
        {
            bool wasVisible = IsVisible;
            base.Hide();
            if (!wasVisible) return;

            // Si se cierra porque se ha pausado o ha terminado la partida, el cursor lo gestiona el estado del juego.
            if (GameManager.Instance != null && GameManager.Instance.CurrentStateId == GameStateId.Playing)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            GameEvents.RaiseModalPanelChanged(false);
        }
    }
}
