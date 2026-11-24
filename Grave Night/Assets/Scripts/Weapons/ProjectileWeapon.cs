using UnityEngine;

namespace GraveNight.Weapons
{
    /// <summary>
    /// Base de las armas que lanzan un proyectil (arco, urna, tacón).
    /// Las subclases solo cambian la trayectoria (GetLaunchVelocity).
    /// </summary>
    public abstract class ProjectileWeapon : Weapon
    {
        private const float SpawnDistance = 0.6f;

        protected ProjectileWeapon(WeaponData data) : base(data) { }

        protected override bool PerformAttack(WeaponContext context)
        {
            if (Data.ProjectilePrefab == null || context.Projectiles == null)
            {
                Debug.LogWarning("Falta el prefab de proyectil o el ProjectileSpawner para " + Data.DisplayName);
                return false;
            }

            Vector3 spawnPosition = context.Origin + context.Direction * SpawnDistance;
            Quaternion rotation = Quaternion.LookRotation(context.Direction);
            Projectile projectile = context.Projectiles.Spawn(Data.ProjectilePrefab, spawnPosition, rotation);

            ImpactSettings impact = new ImpactSettings(Data.StunDuration, Data.ImpactNoiseRadius);
            projectile.Launch(GetLaunchVelocity(context), impact, context.Owner);
            return true;
        }

        /// <summary>Por defecto se lanza con algo de parábola hacia arriba.</summary>
        protected virtual Vector3 GetLaunchVelocity(WeaponContext context)
        {
            Vector3 direction = (context.Direction + Vector3.up * Data.ThrowArc).normalized;
            return direction * Data.ProjectileSpeed;
        }
    }
}
