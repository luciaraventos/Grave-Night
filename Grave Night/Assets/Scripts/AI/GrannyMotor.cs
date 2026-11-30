using UnityEngine;
using UnityEngine.AI;

namespace GraveNight.AI
{
    /// <summary>
    /// Envoltorio del NavMeshAgent (paquete AI Navigation, rutas con A*).
    /// Los estados piden "ve aquí a esta velocidad" sin tocar el agente directamente.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class GrannyMotor : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string speedParameter = "Speed";
        [SerializeField] private float arrivalThreshold = 0.6f;

        private NavMeshAgent agent;

        /// <summary>Multiplicador por dificultad (noches perdidas y enfado).</summary>
        public float SpeedMultiplier { get; set; }

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            SpeedMultiplier = 1f;
        }

        private void Update()
        {
            if (animator != null) animator.SetFloat(speedParameter, agent.velocity.magnitude);
        }

        public void MoveTo(Vector3 destination, float baseSpeed)
        {
            agent.isStopped = false;
            agent.speed = baseSpeed * SpeedMultiplier;
            agent.SetDestination(destination);
        }

        public void Stop()
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        public bool HasArrived
        {
            get
            {
                if (agent.pathPending) return false;
                return agent.remainingDistance <= Mathf.Max(arrivalThreshold, agent.stoppingDistance);
            }
        }

        public void RotateInPlace(float degreesPerSecond, float deltaTime)
        {
            transform.Rotate(Vector3.up, degreesPerSecond * deltaTime);
        }

        public void Warp(Vector3 position, Quaternion rotation)
        {
            agent.Warp(position);
            transform.rotation = rotation;
        }

        /// <summary>Punto aleatorio del NavMesh dentro de un radio (para buscar alrededor).</summary>
        public Vector3 RandomPointAround(Vector3 center, float radius)
        {
            Vector3 candidate = center + Random.insideUnitSphere * radius;
            NavMeshHit hit;
            return NavMesh.SamplePosition(candidate, out hit, radius, NavMesh.AllAreas) ? hit.position : center;
        }
    }
}
