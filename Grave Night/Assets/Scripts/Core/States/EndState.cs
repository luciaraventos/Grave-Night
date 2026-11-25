using UnityEngine;

namespace GraveNight.Core
{
    /// <summary>Estado final común a Victoria y Derrota.</summary>
    public abstract class EndState : GameState
    {
        protected EndState(GameManager manager) : base(manager) { }

        public override void Enter()
        {
            Time.timeScale = 0f;
            SetCursorLocked(false);
        }
    }

    public class VictoryState : EndState
    {
        public VictoryState(GameManager manager) : base(manager) { }
        public override GameStateId Id => GameStateId.Victory;
    }

    public class DefeatState : EndState
    {
        public DefeatState(GameManager manager) : base(manager) { }
        public override GameStateId Id => GameStateId.Defeat;
    }
}
