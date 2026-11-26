using System;
using GraveNight.Items;
using GraveNight.Player.Commands;
using UnityEngine;

namespace GraveNight.Player
{
    /// <summary>
    /// Une cada evento de input con su comando (patrón Command).
    /// Cuando el juego no está en marcha, ignora los comandos de juego
    /// pero deja pasar la pausa.
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerInputHandler : MonoBehaviour
    {
        private PlayerInputReader reader;
        private bool gameplayEnabled = true;

        private ICommand interactCommand;
        private ICommand attackCommand;
        private ICommand flashlightCommand;
        private ICommand nextWeaponCommand;
        private ICommand previousWeaponCommand;
        private ICommand pauseCommand;

        private void Awake()
        {
            // Se piden los componentes directamente (no a PlayerController) porque
            // Unity no garantiza el orden de Awake entre componentes del mismo objeto.
            reader = GetComponent<PlayerInputReader>();
            Inventory inventory = GetComponent<Inventory>();

            interactCommand = new InteractCommand(GetComponent<PlayerInteractor>());
            attackCommand = new AttackCommand(GetComponent<PlayerCombat>());
            flashlightCommand = new ToggleFlashlightCommand(GetComponentInChildren<Flashlight>());
            nextWeaponCommand = new CycleWeaponCommand(inventory, +1);
            previousWeaponCommand = new CycleWeaponCommand(inventory, -1);
            pauseCommand = new PauseCommand();
        }

        private void OnEnable()
        {
            reader.InteractPressed += OnInteract;
            reader.AttackPressed += OnAttack;
            reader.FlashlightPressed += OnFlashlight;
            reader.NextWeaponPressed += OnNextWeapon;
            reader.PreviousWeaponPressed += OnPreviousWeapon;
            reader.PausePressed += OnPause;
        }

        private void OnDisable()
        {
            reader.InteractPressed -= OnInteract;
            reader.AttackPressed -= OnAttack;
            reader.FlashlightPressed -= OnFlashlight;
            reader.NextWeaponPressed -= OnNextWeapon;
            reader.PreviousWeaponPressed -= OnPreviousWeapon;
            reader.PausePressed -= OnPause;
        }

        public void SetGameplayEnabled(bool enabledValue)
        {
            gameplayEnabled = enabledValue;
        }

        private void OnInteract() { ExecuteGameplay(interactCommand); }
        private void OnAttack() { ExecuteGameplay(attackCommand); }
        private void OnFlashlight() { ExecuteGameplay(flashlightCommand); }
        private void OnNextWeapon() { ExecuteGameplay(nextWeaponCommand); }
        private void OnPreviousWeapon() { ExecuteGameplay(previousWeaponCommand); }
        private void OnPause() { pauseCommand.Execute(); }

        private void ExecuteGameplay(ICommand command)
        {
            if (gameplayEnabled) command.Execute();
        }
    }
}
