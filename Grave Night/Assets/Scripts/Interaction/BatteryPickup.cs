using GraveNight.Core;
using GraveNight.Player;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>Pila: recarga la linterna.</summary>
    public class BatteryPickup : Pickup
    {
        [SerializeField, Range(0f, 1f)] private float charge = 0.5f;

        public override bool TryCollect(PlayerController collector)
        {
            if (collector.Flashlight.IsFull)
            {
                GameEvents.RaiseMessage("La linterna ya está cargada");
                return false;
            }
            collector.Flashlight.Recharge(charge);
            return true;
        }
    }
}
