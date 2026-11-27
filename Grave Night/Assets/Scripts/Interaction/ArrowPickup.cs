using GraveNight.Core;
using GraveNight.Player;
using GraveNight.Weapons;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>Flecha suelta: solo se puede coger si llevas el arco y no está lleno.</summary>
    public class ArrowPickup : Pickup
    {
        [SerializeField, Min(1)] private int arrows = 1;

        public override bool TryCollect(PlayerController collector)
        {
            Bow bow = collector.Inventory.FindWeapon<Bow>();
            if (bow == null)
            {
                GameEvents.RaiseMessage("Necesitas un arco");
                return false;
            }
            if (!bow.AddArrows(arrows))
            {
                GameEvents.RaiseMessage("No te caben más flechas");
                return false;
            }
            collector.Inventory.NotifyChanged();
            return true;
        }
    }
}
