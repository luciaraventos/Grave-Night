namespace GraveNight.Weapons
{
    /// <summary>
    /// Interfaz común de las armas (patrón Strategy).
    /// El jugador usa el arma equipada sin saber cuál es.
    /// </summary>
    public interface IWeapon
    {
        WeaponData Data { get; }
        int RemainingUses { get; }
        bool CanUse { get; }

        /// <summary>Intenta usar el arma. Devuelve true si se ha gastado un uso.</summary>
        bool Use(WeaponContext context);
    }
}
