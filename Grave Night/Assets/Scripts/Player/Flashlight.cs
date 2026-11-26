using GraveNight.Core;
using UnityEngine;

namespace GraveNight.Player
{
    /// <summary>
    /// Linterna (Spot Light de Unity, sin shaders propios).
    /// Gasta batería encendida, parpadea cuando queda poca y se recarga con pilas.
    /// </summary>
    public class Flashlight : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;
        [SerializeField] private Light spotLight;

        private float baseIntensity;

        public float Charge { get; private set; }
        public bool IsOn { get; private set; }
        public bool IsFull => Charge >= 0.999f;

        private void Awake()
        {
            baseIntensity = spotLight != null ? spotLight.intensity : 1f;
            Charge = config.FlashlightStartCharge;
            SetOn(false);
        }

        private void Start()
        {
            GameEvents.RaiseBatteryChanged(Charge);
        }

        private void Update()
        {
            if (!IsOn) return;

            Charge = Mathf.Max(0f, Charge - config.FlashlightDrainPerSecond * Time.deltaTime);
            GameEvents.RaiseBatteryChanged(Charge);

            if (Charge <= 0f)
            {
                SetOn(false);
                return;
            }

            // Parpadeo cuando la batería está baja.
            if (spotLight != null)
            {
                bool low = Charge < config.FlashlightLowThreshold;
                spotLight.intensity = low ? baseIntensity * Random.Range(0.4f, 1f) : baseIntensity;
            }
        }

        public void Toggle()
        {
            if (!IsOn && Charge <= 0f)
            {
                GameEvents.RaiseMessage("La linterna no tiene batería");
                return;
            }
            SetOn(!IsOn);
        }

        public void Recharge(float amount)
        {
            Charge = Mathf.Clamp01(Charge + amount);
            GameEvents.RaiseBatteryChanged(Charge);
        }

        public void SetOn(bool value)
        {
            IsOn = value && Charge > 0f;
            if (spotLight != null) spotLight.enabled = IsOn;
        }
    }
}
