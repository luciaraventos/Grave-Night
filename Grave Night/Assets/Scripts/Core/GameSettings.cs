using System;
using UnityEngine;

namespace GraveNight.Core
{
    /// <summary>
    /// Opciones del menú (volumen y sensibilidad), guardadas con PlayerPrefs
    /// para que se mantengan entre partidas y sesiones.
    /// </summary>
    public static class GameSettings
    {
        private const string VolumeKey = "GN_Volume";
        private const string SensitivityKey = "GN_Sensitivity";

        public static event Action Changed;

        public static float Volume
        {
            get { return PlayerPrefs.GetFloat(VolumeKey, 0.8f); }
            set { PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value)); NotifyChanged(); }
        }

        /// <summary>Multiplicador de sensibilidad del ratón en [0,1; 3].</summary>
        public static float Sensitivity
        {
            get { return PlayerPrefs.GetFloat(SensitivityKey, 1f); }
            set { PlayerPrefs.SetFloat(SensitivityKey, Mathf.Clamp(value, 0.1f, 3f)); NotifyChanged(); }
        }

        private static void NotifyChanged()
        {
            PlayerPrefs.Save();
            if (Changed != null) Changed();
        }
    }
}
