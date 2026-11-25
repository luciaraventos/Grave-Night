using UnityEngine;

namespace GraveNight.Core
{
    /// <summary>Partida en curso: el tiempo corre y se cuenta la duración.</summary>
    public class PlayingState : GameState
    {
        public PlayingState(GameManager manager) : base(manager) { }

        public override GameStateId Id => GameStateId.Playing;

        public override void Enter()
        {
            Time.timeScale = 1f;
            SetCursorLocked(true);
        }

        public override void Tick(float unscaledDeltaTime)
        {
            manager.AddPlayTime(Time.deltaTime);
        }
    }
}
