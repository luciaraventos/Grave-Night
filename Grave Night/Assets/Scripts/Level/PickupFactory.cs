using GraveNight.Interaction;
using UnityEngine;

namespace GraveNight.Level
{
    /// <summary>
    /// Patrón Factory: centraliza la creación de objetos recogibles en la escena.
    /// Todos cuelgan de un mismo padre para tener la jerarquía ordenada.
    /// </summary>
    public class PickupFactory
    {
        private readonly Transform parent;

        public PickupFactory(Transform parent)
        {
            this.parent = parent;
        }

        public Pickup Create(Pickup prefab, Transform spawnPoint)
        {
            return Object.Instantiate(prefab, spawnPoint.position, spawnPoint.rotation, parent);
        }
    }
}
