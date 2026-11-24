using UnityEngine;

namespace GraveNight.Weapons
{
    /// <summary>
    /// Información que recibe un arma al usarse: desde dónde, hacia dónde,
    /// quién la usa y qué servicio crea los proyectiles.
    /// </summary>
    public struct WeaponContext
    {
        public Vector3 Origin { get; private set; }
        public Vector3 Direction { get; private set; }
        public Transform Owner { get; private set; }
        public ProjectileSpawner Projectiles { get; private set; }

        public WeaponContext(Vector3 origin, Vector3 direction, Transform owner, ProjectileSpawner projectiles)
        {
            Origin = origin;
            Direction = direction.normalized;
            Owner = owner;
            Projectiles = projectiles;
        }
    }
}
