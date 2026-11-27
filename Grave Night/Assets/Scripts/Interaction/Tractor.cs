using GraveNight.Core;
using GraveNight.Items;
using GraveNight.Noise;
using GraveNight.Player;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>Tractor abandonado: final 2. Necesita la llave del mausoleo.</summary>
    public class Tractor : MonoBehaviour, IInteractable
    {
        [SerializeField, Min(0f)] private float engineNoiseRadius = 40f;

        public string GetPrompt(PlayerController player)
        {
            return player.Inventory.HasKey(KeyType.TractorKey) ? "Arrancar el tractor" : "Tractor (sin llave)";
        }

        public bool CanInteract(PlayerController player) { return true; }

        public void Interact(PlayerController player)
        {
            if (!player.Inventory.HasKey(KeyType.TractorKey))
            {
                GameEvents.RaiseMessage("Necesitas la llave del tractor");
                return;
            }
            NoiseSystem.Emit(transform.position, engineNoiseRadius, NoiseSource.PlayerAction);
            GameEvents.RaisePlayerEscaped(EscapeRoute.Tractor);
        }
    }
}
