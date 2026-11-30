using System.Collections.Generic;
using GraveNight.Core;
using GraveNight.Interaction;

namespace GraveNight.AI
{
    /// <summary>
    /// Buscar: va al último punto conocido y revisa los escondites cercanos
    /// por orden de prioridad (HidingSpotScorer). Si encuentra al jugador, lo atrapa.
    /// Si se acaba el tiempo, vuelve a patrullar.
    /// </summary>
    public class SearchState : GrannyState
    {
        private readonly Queue<HidingSpot> spotsToCheck = new Queue<HidingSpot>();
        private HidingSpot currentSpot;
        private float timer;

        public SearchState(GrannyBrain brain) : base(brain) { }

        public override AlertLevel Alert => AlertLevel.Suspicious;

        public override void Enter()
        {
            timer = 0f;
            currentSpot = null;
            spotsToCheck.Clear();

            if (!Memory.HasLastKnownPosition)
            {
                brain.ChangeState<PatrolState>();
                return;
            }

            brain.Suspicion.Set(Config.SearchStartSuspicion);
            List<HidingSpot> ranked = HidingSpotScorer.Rank(Memory.LastKnownPosition, Memory.SeenHidingSpot,
                Config.SearchRadius, Config.UnseenSpotWeight, Config.MaxSpotsToCheck);
            for (int i = 0; i < ranked.Count; i++) spotsToCheck.Enqueue(ranked[i]);

            Motor.MoveTo(Memory.LastKnownPosition, Config.SearchSpeed);
        }

        public override void Tick(float deltaTime)
        {
            if (TryStartChase() || TryInvestigateNoise()) return;

            timer += deltaTime;
            if (timer >= Config.SearchDuration)
            {
                brain.ChangeState<PatrolState>();
                return;
            }

            if (!Motor.HasArrived) return;

            if (currentSpot != null && currentSpot.IsOccupied)
            {
                brain.CatchPlayer();
                return;
            }

            GoToNextPlace();
        }

        public override void Exit()
        {
            Memory.ForgetHidingSpot();
        }

        private void GoToNextPlace()
        {
            if (spotsToCheck.Count > 0)
            {
                currentSpot = spotsToCheck.Dequeue();
                Motor.MoveTo(currentSpot.InspectPosition, Config.SearchSpeed);
                return;
            }

            // Sin más escondites: deambula cerca del último punto conocido.
            currentSpot = null;
            Motor.MoveTo(Motor.RandomPointAround(Memory.LastKnownPosition, Config.SearchRadius * 0.5f), Config.SearchSpeed);
        }
    }
}
