using UnityEngine;

namespace GraveNight.Core
{
    /// <summary>
    /// Cuenta las noches (vidas). Clase C# normal, sin MonoBehaviour:
    /// solo guarda datos y avisa de los cambios.
    /// </summary>
    public class NightCounter
    {
        public int Max { get; private set; }
        public int Lost { get; private set; }
        public int Remaining => Max - Lost;

        public NightCounter(int maxNights)
        {
            Max = Mathf.Max(1, maxNights);
            Lost = 0;
        }

        /// <summary>Resta una noche. Devuelve true si aún quedan noches.</summary>
        public bool LoseNight()
        {
            Lost = Mathf.Min(Lost + 1, Max);
            Notify();
            return Remaining > 0;
        }

        public void Reset()
        {
            Lost = 0;
            Notify();
        }

        public void Notify()
        {
            GameEvents.RaiseNightsChanged(Remaining, Max);
        }
    }
}
