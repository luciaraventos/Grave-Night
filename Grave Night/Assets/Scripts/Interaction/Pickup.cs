using GraveNight.Items;
using GraveNight.Player;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>
    /// Base de todos los objetos recogibles. Al interactuar intenta recogerse
    /// y, si lo consigue, desaparece de la escena.
    /// </summary>
    public abstract class Pickup : MonoBehaviour, IInteractable, IPickable
    {
        [SerializeField] protected ItemData data;

        public ItemData Data => data;

        public virtual string GetPrompt(PlayerController player)
        {
            return "Coger " + (data != null ? data.DisplayName : name);
        }

        public virtual bool CanInteract(PlayerController player)
        {
            return true;
        }

        public void Interact(PlayerController player)
        {
            if (TryCollect(player)) OnCollected();
        }

        public abstract bool TryCollect(PlayerController collector);

        protected virtual void OnCollected()
        {
            gameObject.SetActive(false);
        }
    }
}
