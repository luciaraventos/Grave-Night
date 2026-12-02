using UnityEngine;

namespace GraveNight.Level
{
    /// <summary>
    /// Parpadeo de una luz (farolas, velas, farolillo de la abuela) para dar ambiente.
    /// La intensidad sigue un ruido de Perlin y, de vez en cuando, la luz se apaga un instante:
    ///   I(t) = I_0 · (1 − a · n(t)),   n(t) ∈ [0, 1]
    /// Solo es decoración: no afecta a la jugabilidad.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class LightFlicker : MonoBehaviour
    {
        [Tooltip("a: cuánto baja la intensidad como máximo (0 = nada, 1 = se apaga).")]
        [SerializeField, Range(0f, 1f)] private float flickerAmount = 0.3f;
        [Tooltip("Velocidad del parpadeo.")]
        [SerializeField, Min(0f)] private float speed = 6f;
        [Tooltip("Probabilidad por segundo de un apagón breve.")]
        [SerializeField, Range(0f, 2f)] private float blackoutChance = 0.1f;
        [SerializeField, Min(0f)] private float blackoutDuration = 0.12f;

        private Light lamp;
        private float baseIntensity;
        private float seed;
        private float blackoutTimer;

        private void Awake()
        {
            lamp = GetComponent<Light>();
            baseIntensity = lamp.intensity;
            seed = Random.value * 100f;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return; // menú o pausa

            if (blackoutTimer > 0f)
            {
                blackoutTimer -= dt;
                lamp.intensity = baseIntensity * 0.05f;
                return;
            }
            if (Random.value < blackoutChance * dt)
            {
                blackoutTimer = blackoutDuration * Random.Range(0.5f, 2f);
            }

            float noise = Mathf.PerlinNoise(seed, Time.time * speed);
            lamp.intensity = baseIntensity * (1f - flickerAmount * noise);
        }
    }
}
