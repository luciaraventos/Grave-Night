using GraveNight.AI;
using GraveNight.Core;
using GraveNight.Interaction;
using GraveNight.Items;
using UnityEngine;

namespace GraveNight.Player
{
    /// <summary>
    /// Fachada del jugador: reúne sus componentes (movimiento, cámara, linterna,
    /// interacción, combate, inventario) y expone a la IA solo lo que necesita
    /// mediante IDetectable. También gestiona esconderse y reaparecer.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerLook), typeof(Inventory))]
    public class PlayerController : MonoBehaviour, IDetectable
    {
        [SerializeField] private Transform spawnPoint;
        [Tooltip("Punto (pecho) al que apunta el raycast de visión de la abuela.")]
        [SerializeField] private Transform visibilityPoint;

        private PlayerMovement movement;
        private PlayerLook look;
        private PlayerInputHandler inputHandler;
        private bool controlEnabled = true;
        private bool modalOpen;

        public Inventory Inventory { get; private set; }
        public Flashlight Flashlight { get; private set; }
        public PlayerInteractor Interactor { get; private set; }
        public PlayerCombat Combat { get; private set; }
        public HidingSpot CurrentHidingSpot { get; private set; }

        // --- IDetectable ---
        public Vector3 Position => transform.position;
        public Vector3 VisibilityPoint => visibilityPoint != null ? visibilityPoint.position : transform.position + Vector3.up;
        public bool IsHidden => CurrentHidingSpot != null;
        public bool IsLightOn => Flashlight != null && Flashlight.IsOn;
        public bool IsCrouching => movement.IsCrouching;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            look = GetComponent<PlayerLook>();
            Inventory = GetComponent<Inventory>();
            Flashlight = GetComponentInChildren<Flashlight>();
            Interactor = GetComponent<PlayerInteractor>();
            Combat = GetComponent<PlayerCombat>();
            inputHandler = GetComponent<PlayerInputHandler>();
        }

        private void OnEnable()
        {
            GameEvents.StateChanged += OnGameStateChanged;
            GameEvents.NightRestarted += OnNightRestarted;
            GameEvents.ModalPanelChanged += OnModalPanelChanged;
        }

        private void OnDisable()
        {
            GameEvents.StateChanged -= OnGameStateChanged;
            GameEvents.NightRestarted -= OnNightRestarted;
            GameEvents.ModalPanelChanged -= OnModalPanelChanged;
        }

        // --- Esconderse (lo llama HidingSpot) ---

        public void EnterHiding(HidingSpot spot)
        {
            CurrentHidingSpot = spot;
            if (Flashlight != null) Flashlight.SetOn(false);
            movement.SetColliderEnabled(false);
            transform.SetPositionAndRotation(spot.HidePoint.position, spot.HidePoint.rotation);
            ApplyControlState();
        }

        public void ExitHiding(HidingSpot spot)
        {
            CurrentHidingSpot = null;
            movement.Teleport(spot.ExitPoint.position, spot.ExitPoint.rotation);
            ApplyControlState();
        }

        // --- Reacciones a eventos ---

        private void OnGameStateChanged(GameStateId state)
        {
            controlEnabled = state == GameStateId.Playing;
            ApplyControlState();
        }

        private void OnModalPanelChanged(bool open)
        {
            modalOpen = open;
            ApplyControlState();
        }

        /// <summary>Nueva noche: sale del escondite y vuelve al punto inicial. Los objetos se conservan.</summary>
        private void OnNightRestarted(int nightsLost)
        {
            if (CurrentHidingSpot != null)
            {
                CurrentHidingSpot.Release();
                CurrentHidingSpot = null;
            }
            if (spawnPoint != null) movement.Teleport(spawnPoint.position, spawnPoint.rotation);
            ApplyControlState();
        }

        private void ApplyControlState()
        {
            bool canAct = controlEnabled && !modalOpen;
            movement.enabled = canAct && !IsHidden;
            look.enabled = canAct;
            if (Interactor != null) Interactor.enabled = canAct;
            if (inputHandler != null) inputHandler.SetGameplayEnabled(canAct);
        }
    }
}
