using GraveNight.Noise;
using UnityEngine;

namespace GraveNight.AI
{
    /// <summary>
    /// Oído de la abuela. Oye un ruido emitido en x con radio r_s si
    ///   ‖x − g‖ ≤ r_s · multiplicador
    /// Guarda el último ruido oído y lo pasa a la memoria en el siguiente Sense().
    /// </summary>
    public class HearingSensor : MonoBehaviour, ISensor, INoiseListener
    {
        [SerializeField] private GrannyConfig config;

        private bool hasNoise;
        private Vector3 noisePosition;

        private void OnEnable() { NoiseSystem.Register(this); }
        private void OnDisable() { NoiseSystem.Unregister(this); }

        public void OnNoiseHeard(NoiseEvent noise)
        {
            float distance = Vector3.Distance(transform.position, noise.Position);
            if (distance > noise.Radius * config.HearingMultiplier) return;

            hasNoise = true;
            noisePosition = noise.Position;
        }

        public void Sense(IDetectable target, GrannyMemory memory, float time)
        {
            if (!hasNoise) return;
            memory.RegisterNoise(noisePosition);
            hasNoise = false;
        }

        public void ClearPending()
        {
            hasNoise = false;
        }
    }
}
