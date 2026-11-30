using GraveNight.Core;

namespace GraveNight.AI
{
    /// <summary>Aturdida: inmóvil t segundos. Después busca al jugador, más rápida (enfadada).</summary>
    public class StunnedState : GrannyState
    {
        private float duration;
        private float timer;

        public StunnedState(GrannyBrain brain) : base(brain) { }

        public override AlertLevel Alert => AlertLevel.Stunned;

        public void SetDuration(float seconds)
        {
            duration = seconds;
        }

        public override void Enter()
        {
            timer = 0f;
            Motor.Stop();
            brain.Suspicion.Reset();
        }

        public override void Tick(float deltaTime)
        {
            timer += deltaTime;
            if (timer < duration) return;

            if (Memory.HasLastKnownPosition) brain.ChangeState<SearchState>();
            else brain.ChangeState<PatrolState>();
        }
    }
}
