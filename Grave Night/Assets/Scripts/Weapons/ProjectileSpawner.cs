using System.Collections.Generic;
using GraveNight.Utils;
using UnityEngine;

namespace GraveNight.Weapons
{
    /// <summary>
    /// Crea proyectiles usando un ObjectPool por cada prefab (patrón Object Pool).
    /// Va en el jugador; las armas lo reciben en el WeaponContext.
    /// </summary>
    public class ProjectileSpawner : MonoBehaviour
    {
        [SerializeField, Min(0)] private int prewarmPerPrefab = 3;

        private readonly Dictionary<Projectile, ObjectPool<Projectile>> pools =
            new Dictionary<Projectile, ObjectPool<Projectile>>();

        private Transform poolRoot;

        private void Awake()
        {
            poolRoot = new GameObject("ProjectilePool").transform;
        }

        public Projectile Spawn(Projectile prefab, Vector3 position, Quaternion rotation)
        {
            ObjectPool<Projectile> pool = GetPool(prefab);
            Projectile projectile = pool.Get(position, rotation);
            projectile.SetReleaseAction(pool.Release);
            return projectile;
        }

        private ObjectPool<Projectile> GetPool(Projectile prefab)
        {
            ObjectPool<Projectile> pool;
            if (!pools.TryGetValue(prefab, out pool))
            {
                pool = new ObjectPool<Projectile>(prefab, prewarmPerPrefab, poolRoot);
                pools.Add(prefab, pool);
            }
            return pool;
        }
    }
}
