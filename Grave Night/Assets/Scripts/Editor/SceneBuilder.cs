using System.Collections.Generic;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace GraveNight.EditorTools
{
    // Dentro del namespace para que tengan prioridad sobre scripts de la plantilla sin namespace
    // (la plantilla de Unity trae, por ejemplo, su propia clase "Pickup").
    using GraveNight.AI;
    using GraveNight.Audio;
    using GraveNight.Core;
    using GraveNight.Interaction;
    using GraveNight.Items;
    using GraveNight.Level;
    using GraveNight.Player;
    using GraveNight.UI;

    /// <summary>
    /// Herramienta de Editor (no forma parte del juego ni del UML): construye la escena
    /// "CementerioMain" completa con todos los objetos, assets y referencias conectadas.
    ///
    /// Menú: Grave Night → Construir escena del cementerio
    ///       Grave Night → Comprobar escena abierta
    ///
    /// Los assets de datos (WeaponData, configs...), prefabs y materiales solo se crean
    /// si no existen: si los retocáis y reconstruís la escena, vuestros cambios se conservan.
    /// </summary>
    public static class SceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/CementerioMain.unity";
        public const string NavMeshFolder = "Assets/Scenes/CementerioMain";
        public const string DataFolder = "Assets/Data";
        public const string ConfigFolder = DataFolder + "/Config";
        public const string ItemsFolder = DataFolder + "/Items";
        public const string WeaponsFolder = DataFolder + "/Weapons";
        public const string PrefabsFolder = "Assets/Prefabs";
        public const string PickupsFolder = PrefabsFolder + "/Pickups";
        public const string ProjectilesFolder = PrefabsFolder + "/Projectiles";
        public const string MaterialsFolder = "Assets/Materials/GraveNight";
        public const string InputFolder = "Assets/Input";

        public static readonly Color FogColor = new Color(0.02f, 0.025f, 0.035f);

        [MenuItem("Grave Night/Construir escena del cementerio", false, 0)]
        public static void BuildScene()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Grave Night", "Sal del modo Play antes de construir la escena.", "Vale");
                return;
            }
            if (Resources.Load<TMP_Settings>("TMP Settings") == null)
            {
                EditorUtility.DisplayDialog("Grave Night",
                    "Faltan los recursos de TextMeshPro.\n\nVe a Window → TextMeshPro → Import TMP Essential Resources, " +
                    "pulsa Import y vuelve a ejecutar este menú.", "Vale");
                return;
            }
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
                !EditorUtility.DisplayDialog("Grave Night",
                    "Ya existe " + ScenePath + ".\n\nSi la reconstruyes se pierden los cambios hechos a mano en la escena " +
                    "(los datos, prefabs y materiales se conservan).", "Reconstruir", "Cancelar"))
            {
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            SceneBuilderLog.Reset();
            try
            {
                Progress("Creando carpetas y assets…", 0.1f);
                CreateFolders();
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                GameAssets assets = GameAssetFactory.LoadOrCreate();

                // Tema visual: si tiene modelos o materiales, sustituyen a las primitivas.
                SceneTheme theme = SceneTheme.LoadOrCreate();
                Palette.ApplyTheme(theme);
                LevelBuilder.Theme = theme;
                UIBuilder.ExtraCredits = theme.HasAnything ? theme.creditos : "";

                Progress("Iluminación y niebla…", 0.25f);
                SetupEnvironment();

                Progress("Cementerio, mausoleo, tumbas…", 0.35f);
                LevelRefs level = LevelBuilder.BuildLevel();

                Progress("Jugador y abuela…", 0.5f);
                Transform spawns = Build.Empty("PuntosDeAparicion", null, Vector3.zero);
                Transform playerSpawn = Build.Empty("SpawnJugador", spawns, Layout.PlayerSpawn, 0f);
                Transform grannySpawn = Build.Empty("SpawnAbuela", spawns, Layout.GrannySpawn, Layout.GrannySpawnYaw);
                PlayerController player = CharacterBuilder.BuildPlayer(assets, playerSpawn);
                PatrolRoute route = CharacterBuilder.BuildPatrolRoute();
                GrannyBrain granny = CharacterBuilder.BuildGranny(assets, player, route, grannySpawn);

                Progress("Ambiente: postprocesado, niebla y luces…", 0.55f);
                Atmosphere.BuildPostProcessing(player.GetComponentInChildren<Camera>());
                Atmosphere.BuildGroundMist();
                for (int i = 0; i < level.LampLights.Count; i++) Atmosphere.AddFlicker(level.LampLights[i], 0.35f, 7f, 0.15f);
                Atmosphere.AddFlicker(level.HutLight, 0.15f, 3f, 0.02f);
                Atmosphere.AddFlicker(level.CandleLight, 0.35f, 12f, 0f);
                Atmosphere.AddFlicker(granny.GetComponentInChildren<Light>(), 0.25f, 8f, 0.05f);

                Progress("Gestores y objetos…", 0.6f);
                BuildManagers();
                BuildInteractables(assets, level);

                Progress("Interfaz…", 0.7f);
                UIBuilder.BuildUI(player.GetComponent<Inventory>());

                Progress("Horneando el NavMesh…", 0.85f);
                BakeNavMesh(level.Surface);

                Progress("Guardando…", 0.95f);
                EditorSceneManager.SaveScene(scene, ScenePath);
                AddToBuildSettings();
                AssetDatabase.SaveAssets();
            }
            catch (System.Exception e)
            {
                EditorUtility.ClearProgressBar();
                Debug.LogException(e);
                EditorUtility.DisplayDialog("Grave Night", "Error al construir la escena:\n\n" + e.Message +
                                            "\n\nRevisa el error completo en la Consola.", "Vale");
                return;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            Validate();
            int problems = SceneBuilderLog.Warnings; // avisos de la construcción + de la comprobación
            string summary = problems == 0
                ? "Escena creada sin problemas en\n" + ScenePath + "\n\nPulsa Play para probarla."
                : "Escena creada en\n" + ScenePath + "\n\nHay " + problems + " aviso(s): revisa la Consola (mensajes [Grave Night]).";
            EditorUtility.DisplayDialog("Grave Night", summary, "Vale");
        }

        [MenuItem("Grave Night/Comprobar escena abierta", false, 1)]
        public static void ValidateOpenScene()
        {
            SceneBuilderLog.Reset();
            int problems = Validate();
            EditorUtility.DisplayDialog("Grave Night",
                problems == 0 ? "Todo conectado: no falta ninguna referencia." : problems + " aviso(s). Míralos en la Consola.", "Vale");
        }

        // ---------------------------------------------------------------- Pasos

        private static void Progress(string message, float value)
        {
            EditorUtility.DisplayProgressBar("Grave Night", message, value);
        }

        private static void CreateFolders()
        {
            string[] folders =
            {
                "Assets/Scenes", NavMeshFolder, ConfigFolder, ItemsFolder, WeaponsFolder,
                PickupsFolder, ProjectilesFolder, MaterialsFolder, InputFolder
            };
            for (int i = 0; i < folders.Length; i++) Build.EnsureFolder(folders[i]);
        }

        /// <summary>Noche: luna tenue azulada, luz ambiente casi negra y niebla. Sin skybox.</summary>
        private static void SetupEnvironment()
        {
            GameObject moonObject = new GameObject("Luna");
            moonObject.transform.rotation = Quaternion.Euler(38f, -35f, 0f);
            Light moon = moonObject.AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = new Color(0.55f, 0.62f, 0.85f);
            moon.intensity = 0.3f;
            moon.shadows = LightShadows.Soft;
            moon.shadowStrength = 0.85f;

            RenderSettings.sun = moon;
            Atmosphere.SetupSky();
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.06f, 0.065f, 0.085f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.045f;
            RenderSettings.fogColor = FogColor;
        }

        private static void BuildManagers()
        {
            Transform managers = Build.Empty("Gestores", null, Vector3.zero);

            GameObject game = new GameObject("GameManager");
            game.transform.SetParent(managers, false);
            game.AddComponent<GameManager>();

            GameObject audioObject = new GameObject("AudioManager");
            audioObject.transform.SetParent(managers, false);
            AudioManager audio = audioObject.AddComponent<AudioManager>();
            AudioSource music = Build.Empty("Musica", audioObject.transform, Vector3.zero).gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            music.volume = 0.5f;
            AudioSource sfx = Build.Empty("Efectos", audioObject.transform, Vector3.zero).gameObject.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            new Props(audio).Ref("musicSource", music).Ref("sfxSource", sfx).Apply();
        }

        /// <summary>Post-it, llave del tractor (fija en el altar) e ItemSpawner con sus puntos aleatorios.</summary>
        private static void BuildInteractables(GameAssets assets, LevelRefs level)
        {
            Transform group = Build.Empty("Interactuables", null, Vector3.zero);

            // Post-it: el ItemSpawner lo mueve a uno de los puntos al empezar la partida.
            Transform firstPoint = level.PostItPoints[0];
            GameObject postIt = Build.Prim(PrimitiveType.Cube, "PostIt", group, firstPoint.position, new Vector3(0.12f, 0.12f, 0.01f), Palette.PostIt);
            postIt.transform.rotation = firstPoint.rotation;
            BoxCollider postItCollider = postIt.GetComponent<BoxCollider>();
            postItCollider.isTrigger = true;
            postItCollider.size = new Vector3(2f, 2f, 3f); // más fácil de apuntar
            PostItNote note = postIt.AddComponent<PostItNote>();

            GameObject tractorKey = (GameObject)PrefabUtility.InstantiatePrefab(assets.TractorKeyPickup.gameObject);
            tractorKey.transform.SetParent(group, false);
            tractorKey.transform.position = level.TractorKeyPosition;
            tractorKey.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

            // ItemSpawner
            GameObject spawnerObject = new GameObject("ItemSpawner");
            ItemSpawner spawner = spawnerObject.AddComponent<ItemSpawner>();
            Transform pointsRoot = Build.Empty("PuntosDeObjetos", null, Vector3.zero);

            SpawnGroupData[] groups =
            {
                new SpawnGroupData("Llave de la verja", assets.GateKeyPickup, 1, Layout.GateKeyPoints),
                new SpawnGroupData("Pilas", assets.BatteryPickup, 4, Layout.BatteryPoints),
                new SpawnGroupData("Flechas", assets.ArrowPickup, 3, Layout.ArrowPoints),
                new SpawnGroupData("Bate", assets.BatPickup, 1, Layout.BatPoints),
                new SpawnGroupData("Arco", assets.BowPickup, 1, Layout.BowPoints),
                new SpawnGroupData("Tacón", assets.HighHeelPickup, 1, Layout.HeelPoints),
                new SpawnGroupData("Urna", assets.UrnPickup, 1, Layout.UrnPoints)
            };

            Props props = new Props(spawner)
                .Ref("mausoleumLock", level.Lock)
                .Ref("postIt", note)
                .Refs("postItPoints", level.PostItPoints)
                .Int("codeLength", 4);

            SerializedProperty array = props.Raw("groups");
            if (array != null)
            {
                System.Random random = new System.Random(99);
                array.arraySize = groups.Length;
                for (int g = 0; g < groups.Length; g++)
                {
                    SpawnGroupData data = groups[g];
                    Transform folder = Build.Empty(data.Label, pointsRoot, Vector3.zero);
                    SerializedProperty element = array.GetArrayElementAtIndex(g);
                    element.FindPropertyRelative("label").stringValue = data.Label;
                    SerializedProperty prefabField = element.FindPropertyRelative("prefab");
                    prefabField.objectReferenceValue = data.Prefab;
                    if (data.Prefab != null && prefabField.objectReferenceValue == null)
                    {
                        SceneBuilderLog.Warn("El ItemSpawner no acepta el prefab '" + data.Label + "': el tipo del campo no es " +
                                             "GraveNight.Interaction.Pickup. Revisa los 'using' de ItemSpawner.cs.", spawner);
                    }
                    element.FindPropertyRelative("count").intValue = data.Count;

                    SerializedProperty points = element.FindPropertyRelative("candidatePoints");
                    points.arraySize = data.Points.Length;
                    for (int p = 0; p < data.Points.Length; p++)
                    {
                        Transform point = Build.Empty(data.Label + "_" + (p + 1), folder, data.Points[p], random.Next(0, 360));
                        points.GetArrayElementAtIndex(p).objectReferenceValue = point;
                    }
                }
            }
            props.Apply();
        }

        private struct SpawnGroupData
        {
            public readonly string Label;
            public readonly Pickup Prefab;
            public readonly int Count;
            public readonly Vector3[] Points;

            public SpawnGroupData(string label, Pickup prefab, int count, Vector3[] points)
            {
                Label = label;
                Prefab = prefab;
                Count = count;
                Points = points;
            }
        }

        /// <summary>Hornea el NavMesh y lo guarda como asset junto a la escena (como el botón Bake).</summary>
        private static void BakeNavMesh(NavMeshSurface surface)
        {
            surface.BuildNavMesh();
            if (surface.navMeshData == null)
            {
                SceneBuilderLog.Warn("No se ha podido hornear el NavMesh. Selecciona 'Nivel' y pulsa Bake en NavMesh Surface.");
                return;
            }
            string path = NavMeshFolder + "/NavMesh-Nivel.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(surface.navMeshData, path);
            EditorUtility.SetDirty(surface);
        }

        /// <summary>La escena del cementerio pasa a ser la primera de la build (la que recarga el GameManager).</summary>
        private static void AddToBuildSettings()
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
            for (int i = 0; i < current.Length; i++)
            {
                if (current[i].path != ScenePath) scenes.Add(new EditorBuildSettingsScene(current[i].path, false));
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ---------------------------------------------------------- Comprobación

        /// <summary>Campos que pueden quedarse vacíos sin que el juego falle (audio, iconos, animación).</summary>
        private static readonly HashSet<string> OptionalFields = new HashSet<string>
        {
            "animator", "icon", "calmMusic", "chaseMusic", "caughtClip", "victoryClip", "defeatClip"
        };

        /// <summary>
        /// Revisa la escena abierta: referencias vacías en los scripts del juego, gestores únicos,
        /// EventSystem, NavMesh y que la abuela pueda llegar a todos sus puntos. Devuelve el nº de avisos.
        /// </summary>
        public static int Validate()
        {
            int before = SceneBuilderLog.Warnings;

            MonoBehaviour[] behaviours = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour == null) continue;
                string ns = behaviour.GetType().Namespace;
                if (ns == null || !ns.StartsWith("GraveNight")) continue;

                SerializedObject serialized = new SerializedObject(behaviour);
                SerializedProperty it = serialized.GetIterator();
                bool enterChildren = true;
                while (it.NextVisible(enterChildren))
                {
                    enterChildren = true;
                    if (it.propertyType != SerializedPropertyType.ObjectReference || it.propertyPath == "m_Script") continue;
                    if (it.objectReferenceValue != null || OptionalFields.Contains(it.name)) continue;
                    SceneBuilderLog.Warn("Referencia vacía: " + behaviour.GetType().Name + "." + it.propertyPath +
                                         " en '" + behaviour.gameObject.name + "'.", behaviour);
                }
            }

            ExpectOne<GameManager>("GameManager");
            ExpectOne<UIManager>("UIManager");
            ExpectOne<AudioManager>("AudioManager");
            ExpectOne<PlayerController>("jugador (PlayerController)");
            ExpectOne<GrannyBrain>("abuela (GrannyBrain)");
            ExpectOne<ItemSpawner>("ItemSpawner");
            ExpectOne<EventSystem>("EventSystem");

            ValidateNavigation();

#if !ENABLE_INPUT_SYSTEM
            SceneBuilderLog.Warn("El nuevo Input System no está activo. Edit → Project Settings → Player → " +
                                 "Active Input Handling = 'Input System Package (New)' o 'Both', y reinicia Unity.");
#endif
            if (EditorBuildSettings.scenes.Length == 0 || EditorBuildSettings.scenes[0].path != ScenePath)
            {
                SceneBuilderLog.Warn("La escena " + ScenePath + " no es la primera de File → Build Profiles / Build Settings.");
            }

            int problems = SceneBuilderLog.Warnings - before;
            if (problems == 0) SceneBuilderLog.Info("Comprobación correcta: escena lista para jugar.");
            return problems;
        }

        private static void ExpectOne<T>(string label) where T : Object
        {
            int count = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            if (count != 1) SceneBuilderLog.Warn("Debe haber exactamente un " + label + " en la escena y hay " + count + ".");
        }

        /// <summary>Comprueba que la abuela llega (camino completo) a sus puntos de patrulla y a cada escondite.</summary>
        private static void ValidateNavigation()
        {
            if (NavMesh.CalculateTriangulation().vertices.Length == 0)
            {
                SceneBuilderLog.Warn("No hay NavMesh horneado: la abuela no podrá moverse.");
                return;
            }

            GrannyBrain granny = Object.FindAnyObjectByType<GrannyBrain>();
            if (granny == null) return;
            Vector3 start = granny.transform.position;

            List<KeyValuePair<string, Vector3>> targets = new List<KeyValuePair<string, Vector3>>();
            PatrolRoute route = Object.FindAnyObjectByType<PatrolRoute>();
            if (route != null)
            {
                SerializedProperty points = new SerializedObject(route).FindProperty("points");
                for (int i = 0; points != null && i < points.arraySize; i++)
                {
                    Transform point = points.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
                    if (point != null) targets.Add(new KeyValuePair<string, Vector3>("punto de patrulla " + point.name, point.position));
                }
            }
            HidingSpot[] spots = Object.FindObjectsByType<HidingSpot>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < spots.Length; i++)
            {
                targets.Add(new KeyValuePair<string, Vector3>("escondite " + spots[i].name, spots[i].InspectPosition));
            }
            PlayerController player = Object.FindAnyObjectByType<PlayerController>();
            if (player != null) targets.Add(new KeyValuePair<string, Vector3>("jugador", player.transform.position));

            NavMeshHit startHit;
            if (!NavMesh.SamplePosition(start, out startHit, 1f, NavMesh.AllAreas))
            {
                SceneBuilderLog.Warn("La abuela no está sobre el NavMesh.", granny);
                return;
            }

            NavMeshPath path = new NavMeshPath();
            for (int i = 0; i < targets.Count; i++)
            {
                NavMeshHit hit;
                bool onMesh = NavMesh.SamplePosition(targets[i].Value, out hit, 1f, NavMesh.AllAreas);
                if (!onMesh || !NavMesh.CalculatePath(startHit.position, hit.position, NavMesh.AllAreas, path) ||
                    path.status != NavMeshPathStatus.PathComplete)
                {
                    SceneBuilderLog.Warn("La abuela no puede llegar al " + targets[i].Key + " (" + targets[i].Value + ").");
                }
            }
        }
    }
}
