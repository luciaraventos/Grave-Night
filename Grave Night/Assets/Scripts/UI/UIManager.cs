using GraveNight.Core;
using UnityEngine;

namespace GraveNight.UI
{
    /// <summary>
    /// Decide qué pantalla se ve según el estado del juego y abre los paneles
    /// que piden otros sistemas. Todo llega por eventos (Observer).
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private MenuScreen menuScreen;
        [SerializeField] private HUD hud;
        [SerializeField] private PauseScreen pauseScreen;
        [SerializeField] private CaughtScreen caughtScreen;
        [SerializeField] private EndScreen endScreen;
        [SerializeField] private CodeEntryPanel codeEntryPanel;
        [SerializeField] private NotePanel notePanel;

        private void OnEnable()
        {
            GameEvents.StateChanged += OnStateChanged;
            GameEvents.CodeEntryRequested += OnCodeEntryRequested;
            GameEvents.NoteOpened += OnNoteOpened;
        }

        private void OnDisable()
        {
            GameEvents.StateChanged -= OnStateChanged;
            GameEvents.CodeEntryRequested -= OnCodeEntryRequested;
            GameEvents.NoteOpened -= OnNoteOpened;
        }

        private void Awake()
        {
            // En Awake y no en Start: el GameManager muestra el menú en su Start
            // y Unity no garantiza el orden de Start entre objetos.
            HideAll();
        }

        private void OnStateChanged(GameStateId state)
        {
            HideAll();
            switch (state)
            {
                case GameStateId.Menu: menuScreen.Show(); break;
                case GameStateId.Playing: hud.Show(); break;
                case GameStateId.Paused: hud.Show(); pauseScreen.Show(); break;
                case GameStateId.Caught: caughtScreen.Show(); break;
                case GameStateId.Victory: endScreen.ShowResult(true); break;
                case GameStateId.Defeat: endScreen.ShowResult(false); break;
            }
        }

        private void OnCodeEntryRequested(ICodeReceiver receiver)
        {
            codeEntryPanel.Open(receiver);
        }

        private void OnNoteOpened(string text)
        {
            notePanel.Open(text);
        }

        private void HideAll()
        {
            menuScreen.Hide();
            hud.Hide();
            pauseScreen.Hide();
            caughtScreen.Hide();
            endScreen.Hide();
            codeEntryPanel.Hide();
            notePanel.Hide();
        }
    }
}
