using UnityEngine;

namespace GraveNight.AI
{
    /// <summary>
    /// Medidor de sospecha s ∈ [0, 1]:
    ///   s(t + Δt) = clamp( s(t) + Δt · ( k_v·V − k_d·(1 − V) ), 0, 1 ),  V ∈ {0, 1}
    /// Cuando llega a 1, la abuela empieza a perseguir.
    /// </summary>
    public class SuspicionMeter
    {
        public float Value { get; private set; }
        public bool IsFull => Value >= 1f;

        public void Tick(bool visible, float deltaTime, float gainRate, float decayRate)
        {
            float v = visible ? 1f : 0f;
            Value = Mathf.Clamp01(Value + deltaTime * (gainRate * v - decayRate * (1f - v)));
        }

        public void Fill() { Value = 1f; }
        public void Set(float value) { Value = Mathf.Clamp01(value); }
        public void Reset() { Value = 0f; }
    }
}
