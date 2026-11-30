using GraveNight.Core;

namespace GraveNight.AI
{
    /// <summary>Patrulla: recorre puntos aleatorios de la ruta, esperando un poco en cada uno.</summary>
    public class PatrolState : GrannyState
    {
        private int currentIndex = -1;
        private float waitTimer;

        public PatrolState(GrannyBrain brain) : base(brain) { }

        public override AlertLevel Alert => AlertLevel.Calm;

        public override void Enter()
        {
            GoToNextPoint();
        }

        public override void Tick(float deltaTime)
        {
            if (TryStartChase() || TryInvestigateNoise()) return;
            if (!Motor.HasArrived) return;

            waitTimer -= deltaTime;
            if (waitTimer <= 0f) GoToNextPoint();
        }

        private void GoToNextPoint()
        {
            waitTimer = Config.PatrolWaitTime;
            if (brain.Route == null) return;
            Motor.MoveTo(brain.Route.GetRandomPoint(currentIndex, out currentIndex), Config.PatrolSpeed);
        }
    }
}
