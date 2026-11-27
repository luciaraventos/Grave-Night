using System.Collections;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>Puerta con bisagra que se abre girando (la del mausoleo).</summary>
    public class Door : MonoBehaviour
    {
        [SerializeField] private Transform hinge;
        [SerializeField] private float openAngle = 100f;
        [SerializeField, Min(0.05f)] private float openDuration = 1.2f;

        public bool IsOpen { get; private set; }

        public void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            StartCoroutine(RotateOpen());
        }

        private IEnumerator RotateOpen()
        {
            Transform pivot = hinge != null ? hinge : transform;
            Quaternion start = pivot.localRotation;
            Quaternion end = start * Quaternion.Euler(0f, openAngle, 0f);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / openDuration;
                pivot.localRotation = Quaternion.Slerp(start, end, t);
                yield return null;
            }
        }
    }
}
