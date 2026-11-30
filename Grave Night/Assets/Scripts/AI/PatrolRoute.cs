using UnityEngine;

namespace GraveNight.AI
{
    /// <summary>Puntos de patrulla colocados en la escena como hijos vacíos.</summary>
    public class PatrolRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] points;

        public int Count => points != null ? points.Length : 0;

        /// <summary>Punto aleatorio distinto del anterior.</summary>
        public Vector3 GetRandomPoint(int previousIndex, out int chosenIndex)
        {
            chosenIndex = 0;
            if (Count == 0) return transform.position;
            if (Count == 1) return points[0].position;

            do { chosenIndex = Random.Range(0, Count); } while (chosenIndex == previousIndex);
            return points[chosenIndex].position;
        }

        private void OnDrawGizmos()
        {
            if (points == null) return;
            Gizmos.color = Color.cyan;
            for (int i = 0; i < points.Length; i++)
            {
                if (points[i] != null) Gizmos.DrawWireSphere(points[i].position, 0.4f);
            }
        }
    }
}
