using UnityEngine;

namespace GraveNight.UI
{
    /// <summary>Base de todas las pantallas: se muestran y ocultan con un CanvasGroup.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class UIScreen : MonoBehaviour
    {
        private CanvasGroup group;

        public bool IsVisible { get; private set; }

        protected virtual void Awake()
        {
            group = GetComponent<CanvasGroup>();
        }

        public virtual void Show() { SetVisible(true); }
        public virtual void Hide() { SetVisible(false); }

        private void SetVisible(bool visible)
        {
            if (group == null) group = GetComponent<CanvasGroup>();
            IsVisible = visible;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
    }
}
