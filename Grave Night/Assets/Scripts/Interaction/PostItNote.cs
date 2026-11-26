using GraveNight.Core;
using GraveNight.Player;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>Post-it con el código del candado. Se puede leer las veces que haga falta.</summary>
    public class PostItNote : MonoBehaviour, IInteractable
    {
        private string code = "0000";

        public void SetCode(string newCode)
        {
            code = newCode;
        }

        public string GetPrompt(PlayerController player) { return "Leer post-it"; }
        public bool CanInteract(PlayerController player) { return true; }

        public void Interact(PlayerController player)
        {
            GameEvents.RaiseNoteOpened("Hay unos números escritos a mano:\n\n" + code);
        }
    }
}
