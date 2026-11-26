using GraveNight.Core;
using GraveNight.Items;
using GraveNight.Player;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>Verja principal: final 1. Necesita las dos llaves.</summary>
    public class Gate : MonoBehaviour, IInteractable
    {
        private static readonly KeyType[] RequiredKeys = { KeyType.GateKeyHidden, KeyType.GateKeyGranny };

        public string GetPrompt(PlayerController player)
        {
            int count = player.Inventory.CountKeys(RequiredKeys);
            return count == RequiredKeys.Length
                ? "Abrir la verja"
                : "Verja cerrada (" + count + "/" + RequiredKeys.Length + " llaves)";
        }

        public bool CanInteract(PlayerController player) { return true; }

        public void Interact(PlayerController player)
        {
            if (player.Inventory.CountKeys(RequiredKeys) == RequiredKeys.Length)
            {
                GameEvents.RaisePlayerEscaped(EscapeRoute.MainGate);
            }
            else
            {
                GameEvents.RaiseMessage("La verja tiene dos cerraduras");
            }
        }
    }
}
