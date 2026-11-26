using System.Collections.Generic;
using GraveNight.Noise;
using GraveNight.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GraveNight.Core
{
    /// <summary>
    /// Controla el bucle de juego cerrado:
    /// Menú → Partida → (Captura →) Victoria o Derrota → Volver a jugar.
    /// Es un Singleton y usa el patrón State con las subclases de GameState.
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        [SerializeField, Min(1)] private int maxNights = 3;
        [SerializeField, Min(0f)] private float caughtScreenDuration = 2.5f;

        /// <summary>Si es true, al cargar la escena se empieza directamente a jugar (botón "Volver a jugar").</summary>
        private static bool skipMenuOnLoad;

        private readonly Dictionary<GameStateId, GameState> states = new Dictionary<GameStateId, GameState>();
        private GameState currentState;

        public NightCounter Nights { get; private set; }
        public float ElapsedTime { get; private set; }
        public EscapeRoute LastEscapeRoute { get; private set; }
        public float CaughtScreenDuration => caughtScreenDuration;
        public GameStateId CurrentStateId => currentState != null ? currentState.Id : GameStateId.Menu;

        protected override void Awake()
        {
            base.Awake();
            if (!IsActiveInstance) return;

            Nights = new NightCounter(maxNights);
            RegisterState(new MenuState(this));
            RegisterState(new PlayingState(this));
            RegisterState(new PausedState(this));
            RegisterState(new CaughtState(this));
            RegisterState(new VictoryState(this));
            RegisterState(new DefeatState(this));
        }

        private void OnEnable()
        {
            GameEvents.PlayerCaught += HandlePlayerCaught;
            GameEvents.PlayerEscaped += HandlePlayerEscaped;
            GameEvents.PauseRequested += TogglePause;
        }

        private void OnDisable()
        {
            GameEvents.PlayerCaught -= HandlePlayerCaught;
            GameEvents.PlayerEscaped -= HandlePlayerEscaped;
            GameEvents.PauseRequested -= TogglePause;
        }

        private void Start()
        {
            Nights.Notify();
            ChangeState(skipMenuOnLoad ? GameStateId.Playing : GameStateId.Menu);
            skipMenuOnLoad = false;
        }

        private void Update()
        {
            if (currentState != null) currentState.Tick(Time.unscaledDeltaTime);
        }

        public void ChangeState(GameStateId id)
        {
            if (currentState != null) currentState.Exit();
            currentState = states[id];
            currentState.Enter();
            GameEvents.RaiseStateChanged(id);
        }

        // --- Acciones llamadas desde la interfaz ---

        public void StartGame()
        {
            ChangeState(GameStateId.Playing);
        }

        public void TogglePause()
        {
            if (CurrentStateId == GameStateId.Playing) ChangeState(GameStateId.Paused);
            else if (CurrentStateId == GameStateId.Paused) ChangeState(GameStateId.Playing);
        }

        public void RestartGame()
        {
            skipMenuOnLoad = true;
            ReloadScene();
        }

        public void ReturnToMenu()
        {
            skipMenuOnLoad = false;
            ReloadScene();
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        internal void AddPlayTime(float deltaTime)
        {
            ElapsedTime += deltaTime;
        }

        // --- Privados ---

        private void RegisterState(GameState state)
        {
            states[state.Id] = state;
        }

        private void HandlePlayerCaught()
        {
            if (CurrentStateId == GameStateId.Playing) ChangeState(GameStateId.Caught);
        }

        private void HandlePlayerEscaped(EscapeRoute route)
        {
            if (CurrentStateId != GameStateId.Playing) return;
            LastEscapeRoute = route;
            ChangeState(GameStateId.Victory);
        }

        /// <summary>
        /// Reinicio limpio: borra suscripciones estáticas y recarga la escena,
        /// así objetos, pilas, armas, IA, código y noches vuelven al estado inicial.
        /// </summary>
        private void ReloadScene()
        {
            Time.timeScale = 1f;
            GameEvents.ClearAll();
            NoiseSystem.Clear();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
