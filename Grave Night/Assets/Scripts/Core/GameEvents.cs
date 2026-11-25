using System;

namespace GraveNight.Core
{
    /// <summary>
    /// Bus de eventos global (patrón Observer).
    /// Los emisores llaman a RaiseX(); los receptores se suscriben en OnEnable
    /// y se desuscriben en OnDisable. Así la UI, el audio o la IA reaccionan
    /// sin conocer a quien produce el evento.
    /// </summary>
    public static class GameEvents
    {
        // --- Bucle de juego ---
        public static event Action<GameStateId> StateChanged;
        public static event Action PlayerCaught;
        public static event Action<int> NightRestarted;          // noches perdidas hasta ahora
        public static event Action<int, int> NightsChanged;      // noches restantes, noches máximas
        public static event Action<EscapeRoute> PlayerEscaped;
        public static event Action PauseRequested;

        // --- Jugador ---
        public static event Action<float> BatteryChanged;        // carga en [0, 1]
        public static event Action<string> InteractionPromptChanged;
        public static event Action InventoryChanged;
        public static event Action<string> MessageShown;

        // --- Interfaz ---
        public static event Action<ICodeReceiver> CodeEntryRequested;
        public static event Action<string> NoteOpened;
        public static event Action<bool> ModalPanelChanged;      // true = hay un panel abierto

        // --- IA ---
        public static event Action<AlertLevel> GrannyAlertChanged;

        public static void RaiseStateChanged(GameStateId id) { if (StateChanged != null) StateChanged(id); }
        public static void RaisePlayerCaught() { if (PlayerCaught != null) PlayerCaught(); }
        public static void RaiseNightRestarted(int nightsLost) { if (NightRestarted != null) NightRestarted(nightsLost); }
        public static void RaiseNightsChanged(int remaining, int max) { if (NightsChanged != null) NightsChanged(remaining, max); }
        public static void RaisePlayerEscaped(EscapeRoute route) { if (PlayerEscaped != null) PlayerEscaped(route); }
        public static void RaisePauseRequested() { if (PauseRequested != null) PauseRequested(); }
        public static void RaiseBatteryChanged(float charge) { if (BatteryChanged != null) BatteryChanged(charge); }
        public static void RaiseInteractionPromptChanged(string prompt) { if (InteractionPromptChanged != null) InteractionPromptChanged(prompt); }
        public static void RaiseInventoryChanged() { if (InventoryChanged != null) InventoryChanged(); }
        public static void RaiseMessage(string message) { if (MessageShown != null) MessageShown(message); }
        public static void RaiseCodeEntryRequested(ICodeReceiver receiver) { if (CodeEntryRequested != null) CodeEntryRequested(receiver); }
        public static void RaiseNoteOpened(string text) { if (NoteOpened != null) NoteOpened(text); }
        public static void RaiseModalPanelChanged(bool open) { if (ModalPanelChanged != null) ModalPanelChanged(open); }
        public static void RaiseGrannyAlertChanged(AlertLevel level) { if (GrannyAlertChanged != null) GrannyAlertChanged(level); }

        /// <summary>
        /// Elimina todas las suscripciones. Se llama antes de recargar la escena
        /// para que no queden referencias colgando entre partidas.
        /// </summary>
        public static void ClearAll()
        {
            StateChanged = null;
            PlayerCaught = null;
            NightRestarted = null;
            NightsChanged = null;
            PlayerEscaped = null;
            PauseRequested = null;
            BatteryChanged = null;
            InteractionPromptChanged = null;
            InventoryChanged = null;
            MessageShown = null;
            CodeEntryRequested = null;
            NoteOpened = null;
            ModalPanelChanged = null;
            GrannyAlertChanged = null;
        }
    }
}
