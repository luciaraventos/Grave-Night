using GraveNight.Core;

namespace GraveNight.AI
{
    /// <summary>
    /// Base de los estados de la abuela: guarda la referencia al cerebro
    /// y ofrece las transiciones comunes (ver al jugador, oír un ruido).
    /// </summary>
    public abstract class GrannyState : IGrannyState
    {
        protected readonly GrannyBrain brain;

        protected GrannyState(GrannyBrain brain)
        {
            this.brain = brain;
        }

        public abstract AlertLevel Alert { get; }
        public virtual void Enter() { }
        public abstract void Tick(float deltaTime);
        public virtual void Exit() { }

        protected GrannyConfig Config => brain.Config;
        protected GrannyMemory Memory => brain.Memory;
        protected GrannyMotor Motor => brain.Motor;

        /// <summary>Medidor lleno → Persecución.</summary>
        protected bool TryStartChase()
        {
            if (!brain.Suspicion.IsFull) return false;
            brain.ChangeState<ChaseState>();
            return true;
        }

        /// <summary>Ruido pendiente → Investigar.</summary>
        protected bool TryInvestigateNoise()
        {
            if (!Memory.HasPendingNoise) return false;
            brain.ChangeState<InvestigateState>();
            return true;
        }
    }
}
