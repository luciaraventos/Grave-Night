using GraveNight.Core;
using GraveNight.Items;
using GraveNight.Player;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>Llave del suelo (la escondida o la del tractor).</summary>
    public class KeyPickup : Pickup
    {
        [SerializeField] private KeyType keyType;

        public override bool TryCollect(PlayerController collector)
        {
            collector.Inventory.AddKey(keyType);
            GameEvents.RaiseMessage("Has cogido: " + (data != null ? data.DisplayName : keyType.ToString()));
            return true;
        }
    }
}
