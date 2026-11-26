using GraveNight.Core;
using GraveNight.Items;

namespace GraveNight.Player.Commands
{
    /// <summary>Interactuar con lo que se está mirando.</summary>
    public class InteractCommand : ICommand
    {
        private readonly PlayerInteractor interactor;
        public InteractCommand(PlayerInteractor interactor) { this.interactor = interactor; }
        public void Execute() { interactor.Interact(); }
    }

    /// <summary>Usar el arma equipada.</summary>
    public class AttackCommand : ICommand
    {
        private readonly PlayerCombat combat;
        public AttackCommand(PlayerCombat combat) { this.combat = combat; }
        public void Execute() { combat.Attack(); }
    }

    /// <summary>Encender o apagar la linterna.</summary>
    public class ToggleFlashlightCommand : ICommand
    {
        private readonly Flashlight flashlight;
        public ToggleFlashlightCommand(Flashlight flashlight) { this.flashlight = flashlight; }
        public void Execute() { flashlight.Toggle(); }
    }

    /// <summary>Cambiar de arma (dirección +1 o -1).</summary>
    public class CycleWeaponCommand : ICommand
    {
        private readonly Inventory inventory;
        private readonly int direction;
        public CycleWeaponCommand(Inventory inventory, int direction) { this.inventory = inventory; this.direction = direction; }
        public void Execute() { inventory.CycleWeapon(direction); }
    }

    /// <summary>Pausar o reanudar (avisa al GameManager mediante un evento).</summary>
    public class PauseCommand : ICommand
    {
        public void Execute() { GameEvents.RaisePauseRequested(); }
    }
}
