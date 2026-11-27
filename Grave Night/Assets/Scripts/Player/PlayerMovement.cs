using GraveNight.Noise;
using UnityEngine;

namespace GraveNight.Player
{
    /// <summary>
    /// Movimiento en primera persona con CharacterController:
    /// andar, correr, agacharse y gravedad. Emite ruido de pasos.
    /// </summary>
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;
        [SerializeField] private Transform cameraRoot;

        private CharacterController controller;
        private PlayerInputReader input;
        private float verticalVelocity;
        private float stepTimer;
        private float standCameraHeight;

        public bool IsCrouching { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsMoving { get; private set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputReader>();
            if (cameraRoot != null) standCameraHeight = cameraRoot.localPosition.y;
        }

        private void OnDisable()
        {
            IsMoving = false;
            IsRunning = false;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            UpdateCrouch(dt);
            Move(dt);
            EmitFootsteps(dt);
        }

        /// <summary>Mueve al jugador a un punto sin que el CharacterController lo impida.</summary>
        public void Teleport(Vector3 position, Quaternion rotation)
        {
            controller.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            controller.enabled = true;
            verticalVelocity = 0f;
        }

        /// <summary>Al esconderse se desactiva la colisión para poder estar dentro de la tumba.</summary>
        public void SetColliderEnabled(bool value)
        {
            controller.enabled = value;
        }

        private void Move(float dt)
        {
            Vector2 axis = input.Move;
            IsMoving = axis.sqrMagnitude > 0.01f;
            IsRunning = IsMoving && input.RunHeld && !IsCrouching;

            float speed = IsCrouching ? config.CrouchSpeed : (IsRunning ? config.RunSpeed : config.WalkSpeed);
            Vector3 horizontal = (transform.right * axis.x + transform.forward * axis.y) * speed;

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += config.Gravity * dt;

            Vector3 velocity = horizontal + Vector3.up * verticalVelocity;
            controller.Move(velocity * dt);
        }

        private void UpdateCrouch(float dt)
        {
            IsCrouching = input.CrouchHeld;
            float targetHeight = IsCrouching ? config.CrouchHeight : config.StandHeight;
            float k = config.CrouchTransitionSpeed * dt;

            controller.height = Mathf.Lerp(controller.height, targetHeight, k);
            controller.center = new Vector3(0f, controller.height * 0.5f, 0f);

            if (cameraRoot != null)
            {
                float targetCamera = standCameraHeight - (config.StandHeight - targetHeight);
                Vector3 local = cameraRoot.localPosition;
                local.y = Mathf.Lerp(local.y, targetCamera, k);
                cameraRoot.localPosition = local;
            }
        }

        private void EmitFootsteps(float dt)
        {
            if (!IsMoving || !controller.isGrounded) return;

            stepTimer -= dt;
            if (stepTimer > 0f) return;

            float radius = IsCrouching ? config.CrouchNoiseRadius : (IsRunning ? config.RunNoiseRadius : config.WalkNoiseRadius);
            NoiseSystem.Emit(transform.position, radius, NoiseSource.Footstep);
            stepTimer = IsRunning ? config.StepInterval * 0.6f : config.StepInterval;
        }
    }
}
