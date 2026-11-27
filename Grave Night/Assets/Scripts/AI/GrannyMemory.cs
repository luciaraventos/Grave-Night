using GraveNight.Interaction;
using UnityEngine;

namespace GraveNight.AI
{
    /// <summary>
    /// Lo que la abuela recuerda: si te ve ahora, dónde te vio u oyó por última vez,
    /// si hay un ruido pendiente de investigar y en qué escondite te vio entrar.
    /// Los sensores escriben aquí y los estados leen de aquí.
    /// </summary>
    public class GrannyMemory
    {
        public bool TargetVisible { get; private set; }
        public bool HasLastKnownPosition { get; private set; }
        public Vector3 LastKnownPosition { get; private set; }
        public float LastSeenTime { get; private set; }
        public bool HasPendingNoise { get; private set; }
        public Vector3 PendingNoisePosition { get; private set; }
        public HidingSpot SeenHidingSpot { get; private set; }

        public GrannyMemory()
        {
            LastSeenTime = float.NegativeInfinity;
        }

        public void UpdateSight(bool visible, Vector3 targetPosition, float time)
        {
            TargetVisible = visible;
            if (!visible) return;

            LastKnownPosition = targetPosition;
            HasLastKnownPosition = true;
            LastSeenTime = time;
        }

        public bool WasSeenRecently(float now, float window)
        {
            return now - LastSeenTime <= window;
        }

        public void RegisterNoise(Vector3 position)
        {
            PendingNoisePosition = position;
            HasPendingNoise = true;
        }

        /// <summary>Devuelve el ruido pendiente y lo marca como atendido.</summary>
        public Vector3 ConsumeNoise()
        {
            HasPendingNoise = false;
            LastKnownPosition = PendingNoisePosition;
            HasLastKnownPosition = true;
            return PendingNoisePosition;
        }

        public void RememberHidingSpot(HidingSpot spot)
        {
            SeenHidingSpot = spot;
            if (spot != null)
            {
                LastKnownPosition = spot.InspectPosition;
                HasLastKnownPosition = true;
            }
        }

        public void ForgetHidingSpot()
        {
            SeenHidingSpot = null;
        }

        public void Clear()
        {
            TargetVisible = false;
            HasLastKnownPosition = false;
            HasPendingNoise = false;
            SeenHidingSpot = null;
            LastSeenTime = float.NegativeInfinity;
        }
    }
}
