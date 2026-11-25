using UnityEngine;

namespace GraveNight.Core
{
    /// <summary>Pausa: Time.timeScale = 0.</summary>
    public class PausedState : GameState
    {
        public PausedState(GameManager manager) : base(manager) { }

        public override GameStateId Id => GameStateId.Paused;

        public override void Enter()
        {
            Time.timeScale = 0f;
            SetCursorLocked(false);
        }
    }
}
