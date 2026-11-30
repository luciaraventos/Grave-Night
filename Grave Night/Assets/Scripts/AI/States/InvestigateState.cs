using GraveNight.Core;

namespace GraveNight.AI
{
    /// <summary>Investigar: va al sitio del ruido y mira alrededor. Si no encuentra nada, vuelve a patrullar.</summary>
    public class InvestigateState : GrannyState
    {
        private float lookTimer;

        public InvestigateState(GrannyBrain brain) : base(brain) { }

        public override AlertLevel Alert => AlertLevel.Suspicious;

        public override void Enter()
        {
            GoToNoise();
        }

        public override void Tick(float deltaTime)
        {
            if (TryStartChase()) return;
            if (Memory.HasPendingNoise) GoToNoise(); // un ruido nuevo cambia el destino
            if (!Motor.HasArrived) return;

            Motor.RotateInPlace(Config.LookAroundSpeed, deltaTime);
            lookTimer += deltaTime;
            if (lookTimer >= Config.LookAroundTime) brain.ChangeState<PatrolState>();
        }

        private void GoToNoise()
        {
            lookTimer = 0f;
            Motor.MoveTo(Memory.ConsumeNoise(), Config.InvestigateSpeed);
        }
    }
}
