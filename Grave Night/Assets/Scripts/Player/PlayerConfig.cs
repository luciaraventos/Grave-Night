using UnityEngine;

namespace GraveNight.Player
{
    /// <summary>Valores de diseño del jugador (velocidades, ruidos, linterna).</summary>
    [CreateAssetMenu(menuName = "Grave Night/Player Config", fileName = "PlayerConfig")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Movimiento")]
        [SerializeField] private float walkSpeed = 3f;
        [SerializeField] private float runSpeed = 5.5f;
        [SerializeField] private float crouchSpeed = 1.6f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float standHeight = 1.8f;
        [SerializeField] private float crouchHeight = 1.0f;
        [SerializeField] private float crouchTransitionSpeed = 8f;

        [Header("Cámara")]
        [SerializeField] private float lookSensitivity = 0.12f;
        [SerializeField] private float maxPitch = 85f;

        [Header("Ruido de pasos (radio en metros)")]
        [SerializeField] private float walkNoiseRadius = 4f;
        [SerializeField] private float runNoiseRadius = 12f;
        [SerializeField] private float crouchNoiseRadius = 0f;
        [SerializeField] private float stepInterval = 0.5f;

        [Header("Interacción")]
        [SerializeField] private float interactRange = 2.5f;

        [Header("Linterna")]
        [Tooltip("Batería que se gasta por segundo encendida (1 = batería completa).")]
        [SerializeField] private float flashlightDrainPerSecond = 0.02f;
        [SerializeField, Range(0f, 1f)] private float flashlightStartCharge = 0.6f;
        [SerializeField, Range(0f, 1f)] private float flashlightLowThreshold = 0.15f;

        public float WalkSpeed => walkSpeed;
        public float RunSpeed => runSpeed;
        public float CrouchSpeed => crouchSpeed;
        public float Gravity => gravity;
        public float StandHeight => standHeight;
        public float CrouchHeight => crouchHeight;
        public float CrouchTransitionSpeed => crouchTransitionSpeed;
        public float LookSensitivity => lookSensitivity;
        public float MaxPitch => maxPitch;
        public float WalkNoiseRadius => walkNoiseRadius;
        public float RunNoiseRadius => runNoiseRadius;
        public float CrouchNoiseRadius => crouchNoiseRadius;
        public float StepInterval => stepInterval;
        public float InteractRange => interactRange;
        public float FlashlightDrainPerSecond => flashlightDrainPerSecond;
        public float FlashlightStartCharge => flashlightStartCharge;
        public float FlashlightLowThreshold => flashlightLowThreshold;
    }
}
