using UnityEngine;

namespace GraveNight.Noise
{
    public enum NoiseSource
    {
        Footstep,
        PlayerAction,
        Impact
    }

    /// <summary>Un ruido: dónde se produce, hasta qué distancia llega y su origen.</summary>
    public struct NoiseEvent
    {
        public Vector3 Position { get; private set; }
        public float Radius { get; private set; }
        public NoiseSource Source { get; private set; }

        public NoiseEvent(Vector3 position, float radius, NoiseSource source)
        {
            Position = position;
            Radius = radius;
            Source = source;
        }
    }
}
