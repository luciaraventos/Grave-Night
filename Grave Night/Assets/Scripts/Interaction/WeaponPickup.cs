using GraveNight.Core;
using GraveNight.Player;
using GraveNight.Weapons;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>Arma en el suelo. Al cogerla, la WeaponFactory crea el arma concreta.</summary>
    public class WeaponPickup : Pickup
    {
        [SerializeField] private WeaponData weaponData;

        public override string GetPrompt(PlayerController player)
        {
            return "Coger " + (weaponData != null ? weaponData.DisplayName : name);
        }

        public override bool TryCollect(PlayerController collector)
        {
            if (collector.Inventory.HasWeaponOfType(weaponData.Type))
            {
                GameEvents.RaiseMessage("Ya llevas " + weaponData.DisplayName);
                return false;
            }
            if (!collector.Inventory.TryAddWeapon(WeaponFactory.Create(weaponData)))
            {
                GameEvents.RaiseMessage("Inventario lleno");
                return false;
            }
            return true;
        }
    }
}
