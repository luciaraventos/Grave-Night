namespace GraveNight.Core
{
    /// <summary>
    /// La abuela ha atrapado al jugador: pantalla negra unos segundos.
    /// Después se pierde una noche y, si quedan, empieza la siguiente;
    /// si no, se pasa a Derrota.
    /// </summary>
    public class CaughtState : GameState
    {
        private float timer;

        public CaughtState(GameManager manager) : base(manager) { }

        public override GameStateId Id => GameStateId.Caught;

        public override void Enter()
        {
            timer = 0f;
            SetCursorLocked(true);
        }

        public override void Tick(float unscaledDeltaTime)
        {
            timer += unscaledDeltaTime;
            if (timer < manager.CaughtScreenDuration) return;

            bool nightsLeft = manager.Nights.LoseNight();
            if (nightsLeft)
            {
                GameEvents.RaiseNightRestarted(manager.Nights.Lost);
                manager.ChangeState(GameStateId.Playing);
            }
            else
            {
                manager.ChangeState(GameStateId.Defeat);
            }
        }
    }
}
