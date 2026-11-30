using GraveNight.Core;
using GraveNight.Items;
using GraveNight.Weapons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GraveNight.UI
{
    /// <summary>
    /// HUD de la partida: batería, noches, arma equipada, llaves, texto de interacción
    /// y mensajes. Solo escucha eventos; nunca modifica el juego.
    /// </summary>
    public class HUD : UIScreen
    {
        [SerializeField] private Inventory playerInventory;

        [Header("Elementos")]
        [SerializeField] private Image batteryFill;
        [SerializeField] private TMP_Text nightsText;
        [SerializeField] private TMP_Text weaponText;
        [SerializeField] private TMP_Text keysText;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Image alertIndicator;

        [Header("Mensajes")]
        [SerializeField] private float messageDuration = 2.5f;

        [Header("Colores de alerta")]
        [SerializeField] private Color calmColor = new Color(1f, 1f, 1f, 0f);
        [SerializeField] private Color suspiciousColor = new Color(1f, 0.8f, 0.2f, 0.6f);
        [SerializeField] private Color chasingColor = new Color(0.9f, 0.1f, 0.1f, 0.8f);
        [SerializeField] private Color stunnedColor = new Color(0.4f, 0.7f, 1f, 0.6f);

        private float messageTimer;

        private void OnEnable()
        {
            GameEvents.BatteryChanged += OnBatteryChanged;
            GameEvents.NightsChanged += OnNightsChanged;
            GameEvents.InventoryChanged += RefreshInventory;
            GameEvents.InteractionPromptChanged += OnPromptChanged;
            GameEvents.MessageShown += OnMessage;
            GameEvents.GrannyAlertChanged += OnAlertChanged;
        }

        private void OnDisable()
        {
            GameEvents.BatteryChanged -= OnBatteryChanged;
            GameEvents.NightsChanged -= OnNightsChanged;
            GameEvents.InventoryChanged -= RefreshInventory;
            GameEvents.InteractionPromptChanged -= OnPromptChanged;
            GameEvents.MessageShown -= OnMessage;
            GameEvents.GrannyAlertChanged -= OnAlertChanged;
        }

        private void Start()
        {
            messageText.text = string.Empty;
            promptText.text = string.Empty;
            RefreshInventory();
        }

        private void Update()
        {
            if (messageTimer <= 0f) return;
            messageTimer -= Time.unscaledDeltaTime;
            if (messageTimer <= 0f) messageText.text = string.Empty;
        }

        private void OnBatteryChanged(float charge) { batteryFill.fillAmount = charge; }

        private void OnNightsChanged(int remaining, int max) { nightsText.text = "Noches: " + remaining + "/" + max; }

        private void OnPromptChanged(string prompt) { promptText.text = prompt; }

        private void OnMessage(string message)
        {
            messageText.text = message;
            messageTimer = messageDuration;
        }

        private void OnAlertChanged(AlertLevel level)
        {
            if (alertIndicator == null) return;
            switch (level)
            {
                case AlertLevel.Suspicious: alertIndicator.color = suspiciousColor; break;
                case AlertLevel.Chasing: alertIndicator.color = chasingColor; break;
                case AlertLevel.Stunned: alertIndicator.color = stunnedColor; break;
                default: alertIndicator.color = calmColor; break;
            }
        }

        private void RefreshInventory()
        {
            if (playerInventory == null) return;

            IWeapon weapon = playerInventory.EquippedWeapon;
            weaponText.text = weapon == null
                ? "Sin arma"
                : weapon.Data.DisplayName + " (" + weapon.RemainingUses + "/" + weapon.Data.MaxUses + ")";

            string keys = string.Empty;
            if (playerInventory.HasKey(KeyType.GateKeyHidden)) keys += "Llave de la verja (1)\n";
            if (playerInventory.HasKey(KeyType.GateKeyGranny)) keys += "Llave de la verja (2)\n";
            if (playerInventory.HasKey(KeyType.TractorKey)) keys += "Llave del tractor\n";
            keysText.text = keys;
        }
    }
}
