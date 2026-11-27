using GraveNight.Player;

namespace GraveNight.Interaction
{
    /// <summary>
    /// Cualquier objeto del escenario con el que el jugador puede interactuar
    /// mirándolo y pulsando la tecla de interactuar.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Texto que se muestra en pantalla al mirarlo, p. ej. "Coger pila".</summary>
        string GetPrompt(PlayerController player);
        bool CanInteract(PlayerController player);
        void Interact(PlayerController player);
    }
}
