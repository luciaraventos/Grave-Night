using System.Collections.Generic;
using UnityEngine;

namespace GraveNight.Noise
{
    /// <summary>
    /// Propaga los ruidos a todos los oyentes registrados (patrón Observer).
    /// Quien emite el ruido no sabe quién lo escucha; cada oyente decide
    /// si está lo bastante cerca para oírlo.
    /// </summary>
    public static class NoiseSystem
    {
        private static readonly List<INoiseListener> listeners = new List<INoiseListener>();

        public static void Register(INoiseListener listener)
        {
            if (listener != null && !listeners.Contains(listener)) listeners.Add(listener);
        }

        public static void Unregister(INoiseListener listener)
        {
            listeners.Remove(listener);
        }

        public static void Emit(Vector3 position, float radius, NoiseSource source)
        {
            if (radius <= 0f) return;
            NoiseEvent noise = new NoiseEvent(position, radius, source);

            // Se recorre una copia por si un oyente se desregistra durante el aviso.
            INoiseListener[] snapshot = listeners.ToArray();
            for (int i = 0; i < snapshot.Length; i++)
            {
                snapshot[i].OnNoiseHeard(noise);
            }
        }

        public static void Clear()
        {
            listeners.Clear();
        }
    }
}
