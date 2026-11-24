using GraveNight.Noise;

namespace GraveNight.Weapons
{
    /// <summary>
    /// Clase base de las armas. Use() es un método plantilla (Template Method):
    /// comprueba los usos, delega el ataque concreto en PerformAttack(),
    /// descuenta el uso y emite el ruido.
    /// Son clases C# normales: el arma vive en el inventario, no en la escena.
    /// </summary>
    public abstract class Weapon : IWeapon
    {
        public WeaponData Data { get; private set; }
        public int RemainingUses { get; protected set; }
        public virtual bool CanUse => RemainingUses > 0;

        protected Weapon(WeaponData data)
        {
            Data = data;
            RemainingUses = data.MaxUses;
        }

        public bool Use(WeaponContext context)
        {
            if (!CanUse) return false;

            bool consumed = PerformAttack(context);
            if (!consumed) return false;

            RemainingUses--;
            NoiseSystem.Emit(context.Origin, Data.UseNoiseRadius, NoiseSource.PlayerAction);
            return true;
        }

        /// <summary>Ataque concreto de cada arma. Devuelve true si debe gastar un uso.</summary>
        protected abstract bool PerformAttack(WeaponContext context);
    }
}
