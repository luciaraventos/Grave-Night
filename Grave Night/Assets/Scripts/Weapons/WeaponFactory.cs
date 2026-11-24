using System;

namespace GraveNight.Weapons
{
    /// <summary>
    /// Patrón Factory: crea el arma concreta a partir de sus datos.
    /// Añadir un arma nueva = una clase nueva + un caso aquí.
    /// </summary>
    public static class WeaponFactory
    {
        public static IWeapon Create(WeaponData data)
        {
            if (data == null) throw new ArgumentNullException("data");

            switch (data.Type)
            {
                case WeaponType.Bat: return new Bat(data);
                case WeaponType.Bow: return new Bow(data);
                case WeaponType.Urn: return new Urn(data);
                case WeaponType.HighHeel: return new HighHeel(data);
                default: throw new ArgumentOutOfRangeException("data", "Tipo de arma no soportado: " + data.Type);
            }
        }
    }
}
