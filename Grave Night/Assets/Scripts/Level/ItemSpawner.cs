using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GraveNight.Level
{
    // Dentro del namespace: así "Pickup" es GraveNight.Interaction.Pickup y no la clase
    // Pickup (sin namespace) que trae la plantilla de Unity.
    using GraveNight.Interaction;

    /// <summary>
    /// Prepara cada partida: genera el código del candado, coloca el post-it
    /// en una posición aleatoria y reparte los objetos (llave escondida, pilas,
    /// flechas...) en puntos aleatorios usando la PickupFactory.
    /// </summary>
    public class ItemSpawner : MonoBehaviour
    {
        [Serializable]
        private class SpawnGroup
        {
            public string label = "Grupo";
            public Pickup prefab;
            [Min(0)] public int count = 1;
            public Transform[] candidatePoints;
        }

        [Header("Código del mausoleo")]
        [SerializeField] private CombinationLock mausoleumLock;
        [SerializeField] private PostItNote postIt;
        [SerializeField] private Transform[] postItPoints;
        [SerializeField, Range(3, 6)] private int codeLength = 4;

        [Header("Objetos aleatorios")]
        [SerializeField] private SpawnGroup[] groups;

        public string CurrentCode { get; private set; }

        private void Awake()
        {
            PickupFactory factory = new PickupFactory(transform);
            SetupCode();
            for (int i = 0; i < groups.Length; i++) SpawnGroupItems(factory, groups[i]);
        }

        private void SetupCode()
        {
            CurrentCode = GenerateCode(codeLength);
            if (mausoleumLock != null) mausoleumLock.SetCode(CurrentCode);
            if (postIt == null) return;

            postIt.SetCode(CurrentCode);
            if (postItPoints != null && postItPoints.Length > 0)
            {
                Transform point = postItPoints[Random.Range(0, postItPoints.Length)];
                postIt.transform.SetPositionAndRotation(point.position, point.rotation);
            }
        }

        private static string GenerateCode(int length)
        {
            char[] digits = new char[length];
            for (int i = 0; i < length; i++) digits[i] = (char)('0' + Random.Range(0, 10));
            return new string(digits);
        }

        private static void SpawnGroupItems(PickupFactory factory, SpawnGroup group)
        {
            if (group.prefab == null || group.candidatePoints == null) return;

            List<Transform> points = new List<Transform>(group.candidatePoints);
            Shuffle(points);
            int amount = Mathf.Min(group.count, points.Count);
            for (int i = 0; i < amount; i++) factory.Create(group.prefab, points[i]);
        }

        /// <summary>Barajado de Fisher–Yates.</summary>
        private static void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                T tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }
    }
}
