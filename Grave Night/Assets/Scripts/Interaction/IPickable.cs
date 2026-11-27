using GraveNight.Items;
using GraveNight.Player;

namespace GraveNight.Interaction
{
    /// <summary>Un objeto que se puede recoger del suelo.</summary>
    public interface IPickable
    {
        ItemData Data { get; }

        /// <summary>Intenta dárselo al jugador. Devuelve false si no puede (inventario lleno...).</summary>
        bool TryCollect(PlayerController collector);
    }
}
