using GraveNight.Core;
using GraveNight.Items;
using GraveNight.Player;
using GraveNight.Weapons;
using UnityEngine;

namespace GraveNight.Interaction
{
    /// <summary>
    /// Va en la abuela: la llave que lleva colgada. Solo se puede coger
    /// mientras está aturdida. Depende de IStunnable, no de la clase de la abuela.
    /// </summary>
    public class GrannyKeyHolder : MonoBehaviour, IInteractable
    {
        [Tooltip("Componente que implementa IStunnable (GrannyBrain).")]
        [SerializeField] private MonoBehaviour stunnableComponent;
        [SerializeField] private GameObject keyVisual;

        private IStunnable stunnable;
        private bool taken;

        private void Awake()
        {
            stunnable = stunnableComponent as IStunnable;
            if (stunnable == null) stunnable = GetComponentInParent<IStunnable>();
        }

        public string GetPrompt(PlayerController player) { return "Quitarle la llave"; }

        public bool CanInteract(PlayerController player)
        {
            return !taken && stunnable != null && stunnable.IsStunned;
        }

        public void Interact(PlayerController player)
        {
            if (!CanInteract(player)) return;
            taken = true;
            player.Inventory.AddKey(KeyType.GateKeyGranny);
            if (keyVisual != null) keyVisual.SetActive(false);
            GameEvents.RaiseMessage("Le has quitado la llave a la abuela");
        }
    }
}
