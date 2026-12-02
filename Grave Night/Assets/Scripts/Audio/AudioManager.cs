using GraveNight.Core;
using GraveNight.Utils;
using UnityEngine;

namespace GraveNight.Audio
{
    /// <summary>
    /// Música y efectos. Cambia a música de tensión cuando la abuela persigue
    /// y reproduce sonidos en los momentos clave, escuchando eventos (Observer).
    /// </summary>
    public class AudioManager : Singleton<AudioManager>
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Música")]
        [SerializeField] private AudioClip calmMusic;
        [SerializeField] private AudioClip chaseMusic;

        [Header("Efectos")]
        [SerializeField] private AudioClip caughtClip;
        [SerializeField] private AudioClip victoryClip;
        [SerializeField] private AudioClip defeatClip;

        private void OnEnable()
        {
            GameSettings.Changed += ApplyVolume;
            GameEvents.GrannyAlertChanged += OnGrannyAlertChanged;
            GameEvents.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            GameSettings.Changed -= ApplyVolume;
            GameEvents.GrannyAlertChanged -= OnGrannyAlertChanged;
            GameEvents.StateChanged -= OnStateChanged;
        }

        private void Start()
        {
            ApplyVolume();
            PlayMusic(calmMusic);
        }

        public void PlaySfx(AudioClip clip)
        {
            if (clip != null && sfxSource != null) sfxSource.PlayOneShot(clip);
        }

        public void PlaySfxAt(AudioClip clip, Vector3 position)
        {
            if (clip != null) AudioSource.PlayClipAtPoint(clip, position, GameSettings.Volume);
        }

        private void ApplyVolume()
        {
            AudioListener.volume = GameSettings.Volume;
        }

        private void OnGrannyAlertChanged(AlertLevel level)
        {
            PlayMusic(level == AlertLevel.Chasing ? chaseMusic : calmMusic);
        }

        private void OnStateChanged(GameStateId state)
        {
            if (state == GameStateId.Caught) PlaySfx(caughtClip);
            else if (state == GameStateId.Victory) PlaySfx(victoryClip);
            else if (state == GameStateId.Defeat) PlaySfx(defeatClip);
        }

        private void PlayMusic(AudioClip clip)
        {
            if (musicSource == null || clip == null || musicSource.clip == clip) return;
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
}
