using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GraveNight.Player
{
    /// <summary>
    /// Lee el nuevo Input System. Solo traduce teclas a valores y eventos:
    /// no sabe qué hace cada acción (eso lo deciden los comandos).
    /// Las acciones se asignan en el Inspector desde un Input Actions asset.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        [Header("Acciones continuas")]
        [SerializeField] private InputActionReference move;
        [SerializeField] private InputActionReference look;
        [SerializeField] private InputActionReference run;
        [SerializeField] private InputActionReference crouch;

        [Header("Acciones puntuales")]
        [SerializeField] private InputActionReference interact;
        [SerializeField] private InputActionReference attack;
        [SerializeField] private InputActionReference flashlight;
        [SerializeField] private InputActionReference nextWeapon;
        [SerializeField] private InputActionReference previousWeapon;
        [SerializeField] private InputActionReference pause;

        public event Action InteractPressed;
        public event Action AttackPressed;
        public event Action FlashlightPressed;
        public event Action NextWeaponPressed;
        public event Action PreviousWeaponPressed;
        public event Action PausePressed;

        public Vector2 Move => Read(move);
        public Vector2 Look => Read(look);
        public bool RunHeld => IsPressed(run);
        public bool CrouchHeld => IsPressed(crouch);

        private void OnEnable()
        {
            EnableContinuous(move);
            EnableContinuous(look);
            EnableContinuous(run);
            EnableContinuous(crouch);
            Bind(interact, OnInteract);
            Bind(attack, OnAttack);
            Bind(flashlight, OnFlashlight);
            Bind(nextWeapon, OnNextWeapon);
            Bind(previousWeapon, OnPreviousWeapon);
            Bind(pause, OnPause);
        }

        private void OnDisable()
        {
            Unbind(interact, OnInteract);
            Unbind(attack, OnAttack);
            Unbind(flashlight, OnFlashlight);
            Unbind(nextWeapon, OnNextWeapon);
            Unbind(previousWeapon, OnPreviousWeapon);
            Unbind(pause, OnPause);
        }

        private void OnInteract(InputAction.CallbackContext ctx) { Fire(InteractPressed); }
        private void OnAttack(InputAction.CallbackContext ctx) { Fire(AttackPressed); }
        private void OnFlashlight(InputAction.CallbackContext ctx) { Fire(FlashlightPressed); }
        private void OnNextWeapon(InputAction.CallbackContext ctx) { Fire(NextWeaponPressed); }
        private void OnPreviousWeapon(InputAction.CallbackContext ctx) { Fire(PreviousWeaponPressed); }
        private void OnPause(InputAction.CallbackContext ctx) { Fire(PausePressed); }

        private static void Fire(Action action)
        {
            if (action != null) action();
        }

        private static Vector2 Read(InputActionReference reference)
        {
            return reference != null ? reference.action.ReadValue<Vector2>() : Vector2.zero;
        }

        private static bool IsPressed(InputActionReference reference)
        {
            return reference != null && reference.action.IsPressed();
        }

        private static void EnableContinuous(InputActionReference reference)
        {
            if (reference != null) reference.action.Enable();
        }

        private static void Bind(InputActionReference reference, Action<InputAction.CallbackContext> handler)
        {
            if (reference == null) return;
            reference.action.performed += handler;
            reference.action.Enable();
        }

        private static void Unbind(InputActionReference reference, Action<InputAction.CallbackContext> handler)
        {
            if (reference != null) reference.action.performed -= handler;
        }
    }
}
