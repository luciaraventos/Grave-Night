using GraveNight.Core;
using UnityEngine;

namespace GraveNight.Player
{
    /// <summary>Cámara en primera persona: giro horizontal del cuerpo y vertical de la cámara.</summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;
        [SerializeField] private Transform cameraRoot;

        private PlayerInputReader input;
        private float pitch;

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
        }

        private void Update()
        {
            Vector2 delta = input.Look * config.LookSensitivity * GameSettings.Sensitivity;

            transform.Rotate(Vector3.up, delta.x);
            pitch = Mathf.Clamp(pitch - delta.y, -config.MaxPitch, config.MaxPitch);
            cameraRoot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
