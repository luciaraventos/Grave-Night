using System;
using System.Collections.Generic;
using GraveNight.Core;
using GraveNight.Interaction;
using GraveNight.Weapons;
using UnityEngine;

namespace GraveNight.AI
{
    /// <summary>
    /// Cerebro de la abuela. Cada frame:
    ///   1) los sensores actualizan la memoria,
    ///   2) se actualiza el medidor de sospecha,
    ///   3) el estado actual decide qué hacer.
    /// Implementa IStunnable para que las armas la aturdan sin conocer esta clase.
    /// </summary>
    [RequireComponent(typeof(GrannyMotor))]
    public class GrannyBrain : MonoBehaviour, IStunnable
    {
        [SerializeField] private GrannyConfig config;
        [Tooltip("Componente del jugador que implementa IDetectable (PlayerController).")]
        [SerializeField] private MonoBehaviour targetComponent;
        [SerializeField] private PatrolRoute patrolRoute;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private VisionSensor vision;
        [SerializeField] private HearingSensor hearing;
        [Tooltip("Segundos tras perderte de vista en los que aún cuenta que te vio entrar al escondite.")]
        [SerializeField] private float sawHidingWindow = 0.75f;

        private readonly Dictionary<Type, IGrannyState> states = new Dictionary<Type, IGrannyState>();
        private readonly List<ISensor> sensors = new List<ISensor>();
        private IGrannyState currentState;

        public GrannyConfig Config => config;
        public GrannyMotor Motor { get; private set; }
        public GrannyMemory Memory { get; private set; }
        public SuspicionMeter Suspicion { get; private set; }
        public IDetectable Target { get; private set; }
        public PatrolRoute Route => patrolRoute;
        public int NightsLost { get; private set; }
        public int StunCount { get; private set; }
        public bool IsStunned => currentState is StunnedState;
        public string CurrentStateName => currentState != null ? currentState.GetType().Name : "-";

        private void Awake()
        {
            Motor = GetComponent<GrannyMotor>();
            Memory = new GrannyMemory();
            Suspicion = new SuspicionMeter();
            Target = targetComponent as IDetectable;
            if (Target == null) Debug.LogError("GrannyBrain: el objetivo no implementa IDetectable.", this);

            if (vision != null) sensors.Add(vision);
            if (hearing != null) sensors.Add(hearing);

            AddState(new PatrolState(this));
            AddState(new InvestigateState(this));
            AddState(new ChaseState(this));
            AddState(new SearchState(this));
            AddState(new StunnedState(this));
            AddState(new CatchState(this));
        }

        private void OnEnable()
        {
            GameEvents.NightRestarted += ResetForNight;
            HidingSpot.PlayerEntered += OnPlayerEnteredHidingSpot;
        }

        private void OnDisable()
        {
            GameEvents.NightRestarted -= ResetForNight;
            HidingSpot.PlayerEntered -= OnPlayerEnteredHidingSpot;
        }

        private void Start()
        {
            ApplyDifficulty();
            ChangeState<PatrolState>();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f || Target == null) return; // menú o pausa

            for (int i = 0; i < sensors.Count; i++) sensors[i].Sense(Target, Memory, Time.time);

            if (!IsStunned)
            {
                Suspicion.Tick(Memory.TargetVisible, dt, config.SuspicionGain, config.SuspicionDecay);
                if (Memory.TargetVisible && vision != null && vision.LastDistance <= config.InstantDetectionRange) Suspicion.Fill();
            }

            currentState.Tick(dt);
        }

        public void ChangeState<T>() where T : IGrannyState
        {
            if (currentState != null) currentState.Exit();
            currentState = states[typeof(T)];
            currentState.Enter();
            GameEvents.RaiseGrannyAlertChanged(currentState.Alert);
        }

        // --- IStunnable ---

        public void Stun(float seconds)
        {
            if (IsStunned || currentState is CatchState) return;
            StunCount++;
            ApplyDifficulty();
            ((StunnedState)states[typeof(StunnedState)]).SetDuration(seconds);
            ChangeState<StunnedState>();
        }

        // --- Captura y reinicio ---

        public void CatchPlayer()
        {
            if (currentState is CatchState) return;
            ChangeState<CatchState>();
            GameEvents.RaisePlayerCaught();
        }

        private void ResetForNight(int nightsLost)
        {
            NightsLost = nightsLost;
            StunCount = 0;
            Memory.Clear();
            Suspicion.Reset();
            if (hearing != null) hearing.ClearPending();
            if (spawnPoint != null) Motor.Warp(spawnPoint.position, spawnPoint.rotation);
            ApplyDifficulty();
            ChangeState<PatrolState>();
        }

        /// <summary>
        /// Velocidad: v = v_base · (1 + γ_v·n) · (1 + δ·min(aturdimientos, máx))
        /// Vista:     r_0 efectivo = r_0 · (1 + γ_r·n)
        /// </summary>
        private void ApplyDifficulty()
        {
            int anger = Mathf.Min(StunCount, config.MaxAngerStacks);
            Motor.SpeedMultiplier = (1f + config.SpeedPerNight * NightsLost) * (1f + config.SpeedPerStun * anger);
            if (vision != null) vision.RangeMultiplier = 1f + config.VisionPerNight * NightsLost;
        }

        /// <summary>Si te estaba viendo al meterte en el escondite, lo recuerda.</summary>
        private void OnPlayerEnteredHidingSpot(HidingSpot spot)
        {
            if (Memory.WasSeenRecently(Time.time, sawHidingWindow)) Memory.RememberHidingSpot(spot);
        }

        private void AddState(IGrannyState state)
        {
            states[state.GetType()] = state;
        }
    }
}
