using UnityEditor;
using UnityEngine;

namespace GraveNight.EditorTools
{
    /// <summary>
    /// Tema visual del cementerio (solo Editor). Aquí se arrastran los modelos y materiales
    /// de un paquete de assets; el constructor de escena los coloca en las mismas posiciones
    /// que las primitivas. Un hueco vacío = se usa la primitiva de siempre.
    /// La jugabilidad (colliders, escondites, NavMesh, scripts) no cambia.
    /// </summary>
    [CreateAssetMenu(menuName = "Grave Night/Tema visual", fileName = "TemaVisual")]
    public class SceneTheme : ScriptableObject
    {
        public const string AssetPath = SceneBuilder.ConfigFolder + "/TemaVisual.asset";

        [Header("Modelos (arrastra prefabs o modelos .fbx del paquete)")]
        [Tooltip("Varias lápidas distintas: se elige una al azar para cada tumba.")]
        public GameObject[] lapidas = new GameObject[0];
        [Tooltip("Altura a la que se escala cada lápida, en metros.")]
        public float alturaLapida = 1.2f;

        [Tooltip("Árboles: dentro del cementerio y en el bosque de alrededor.")]
        public GameObject[] arboles = new GameObject[0];
        public float alturaArbol = 6f;

        [Tooltip("Un tramo de valla. Se repite a lo largo de todo el muro.")]
        public GameObject valla;
        public float alturaValla = 2.4f;

        [Tooltip("La verja principal (solo aspecto: el bloqueo y la interacción siguen igual).")]
        public GameObject verja;

        [Tooltip("Objetos sueltos de ambiente (pala, farolillos, ramas...). Sin colisión.")]
        public GameObject[] decoracion = new GameObject[0];

        [Header("Materiales")]
        public Material suelo;
        [Tooltip("Metros que ocupa una repetición de la textura del suelo.")]
        public float tamanoTexturaSuelo = 4f;
        [Tooltip("Sustituye a la piedra de muros, mausoleo, tumbas y pilares.")]
        public Material piedra;
        [Tooltip("Sustituye a la madera de la caseta y la puerta del mausoleo.")]
        public Material madera;

        [Header("Ajustes")]
        [Tooltip("Si los modelos salen mirando al revés, pon 180.")]
        public float giroModelos = 0f;

        [Tooltip("Créditos que se añaden al menú si se usa algún asset del tema (obligatorio con licencia CC BY).")]
        [TextArea] public string creditos = "Modelos: \"Graveyard Halloween\" de BatTheCat (CC BY 4.0)";

        public bool HasAnything
        {
            get
            {
                return Count(lapidas) > 0 || Count(arboles) > 0 || Count(decoracion) > 0 ||
                       valla != null || verja != null || suelo != null || piedra != null || madera != null;
            }
        }

        /// <summary>Elige un elemento no vacío al azar (null si no hay ninguno).</summary>
        public static GameObject Pick(GameObject[] options, System.Random random)
        {
            int count = Count(options);
            if (count == 0) return null;
            int target = random.Next(0, count);
            for (int i = 0; i < options.Length; i++)
            {
                if (options[i] == null) continue;
                if (target == 0) return options[i];
                target--;
            }
            return null;
        }

        private static int Count(GameObject[] options)
        {
            int count = 0;
            if (options == null) return 0;
            for (int i = 0; i < options.Length; i++) if (options[i] != null) count++;
            return count;
        }

        public static SceneTheme LoadOrCreate()
        {
            Build.EnsureFolder(SceneBuilder.ConfigFolder);
            return Build.LoadOrCreateAsset<SceneTheme>(AssetPath, null);
        }

        [MenuItem("Grave Night/Abrir tema visual", false, 20)]
        public static void OpenTheme()
        {
            SceneTheme theme = LoadOrCreate();
            AssetDatabase.SaveAssets();
            Selection.activeObject = theme;
            EditorGUIUtility.PingObject(theme);
        }
    }
}
