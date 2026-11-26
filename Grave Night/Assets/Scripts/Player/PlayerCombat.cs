using GraveNight.Items;
using GraveNight.Weapons;
using UnityEngine;

namespace GraveNight.Player
{
    /// <summary>
    /// Usa el arma equipada. No sabe qué arma es: solo llama a IWeapon.Use()
    /// (patrón Strategy). Gestiona el tiempo entre usos y descarta armas gastadas.
    /// </summary>
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private Transform aimPoint;
        [SerializeField] private ProjectileSpawner projectileSpawner;

        private PlayerController player;
        private float nextUseTime;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
        }

        public void Attack()
        {
            if (player.IsHidden) return;

            Inventory inventory = player.Inventory;
            IWeapon weapon = inventory.EquippedWeapon;
            if (weapon == null || !weapon.CanUse || Time.time < nextUseTime) return;

            WeaponContext context = new WeaponContext(aimPoint.position, aimPoint.forward, transform, projectileSpawner);
            if (!weapon.Use(context)) return;

            nextUseTime = Time.time + weapon.Data.Cooldown;

            if (weapon.RemainingUses <= 0 && weapon.Data.DiscardWhenEmpty) inventory.RemoveWeapon(weapon);
            else inventory.NotifyChanged();
        }
    }
}
