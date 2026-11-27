using UnityEngine;

namespace GraveNight.AI
{
    /// <summary>
    /// Parámetros de la IA de la abuela (ScriptableObject).
    /// Los nombres siguen la notación de la propuesta: r_0, α, β, k_v, k_d, w_0...
    /// </summary>
    [CreateAssetMenu(menuName = "Grave Night/Granny Config", fileName = "GrannyConfig")]
    public class GrannyConfig : ScriptableObject
    {
        [Header("Velocidades (m/s)")]
        [SerializeField] private float patrolSpeed = 1.8f;
        [SerializeField] private float investigateSpeed = 2.6f;
        [SerializeField] private float searchSpeed = 2.8f;
        [SerializeField] private float chaseSpeed = 4.2f;

        [Header("Vista")]
        [Tooltip("r_0: alcance de visión base (linterna apagada, de pie).")]
        [SerializeField] private float baseVisionRange = 15f;
        [Tooltip("θ: campo de visión total en grados.")]
        [SerializeField, Range(10f, 180f)] private float fieldOfView = 110f;
        [Tooltip("α: cuánto aumenta el alcance con la linterna encendida.")]
        [SerializeField, Range(0f, 1f)] private float flashlightFactor = 0.5f;
        [Tooltip("β: cuánto se reduce el alcance si el jugador va agachado.")]
        [SerializeField, Range(0f, 1f)] private float crouchFactor = 0.4f;
        [Tooltip("Capas que bloquean la vista (tumbas, árboles, paredes).")]
        [SerializeField] private LayerMask visionObstacles = ~0;

        [Header("Sospecha")]
        [Tooltip("k_v: velocidad a la que se llena el medidor mientras te ve.")]
        [SerializeField] private float suspicionGain = 1.5f;
        [Tooltip("k_d: velocidad a la que se vacía cuando no te ve.")]
        [SerializeField] private float suspicionDecay = 0.4f;
        [Tooltip("Si te ve más cerca que esto, el medidor se llena al instante.")]
        [SerializeField] private float instantDetectionRange = 3f;
        [Tooltip("Sospecha con la que empieza a buscar (para reaccionar rápido si te vuelve a ver).")]
        [SerializeField, Range(0f, 1f)] private float searchStartSuspicion = 0.6f;

        [Header("Oído")]
        [Tooltip("Multiplicador sobre el radio de cada ruido.")]
        [SerializeField] private float hearingMultiplier = 1f;

        [Header("Captura y persecución")]
        [SerializeField] private float catchDistance = 1.4f;
        [Tooltip("Segundos sin verte antes de pasar de Persecución a Buscar.")]
        [SerializeField] private float loseSightGrace = 1.5f;

        [Header("Investigar y patrullar")]
        [SerializeField] private float lookAroundTime = 3f;
        [SerializeField] private float lookAroundSpeed = 90f;
        [SerializeField] private float patrolWaitTime = 1.5f;

        [Header("Búsqueda en escondites")]
        [SerializeField] private float searchDuration = 20f;
        [SerializeField] private float searchRadius = 15f;
        [SerializeField, Min(1)] private int maxSpotsToCheck = 3;
        [Tooltip("w_0: peso de un escondite en el que NO te vio entrar (el visto vale 1).")]
        [SerializeField, Range(0f, 1f)] private float unseenSpotWeight = 0.3f;

        [Header("Dificultad")]
        [Tooltip("γ_v: aumento de velocidad por cada noche perdida.")]
        [SerializeField] private float speedPerNight = 0.15f;
        [Tooltip("γ_r: aumento de r_0 por cada noche perdida.")]
        [SerializeField] private float visionPerNight = 0.15f;
        [Tooltip("δ: aumento de velocidad por cada aturdimiento (va más enfadada).")]
        [SerializeField] private float speedPerStun = 0.1f;
        [SerializeField, Min(0)] private int maxAngerStacks = 3;

        public float PatrolSpeed => patrolSpeed;
        public float InvestigateSpeed => investigateSpeed;
        public float SearchSpeed => searchSpeed;
        public float ChaseSpeed => chaseSpeed;
        public float BaseVisionRange => baseVisionRange;
        public float FieldOfView => fieldOfView;
        public float FlashlightFactor => flashlightFactor;
        public float CrouchFactor => crouchFactor;
        public LayerMask VisionObstacles => visionObstacles;
        public float SuspicionGain => suspicionGain;
        public float SuspicionDecay => suspicionDecay;
        public float InstantDetectionRange => instantDetectionRange;
        public float SearchStartSuspicion => searchStartSuspicion;
        public float HearingMultiplier => hearingMultiplier;
        public float CatchDistance => catchDistance;
        public float LoseSightGrace => loseSightGrace;
        public float LookAroundTime => lookAroundTime;
        public float LookAroundSpeed => lookAroundSpeed;
        public float PatrolWaitTime => patrolWaitTime;
        public float SearchDuration => searchDuration;
        public float SearchRadius => searchRadius;
        public int MaxSpotsToCheck => maxSpotsToCheck;
        public float UnseenSpotWeight => unseenSpotWeight;
        public float SpeedPerNight => speedPerNight;
        public float VisionPerNight => visionPerNight;
        public float SpeedPerStun => speedPerStun;
        public int MaxAngerStacks => maxAngerStacks;
    }
}
