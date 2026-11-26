using GraveNight.Core;
using GraveNight.Interaction;
using UnityEngine;

namespace GraveNight.Player
{
    /// <summary>
    /// Lanza un raycast desde la cámara para saber qué IInteractable se está
    /// mirando, muestra su texto en el HUD e interactúa al pulsar la tecla.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;
        [SerializeField] private Transform viewPoint;
        [SerializeField] private LayerMask interactMask = ~0;

        private PlayerController player;
        private IInteractable current;
        private string lastPrompt = string.Empty;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
        }

        private void OnDisable()
        {
            current = null;
            PublishPrompt(string.Empty);
        }

        private void Update()
        {
            current = player.IsHidden ? player.CurrentHidingSpot : FindTarget();
            string prompt = current != null && current.CanInteract(player) ? current.GetPrompt(player) : string.Empty;
            PublishPrompt(prompt);
        }

        public void Interact()
        {
            if (current != null && current.CanInteract(player)) current.Interact(player);
        }

        private IInteractable FindTarget()
        {
            RaycastHit hit;
            if (Physics.Raycast(viewPoint.position, viewPoint.forward, out hit, config.InteractRange,
                    interactMask, QueryTriggerInteraction.Collide))
            {
                return hit.collider.GetComponentInParent<IInteractable>();
            }
            return null;
        }

        private void PublishPrompt(string prompt)
        {
            if (prompt == lastPrompt) return;
            lastPrompt = prompt;
            GameEvents.RaiseInteractionPromptChanged(prompt);
        }
    }
}
