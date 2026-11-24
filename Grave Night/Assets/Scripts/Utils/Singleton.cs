using UnityEngine;

namespace GraveNight.Utils
{
    /// <summary>
    /// Patrón Singleton genérico para MonoBehaviours.
    /// Si aparece una segunda instancia en la escena, se destruye.
    /// No usa DontDestroyOnLoad: al recargar la escena se crea de nuevo,
    /// lo que garantiza un reinicio limpio entre partidas.
    /// </summary>
    public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        public static T Instance { get; private set; }

        /// <summary>True si este objeto es la instancia válida (no un duplicado).</summary>
        protected bool IsActiveInstance => Instance == this;

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = (T)this;
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
