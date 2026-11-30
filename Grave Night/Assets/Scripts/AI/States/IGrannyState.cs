using GraveNight.Core;

namespace GraveNight.AI
{
    /// <summary>Estado de la máquina de estados de la abuela (patrón State).</summary>
    public interface IGrannyState
    {
        AlertLevel Alert { get; }
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }
}
