using System;
using System.Collections.Generic;
using GraveNight.Player;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>
    /// Escondite (tumba abierta, hueco del mausoleo). El jugador entra y sale
    /// interactuando. Mantiene una lista estática de todos los escondites
    /// para que la IA pueda puntuarlos al buscar.
    /// </summary>
    public class HidingSpot : MonoBehaviour, IInteractable
    {
        private static readonly List<HidingSpot> all = new List<HidingSpot>();

        /// <summary>Se lanza cuando el jugador entra en un escondite (la IA lo escucha).</summary>
        public static event Action<HidingSpot> PlayerEntered;

        public static IReadOnlyList<HidingSpot> All => all;

        [SerializeField] private Transform hidePoint;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private Transform inspectPoint;

        public PlayerController Occupant { get; private set; }
        public bool IsOccupied => Occupant != null;
        public Transform HidePoint => hidePoint != null ? hidePoint : transform;
        public Transform ExitPoint => exitPoint != null ? exitPoint : transform;

        /// <summary>Punto al que la abuela se acerca para revisar el escondite.</summary>
        public Vector3 InspectPosition => inspectPoint != null ? inspectPoint.position : ExitPoint.position;

        private void OnEnable() { all.Add(this); }
        private void OnDisable() { all.Remove(this); }

        public string GetPrompt(PlayerController player)
        {
            return Occupant == player ? "Salir del escondite" : "Esconderse";
        }

        public bool CanInteract(PlayerController player)
        {
            return Occupant == null || Occupant == player;
        }

        public void Interact(PlayerController player)
        {
            if (Occupant == null)
            {
                Occupant = player;
                player.EnterHiding(this);
                if (PlayerEntered != null) PlayerEntered(this);
            }
            else if (Occupant == player)
            {
                Release();
                player.ExitHiding(this);
            }
        }

        /// <summary>Deja el escondite libre (al salir o al reiniciar la noche).</summary>
        public void Release()
        {
            Occupant = null;
        }
    }
}
