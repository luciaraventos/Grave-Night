using System.Collections.Generic;
using GraveNight.Core;
using GraveNight.Weapons;
using UnityEngine;

namespace GraveNight.Items
{
    /// <summary>
    /// Inventario del jugador: armas (capacidad limitada, una equipada) y llavero.
    /// Avisa de cada cambio con GameEvents.InventoryChanged para que el HUD se actualice.
    /// </summary>
    public class Inventory : MonoBehaviour
    {
        [SerializeField, Min(1)] private int weaponCapacity = 4;

        private readonly List<IWeapon> weapons = new List<IWeapon>();
        private readonly HashSet<KeyType> keys = new HashSet<KeyType>();
        private int equippedIndex = -1;

        public IReadOnlyList<IWeapon> Weapons => weapons;
        public bool IsFull => weapons.Count >= weaponCapacity;
        public IWeapon EquippedWeapon => equippedIndex >= 0 && equippedIndex < weapons.Count ? weapons[equippedIndex] : null;

        // --- Armas ---

        public bool TryAddWeapon(IWeapon weapon)
        {
            if (weapon == null || IsFull) return false;
            weapons.Add(weapon);
            equippedIndex = weapons.Count - 1; // se equipa el arma recién cogida
            NotifyChanged();
            return true;
        }

        public void RemoveWeapon(IWeapon weapon)
        {
            int index = weapons.IndexOf(weapon);
            if (index < 0) return;

            weapons.RemoveAt(index);
            if (weapons.Count == 0) equippedIndex = -1;
            else if (equippedIndex >= weapons.Count) equippedIndex = weapons.Count - 1;
            NotifyChanged();
        }

        /// <summary>Busca un arma de un tipo concreto (por ejemplo, el arco para cargar flechas).</summary>
        public T FindWeapon<T>() where T : class, IWeapon
        {
            for (int i = 0; i < weapons.Count; i++)
            {
                T match = weapons[i] as T;
                if (match != null) return match;
            }
            return null;
        }

        public bool HasWeaponOfType(WeaponType type)
        {
            for (int i = 0; i < weapons.Count; i++)
            {
                if (weapons[i].Data.Type == type) return true;
            }
            return false;
        }

        public void CycleWeapon(int direction)
        {
            if (weapons.Count < 2) return;
            equippedIndex = (equippedIndex + direction + weapons.Count) % weapons.Count;
            NotifyChanged();
        }

        // --- Llaves ---

        public void AddKey(KeyType key)
        {
            if (keys.Add(key)) NotifyChanged();
        }

        public bool HasKey(KeyType key)
        {
            return keys.Contains(key);
        }

        public int CountKeys(params KeyType[] types)
        {
            int count = 0;
            for (int i = 0; i < types.Length; i++)
            {
                if (keys.Contains(types[i])) count++;
            }
            return count;
        }

        public void NotifyChanged()
        {
            GameEvents.RaiseInventoryChanged();
        }
    }
}
