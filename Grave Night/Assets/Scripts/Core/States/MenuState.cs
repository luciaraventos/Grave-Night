using UnityEngine;

namespace GraveNight.Core
{
    /// <summary>Menú principal: juego congelado y cursor libre.</summary>
    public class MenuState : GameState
    {
        public MenuState(GameManager manager) : base(manager) { }

        public override GameStateId Id => GameStateId.Menu;

        public override void Enter()
        {
            Time.timeScale = 0f;
            SetCursorLocked(false);
        }
    }
}
