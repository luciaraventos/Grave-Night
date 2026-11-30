using System.Collections.Generic;
using GraveNight.Interaction;
using UnityEngine;

namespace GraveNight.AI
{
    /// <summary>
    /// Ordena los escondites cercanos según lo probable que sea que el jugador esté dentro:
    ///   prioridad(h) = w_h / (1 + d_h),   w_h = 1 si lo vio entrar en h, w_0 si no
    /// donde d_h es la distancia del escondite al último punto conocido.
    /// </summary>
    public static class HidingSpotScorer
    {
        private struct ScoredSpot
        {
            public HidingSpot Spot;
            public float Score;
        }

        public static List<HidingSpot> Rank(Vector3 lastKnown, HidingSpot seenSpot, float radius,
            float unseenWeight, int maxCount)
        {
            List<ScoredSpot> scored = new List<ScoredSpot>();
            IReadOnlyList<HidingSpot> all = HidingSpot.All;

            for (int i = 0; i < all.Count; i++)
            {
                HidingSpot spot = all[i];
                float distance = Vector3.Distance(lastKnown, spot.InspectPosition);
                bool wasSeen = spot == seenSpot;
                if (!wasSeen && distance > radius) continue;

                float weight = wasSeen ? 1f : unseenWeight;
                ScoredSpot entry = new ScoredSpot();
                entry.Spot = spot;
                entry.Score = weight / (1f + distance);
                scored.Add(entry);
            }

            scored.Sort((a, b) => b.Score.CompareTo(a.Score));

            List<HidingSpot> result = new List<HidingSpot>();
            for (int i = 0; i < scored.Count && i < maxCount; i++)
            {
                result.Add(scored[i].Spot);
            }
            return result;
        }
    }
}
