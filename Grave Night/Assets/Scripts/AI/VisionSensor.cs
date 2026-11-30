using UnityEngine;

namespace GraveNight.AI
{
    /// <summary>
    /// Vista de la abuela. Te ve si se cumplen las tres condiciones:
    ///   1) ‖p − g‖ ≤ r_v          (estás lo bastante cerca)
    ///   2) f̂ · (p − g)/‖p − g‖ ≥ cos(θ/2)   (estás dentro del cono)
    ///   3) el raycast g → p no choca con nada
    /// con r_v = r_0 · m · (1 + α·L) · (1 − β·A), donde m es el multiplicador por noches.
    /// </summary>
    public class VisionSensor : MonoBehaviour, ISensor
    {
        [SerializeField] private GrannyConfig config;
        [SerializeField] private Transform eyes;

        /// <summary>m: lo sube el cerebro al perder noches.</summary>
        public float RangeMultiplier { get; set; }

        public float LastDistance { get; private set; }

        private void Awake()
        {
            RangeMultiplier = 1f;
            if (eyes == null) eyes = transform;
        }

        public void Sense(IDetectable target, GrannyMemory memory, float time)
        {
            bool visible = CanSee(target);
            memory.UpdateSight(visible, target.Position, time);
        }

        public float CurrentRange(IDetectable target)
        {
            float l = target.IsLightOn ? 1f : 0f;
            float a = target.IsCrouching ? 1f : 0f;
            return config.BaseVisionRange * RangeMultiplier * (1f + config.FlashlightFactor * l) * (1f - config.CrouchFactor * a);
        }

        public bool CanSee(IDetectable target)
        {
            if (target == null || target.IsHidden) return false;

            Vector3 origin = eyes.position;
            Vector3 toTarget = target.VisibilityPoint - origin;
            float distance = toTarget.magnitude;
            LastDistance = distance;

            // 1) Distancia
            if (distance > CurrentRange(target)) return false;

            // 2) Cono de visión
            float cosHalfFov = Mathf.Cos(config.FieldOfView * 0.5f * Mathf.Deg2Rad);
            if (Vector3.Dot(eyes.forward, toTarget / distance) < cosHalfFov) return false;

            // 3) Línea de visión libre: si el rayo choca con algo, solo vale si es el propio jugador.
            RaycastHit hit;
            if (!Physics.Raycast(origin, toTarget / distance, out hit, distance,
                    config.VisionObstacles, QueryTriggerInteraction.Ignore))
            {
                return true;
            }
            return hit.collider.GetComponentInParent<IDetectable>() == target;
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null) return;
            Transform from = eyes != null ? eyes : transform;
            float range = config.BaseVisionRange * (Application.isPlaying ? RangeMultiplier : 1f);
            Vector3 left = Quaternion.Euler(0f, -config.FieldOfView * 0.5f, 0f) * from.forward;
            Vector3 right = Quaternion.Euler(0f, config.FieldOfView * 0.5f, 0f) * from.forward;
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(from.position, left * range);
            Gizmos.DrawRay(from.position, right * range);
            Gizmos.DrawWireSphere(from.position, range);
        }
    }
}
