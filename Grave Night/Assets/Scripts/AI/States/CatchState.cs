using GraveNight.Core;

namespace GraveNight.AI
{
    /// <summary>Captura: se queda quieta hasta que el GameManager reinicia la noche.</summary>
    public class CatchState : GrannyState
    {
        public CatchState(GrannyBrain brain) : base(brain) { }

        public override AlertLevel Alert => AlertLevel.Chasing;

        public override void Enter()
        {
            Motor.Stop();
        }

        public override void Tick(float deltaTime) { }
    }
}
