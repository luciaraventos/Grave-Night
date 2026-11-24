using UnityEngine;

namespace GraveNight.Weapons
{
    /// <summary>
    /// Arco: dispara flechas en línea recta. Cada flecha es un uso.
    /// No se descarta al vaciarse: se recarga recogiendo flechas.
    /// </summary>
    public class Bow : ProjectileWeapon
    {
        public Bow(WeaponData data) : base(data) { }

        public int Arrows => RemainingUses;
        public bool IsFull => RemainingUses >= Data.MaxUses;

        /// <summary>Añade flechas sin superar el máximo. Devuelve true si cabía alguna.</summary>
        public bool AddArrows(int amount)
        {
            if (IsFull || amount <= 0) return false;
            RemainingUses = Mathf.Min(Data.MaxUses, RemainingUses + amount);
            return true;
        }

        protected override Vector3 GetLaunchVelocity(WeaponContext context)
        {
            return context.Direction * Data.ProjectileSpeed;
        }
    }
}
