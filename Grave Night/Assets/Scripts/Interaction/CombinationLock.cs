using GraveNight.Core;
using GraveNight.Noise;
using GraveNight.Player;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>
    /// Candado de 4 dígitos del mausoleo. Al interactuar pide a la UI
    /// el panel de código; si el código es correcto abre la puerta.
    /// Equivocarse hace algo de ruido.
    /// </summary>
    public class CombinationLock : MonoBehaviour, IInteractable, ICodeReceiver
    {
        [SerializeField] private Door door;
        [SerializeField, Min(0f)] private float wrongCodeNoiseRadius = 6f;

        private string code = "0000";
        private bool unlocked;

        public int CodeLength => code.Length;

        /// <summary>Lo asigna el ItemSpawner al empezar cada partida.</summary>
        public void SetCode(string newCode)
        {
            code = newCode;
        }

        public string GetPrompt(PlayerController player)
        {
            return "Introducir código del candado";
        }

        public bool CanInteract(PlayerController player)
        {
            return !unlocked;
        }

        public void Interact(PlayerController player)
        {
            GameEvents.RaiseCodeEntryRequested(this);
        }

        public bool TrySubmitCode(string attempt)
        {
            if (unlocked) return true;

            if (attempt == code)
            {
                unlocked = true;
                if (door != null) door.Open();
                GameEvents.RaiseMessage("El candado se abre");
                return true;
            }

            NoiseSystem.Emit(transform.position, wrongCodeNoiseRadius, NoiseSource.PlayerAction);
            GameEvents.RaiseMessage("Código incorrecto");
            return false;
        }
    }
}
