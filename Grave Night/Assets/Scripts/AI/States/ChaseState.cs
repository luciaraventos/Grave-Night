using GraveNight.Core;
using UnityEngine;

namespace GraveNight.AI
{
    /// <summary>
    /// Persecución: corre hacia el jugador mientras lo ve. Si lo alcanza, lo atrapa;
    /// si lo pierde de vista un rato, pasa a Buscar.
    /// </summary>
    public class ChaseState : GrannyState
    {
        public ChaseState(GrannyBrain brain) : base(brain) { }

        public override AlertLevel Alert => AlertLevel.Chasing;

        public override void Enter()
        {
            Memory.ForgetHidingSpot();
        }

        public override void Tick(float deltaTime)
        {
            IDetectable target = brain.Target;

            if (Memory.TargetVisible)
            {
                Motor.MoveTo(target.Position, Config.ChaseSpeed);
                if (!target.IsHidden && Vector3.Distance(brain.transform.position, target.Position) <= Config.CatchDistance)
                {
                    brain.CatchPlayer();
                }
                return;
            }

            // No lo ve: sigue hacia el último punto conocido durante un margen.
            Motor.MoveTo(Memory.LastKnownPosition, Config.ChaseSpeed);
            if (!Memory.WasSeenRecently(Time.time, Config.LoseSightGrace) || Memory.SeenHidingSpot != null)
            {
                brain.ChangeState<SearchState>();
            }
        }
    }
}
