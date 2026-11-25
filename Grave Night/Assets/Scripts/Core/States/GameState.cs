using UnityEngine;

namespace GraveNight.Core
{
    /// <summary>
    /// Estado abstracto del bucle de juego (patrón State).
    /// Cada subclase encapsula qué pasa al entrar, en cada frame y al salir.
    /// </summary>
    public abstract class GameState
    {
        protected readonly GameManager manager;

        protected GameState(GameManager manager)
        {
            this.manager = manager;
        }

        public abstract GameStateId Id { get; }

        public virtual void Enter() { }
        public virtual void Tick(float unscaledDeltaTime) { }
        public virtual void Exit() { }

        protected static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
