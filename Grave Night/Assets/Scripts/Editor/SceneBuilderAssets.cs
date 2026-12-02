using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GraveNight.EditorTools
{
    // Dentro del namespace para que tengan prioridad sobre scripts de la plantilla sin namespace
    // (la plantilla de Unity trae, por ejemplo, su propia clase "Pickup").
    using GraveNight.AI;
    using GraveNight.Interaction;
    using GraveNight.Items;
    using GraveNight.Player;
    using GraveNight.Weapons;

    /// <summary>
    /// Referencias a todos los assets que necesita la escena (materiales, datos,
    /// prefabs y controles). Las crea GameAssets.LoadOrCreate().
    /// </summary>
    internal sealed class GameAssets
    {
        // Datos (ScriptableObjects)
        public PlayerConfig PlayerConfig;
        public GrannyConfig GrannyConfig;
        public WeaponData Bat, Bow, Urn, HighHeel;
        public ItemData BatteryItem, ArrowItem, GateKeyItem, TractorKeyItem;

        // Prefabs de objetos recogibles
        public Pickup BatteryPickup, ArrowPickup, GateKeyPickup, TractorKeyPickup;
        public Pickup BatPickup, BowPickup, UrnPickup, HighHeelPickup;

        // Controles: nombre de la acción → referencia que se arrastra al PlayerInputReader
        public Dictionary<string, InputActionReference> Actions = new Dictionary<string, InputActionReference>();
    }

    /// <summary>Materiales del nivel (URP/Lit, sin shaders propios).</summary>
    internal static class Palette
    {
        public static Material Ground, Path, Stone, DarkStone, Wall, Wood, DarkWood, Bark, Metal, Rust, Brass;
        public static Material TractorPaint, Tire, Dress, Shawl, Skin, Hair, Eyes, Lantern, Window;
        public static Material Gold, Battery, Ceramic, HeelRed, Feather, PostIt, Roof;
        public static Material GroundOuter;

        public static void Load()
        {
            Ground = Mat("Suelo", new Color(0.10f, 0.12f, 0.08f));
            Path = Mat("Camino", new Color(0.20f, 0.16f, 0.11f));
            Stone = Mat("Piedra", new Color(0.36f, 0.36f, 0.38f));
            DarkStone = Mat("PiedraOscura", new Color(0.20f, 0.20f, 0.22f));
            Wall = Mat("Muro", new Color(0.24f, 0.22f, 0.21f));
            Wood = Mat("Madera", new Color(0.32f, 0.21f, 0.12f));
            DarkWood = Mat("MaderaOscura", new Color(0.16f, 0.10f, 0.06f));
            Bark = Mat("Corteza", new Color(0.13f, 0.10f, 0.08f));
            Metal = Mat("Metal", new Color(0.09f, 0.09f, 0.10f), 0.6f);
            Rust = Mat("Oxido", new Color(0.33f, 0.15f, 0.08f), 0.2f);
            Brass = Mat("Laton", new Color(0.70f, 0.55f, 0.20f), 0.7f, new Color(0.25f, 0.18f, 0.05f));
            TractorPaint = Mat("PinturaTractor", new Color(0.42f, 0.07f, 0.05f), 0.3f);
            Tire = Mat("Neumatico", new Color(0.05f, 0.05f, 0.05f));
            Dress = Mat("VestidoAbuela", new Color(0.12f, 0.08f, 0.12f));
            Shawl = Mat("ChalAbuela", new Color(0.30f, 0.27f, 0.25f));
            Skin = Mat("PielAbuela", new Color(0.62f, 0.55f, 0.50f));
            Hair = Mat("PeloAbuela", new Color(0.70f, 0.70f, 0.70f));
            Eyes = Mat("OjosAbuela", Color.black, 0.5f, new Color(2.5f, 0.1f, 0.05f));
            Lantern = Mat("Farolillo", new Color(0.9f, 0.6f, 0.3f), 0.5f, new Color(2.0f, 1.0f, 0.35f));
            Window = Mat("VentanaIluminada", new Color(0.6f, 0.4f, 0.2f), 0.5f, new Color(1.5f, 0.8f, 0.3f));
            Gold = Mat("LlaveDorada", new Color(0.85f, 0.68f, 0.25f), 0.8f, new Color(0.9f, 0.65f, 0.15f));
            Battery = Mat("Pila", new Color(0.15f, 0.15f, 0.15f), 0.4f, new Color(0.6f, 0.55f, 0.05f));
            Ceramic = Mat("Ceramica", new Color(0.45f, 0.40f, 0.33f), 0.5f, new Color(0.08f, 0.07f, 0.05f));
            HeelRed = Mat("RojoTacon", new Color(0.55f, 0.02f, 0.04f), 0.7f, new Color(0.25f, 0.0f, 0.02f));
            Feather = Mat("Pluma", new Color(0.85f, 0.85f, 0.80f), 0.1f, new Color(0.12f, 0.12f, 0.12f));
            PostIt = Mat("PostIt", new Color(1.0f, 0.92f, 0.35f), 0.1f, new Color(0.55f, 0.5f, 0.12f));
            Roof = Mat("Tejado", new Color(0.12f, 0.11f, 0.11f));
            GroundOuter = Ground;
        }

        /// <summary>
        /// Sustituye los materiales del nivel por los del tema visual (si están puestos).
        /// Los objetos recogibles conservan los suyos. El suelo se copia con la textura repetida
        /// para que no se vea estirada en 50 m.
        /// </summary>
        public static void ApplyTheme(SceneTheme theme)
        {
            if (theme == null) return;
            if (theme.piedra != null)
            {
                Stone = theme.piedra;
                DarkStone = theme.piedra;
                Wall = theme.piedra;
            }
            if (theme.madera != null)
            {
                Wood = theme.madera;
                DarkWood = theme.madera;
            }
            if (theme.suelo != null)
            {
                float tile = Mathf.Max(0.5f, theme.tamanoTexturaSuelo);
                Ground = TiledCopy(theme.suelo, "SueloTema", (Layout.Half * 2f + 1f) / tile);
                GroundOuter = TiledCopy(theme.suelo, "SueloTemaExterior", 140f / tile);
            }
        }

        private static Material TiledCopy(Material source, string name, float repeat)
        {
            string path = SceneBuilder.MaterialsFolder + "/" + name + ".mat";
            AssetDatabase.DeleteAsset(path);
            Material copy = new Material(source);
            Vector2 scale = new Vector2(repeat, repeat);
            if (copy.HasProperty("_BaseMap")) copy.SetTextureScale("_BaseMap", scale);
            if (copy.HasProperty("_MainTex")) copy.SetTextureScale("_MainTex", scale);
            AssetDatabase.CreateAsset(copy, path);
            return copy;
        }

        private static Material Mat(string name, Color color, float smoothness = 0.1f, Color? emission = null)
        {
            string path = SceneBuilder.MaterialsFolder + "/" + name + ".mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
            if (emission.HasValue)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission.Value);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }

    internal static class GameAssetFactory
    {
        public static GameAssets LoadOrCreate()
        {
            Palette.Load();

            GameAssets a = new GameAssets();
            a.Actions = InputActionsFactory.LoadOrCreate();

            a.PlayerConfig = Build.LoadOrCreateAsset<PlayerConfig>(SceneBuilder.ConfigFolder + "/PlayerConfig.asset", null);
            a.GrannyConfig = Build.LoadOrCreateAsset<GrannyConfig>(SceneBuilder.ConfigFolder + "/GrannyConfig.asset", null);

            a.BatteryItem = Item("Pila", "Pila", "Recarga la linterna.");
            a.ArrowItem = Item("Flecha", "Flecha", "Munición para el arco.");
            a.GateKeyItem = Item("LlaveVerjaEscondida", "Llave oxidada", "Una de las dos llaves de la verja principal.");
            a.TractorKeyItem = Item("LlaveTractor", "Llave del tractor", "Arranca el tractor abandonado.");

            Projectile arrow = ProjectilePrefab("FlechaProyectil", BuildArrowProjectile);
            Projectile urn = ProjectilePrefab("UrnaProyectil", BuildUrnProjectile);
            Projectile heel = ProjectilePrefab("TaconProyectil", BuildHeelProjectile);

            a.Bat = Weapon("Bate", WeaponType.Bat, "Bate", 3, 0.8f, true, 3f, 2.2f, 8f, 0f, null, 0f, 0f);
            a.Bow = Weapon("Arco", WeaponType.Bow, "Arco", 3, 0.7f, false, 2.5f, 0f, 3f, 4f, arrow, 30f, 0f);
            a.Urn = Weapon("Urna", WeaponType.Urn, "Urna", 1, 0.5f, true, 6f, 0f, 2f, 15f, urn, 12f, 0.2f);
            a.HighHeel = Weapon("Tacon", WeaponType.HighHeel, "Tacón", 1, 0.5f, true, 1.5f, 0f, 1f, 12f, heel, 14f, 0.15f);

            a.BatteryPickup = PickupPrefab<BatteryPickup>("Pila", BuildBatteryPickup, a);
            a.ArrowPickup = PickupPrefab<ArrowPickup>("FlechaSuelta", BuildArrowPickup, a);
            a.GateKeyPickup = PickupPrefab<KeyPickup>("LlaveVerja", BuildGateKeyPickup, a);
            a.TractorKeyPickup = PickupPrefab<KeyPickup>("LlaveTractor", BuildTractorKeyPickup, a);
            a.BatPickup = PickupPrefab<WeaponPickup>("ArmaBate", BuildBatPickup, a);
            a.BowPickup = PickupPrefab<WeaponPickup>("ArmaArco", BuildBowPickup, a);
            a.UrnPickup = PickupPrefab<WeaponPickup>("ArmaUrna", BuildUrnPickup, a);
            a.HighHeelPickup = PickupPrefab<WeaponPickup>("ArmaTacon", BuildHeelPickup, a);

            AssetDatabase.SaveAssets();
            return a;
        }

        // ------------------------------------------------------------------ Datos

        private static ItemData Item(string file, string displayName, string description)
        {
            return Build.LoadOrCreateAsset<ItemData>(SceneBuilder.ItemsFolder + "/" + file + ".asset", item =>
            {
                new Props(item).Str("displayName", displayName).Str("description", description).Apply();
            });
        }

        private static WeaponData Weapon(string file, WeaponType type, string displayName, int maxUses, float cooldown,
            bool discardWhenEmpty, float stun, float range, float useNoise, float impactNoise,
            Projectile projectile, float speed, float arc)
        {
            WeaponData weapon = Build.LoadOrCreateAsset<WeaponData>(SceneBuilder.WeaponsFolder + "/" + file + ".asset", data =>
            {
                new Props(data)
                    .Enum("type", (int)type)
                    .Str("displayName", displayName)
                    .Int("maxUses", maxUses)
                    .Float("cooldown", cooldown)
                    .Bool("discardWhenEmpty", discardWhenEmpty)
                    .Float("stunDuration", stun)
                    .Float("range", range)
                    .Float("useNoiseRadius", useNoise)
                    .Float("impactNoiseRadius", impactNoise)
                    .Ref("projectilePrefab", projectile)
                    .Float("projectileSpeed", speed)
                    .Float("throwArc", arc)
                    .Apply();
            });

            // Si el arma ya existía pero perdió su proyectil (prefab recreado), se vuelve a enlazar.
            if (projectile != null && weapon.ProjectilePrefab == null)
            {
                new Props(weapon).Ref("projectilePrefab", projectile).Apply();
                EditorUtility.SetDirty(weapon);
            }
            return weapon;
        }

        // ------------------------------------------------------------- Proyectiles

        private static Projectile ProjectilePrefab(string name, System.Func<GameObject> build)
        {
            return Build.LoadOrBuildPrefab<Projectile>(SceneBuilder.ProjectilesFolder + "/" + name + ".prefab", build);
        }

        private static GameObject ProjectileRoot(string name, float mass)
        {
            GameObject root = new GameObject(name);
            root.AddComponent<Projectile>(); // añade también el Rigidbody (RequireComponent)
            Rigidbody body = root.GetComponent<Rigidbody>();
            body.mass = mass;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            return root;
        }

        private static GameObject BuildArrowProjectile()
        {
            GameObject root = ProjectileRoot("FlechaProyectil", 0.1f);
            CapsuleCollider c = root.AddComponent<CapsuleCollider>();
            c.direction = 2; // eje Z: la flecha vuela hacia delante
            c.radius = 0.04f;
            c.height = 0.75f;
            ArrowVisual(root.transform, 0f);
            return root;
        }

        private static GameObject BuildUrnProjectile()
        {
            GameObject root = ProjectileRoot("UrnaProyectil", 1.2f);
            SphereCollider c = root.AddComponent<SphereCollider>();
            c.radius = 0.2f;
            Build.Prim(PrimitiveType.Sphere, "Cuerpo", root.transform, Vector3.zero, new Vector3(0.32f, 0.34f, 0.32f), Palette.Ceramic, false);
            Build.Prim(PrimitiveType.Cylinder, "Cuello", root.transform, new Vector3(0f, 0.18f, 0f), new Vector3(0.12f, 0.05f, 0.12f), Palette.Ceramic, false);
            return root;
        }

        private static GameObject BuildHeelProjectile()
        {
            GameObject root = ProjectileRoot("TaconProyectil", 0.3f);
            BoxCollider c = root.AddComponent<BoxCollider>();
            c.size = new Vector3(0.1f, 0.14f, 0.26f);
            HeelVisual(root.transform, -0.06f);
            return root;
        }

        // ------------------------------------------------------ Objetos recogibles

        /// <summary>Se busca el script concreto (BatteryPickup, KeyPickup...), no la clase base Pickup.</summary>
        private static T PickupPrefab<T>(string name, System.Func<GameAssets, GameObject> build, GameAssets assets) where T : Pickup
        {
            return Build.LoadOrBuildPrefab<T>(SceneBuilder.PickupsFolder + "/" + name + ".prefab", () => build(assets));
        }

        /// <summary>
        /// Raíz del objeto en el suelo con un collider trigger algo más grande que el modelo:
        /// así es fácil apuntarle con el raycast de interacción y no estorba al andar.
        /// </summary>
        private static GameObject PickupRoot(string name, Vector3 triggerSize)
        {
            GameObject root = new GameObject(name);
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = triggerSize;
            trigger.center = new Vector3(0f, triggerSize.y * 0.5f, 0f);
            return root;
        }

        private static GameObject BuildBatteryPickup(GameAssets a)
        {
            GameObject root = PickupRoot("Pila", new Vector3(0.45f, 0.3f, 0.45f));
            Build.Prim(PrimitiveType.Cylinder, "Cuerpo", root.transform, new Vector3(0f, 0.045f, 0f), new Vector3(0.09f, 0.11f, 0.09f), Palette.Battery, false, new Vector3(0f, 0f, 90f));
            Build.Prim(PrimitiveType.Cylinder, "Polo", root.transform, new Vector3(0.115f, 0.045f, 0f), new Vector3(0.04f, 0.012f, 0.04f), Palette.Metal, false, new Vector3(0f, 0f, 90f));
            BatteryPickup pickup = root.AddComponent<BatteryPickup>();
            new Props(pickup).Ref("data", a.BatteryItem).Float("charge", 0.5f).Apply();
            return root;
        }

        private static GameObject BuildArrowPickup(GameAssets a)
        {
            GameObject root = PickupRoot("FlechaSuelta", new Vector3(0.35f, 0.3f, 0.9f));
            Transform visual = Build.Empty("Flecha", root.transform, new Vector3(0f, 0.03f, 0f));
            ArrowVisual(visual, 0f);
            ArrowPickup pickup = root.AddComponent<ArrowPickup>();
            new Props(pickup).Ref("data", a.ArrowItem).Int("arrows", 1).Apply();
            return root;
        }

        private static GameObject BuildGateKeyPickup(GameAssets a)
        {
            GameObject root = PickupRoot("LlaveVerja", new Vector3(0.45f, 0.3f, 0.55f));
            KeyVisual(root.transform);
            KeyPickup pickup = root.AddComponent<KeyPickup>();
            new Props(pickup).Ref("data", a.GateKeyItem).Enum("keyType", (int)KeyType.GateKeyHidden).Apply();
            return root;
        }

        private static GameObject BuildTractorKeyPickup(GameAssets a)
        {
            GameObject root = PickupRoot("LlaveTractor", new Vector3(0.45f, 0.3f, 0.65f));
            KeyVisual(root.transform);
            Build.Prim(PrimitiveType.Cube, "Etiqueta", root.transform, new Vector3(0f, 0.012f, -0.26f), new Vector3(0.09f, 0.01f, 0.12f), Palette.HeelRed, false);
            KeyPickup pickup = root.AddComponent<KeyPickup>();
            new Props(pickup).Ref("data", a.TractorKeyItem).Enum("keyType", (int)KeyType.TractorKey).Apply();
            return root;
        }

        private static GameObject BuildBatPickup(GameAssets a)
        {
            GameObject root = PickupRoot("ArmaBate", new Vector3(0.4f, 0.3f, 1.1f));
            Build.Prim(PrimitiveType.Cylinder, "Cuerpo", root.transform, new Vector3(0f, 0.045f, 0.12f), new Vector3(0.08f, 0.3f, 0.08f), Palette.Wood, false, new Vector3(90f, 0f, 0f));
            Build.Prim(PrimitiveType.Cylinder, "Mango", root.transform, new Vector3(0f, 0.045f, -0.38f), new Vector3(0.04f, 0.22f, 0.04f), Palette.DarkWood, false, new Vector3(90f, 0f, 0f));
            return WeaponRoot(root, a.Bat);
        }

        private static GameObject BuildBowPickup(GameAssets a)
        {
            GameObject root = PickupRoot("ArmaArco", new Vector3(0.5f, 0.3f, 1.3f));
            Transform t = root.transform;
            // Arco tumbado en el suelo: pala central y dos palas inclinadas (giro en Y).
            Build.Prim(PrimitiveType.Cylinder, "PalaCentral", t, new Vector3(0.08f, 0.03f, 0f), new Vector3(0.035f, 0.22f, 0.035f), Palette.Wood, false, new Vector3(90f, 0f, 0f));
            Build.Prim(PrimitiveType.Cylinder, "PalaSuperior", t, new Vector3(0.02f, 0.03f, 0.40f), new Vector3(0.03f, 0.19f, 0.03f), Palette.Wood, false, new Vector3(90f, -18.4f, 0f));
            Build.Prim(PrimitiveType.Cylinder, "PalaInferior", t, new Vector3(0.02f, 0.03f, -0.40f), new Vector3(0.03f, 0.19f, 0.03f), Palette.Wood, false, new Vector3(90f, 18.4f, 0f));
            Build.Prim(PrimitiveType.Cube, "Cuerda", t, new Vector3(-0.04f, 0.03f, 0f), new Vector3(0.006f, 0.006f, 1.16f), Palette.Feather, false);
            return WeaponRoot(root, a.Bow);
        }

        private static GameObject BuildUrnPickup(GameAssets a)
        {
            GameObject root = PickupRoot("ArmaUrna", new Vector3(0.45f, 0.6f, 0.45f));
            Transform t = root.transform;
            Build.Prim(PrimitiveType.Cylinder, "Base", t, new Vector3(0f, 0.16f, 0f), new Vector3(0.26f, 0.16f, 0.26f), Palette.Ceramic, false);
            Build.Prim(PrimitiveType.Sphere, "Cuerpo", t, new Vector3(0f, 0.32f, 0f), new Vector3(0.28f, 0.22f, 0.28f), Palette.Ceramic, false);
            Build.Prim(PrimitiveType.Cylinder, "Cuello", t, new Vector3(0f, 0.45f, 0f), new Vector3(0.12f, 0.05f, 0.12f), Palette.Ceramic, false);
            Build.Prim(PrimitiveType.Sphere, "Tapa", t, new Vector3(0f, 0.5f, 0f), new Vector3(0.1f, 0.06f, 0.1f), Palette.Brass, false);
            return WeaponRoot(root, a.Urn);
        }

        private static GameObject BuildHeelPickup(GameAssets a)
        {
            GameObject root = PickupRoot("ArmaTacon", new Vector3(0.35f, 0.3f, 0.45f));
            HeelVisual(root.transform, 0f);
            return WeaponRoot(root, a.HighHeel);
        }

        private static GameObject WeaponRoot(GameObject root, WeaponData data)
        {
            WeaponPickup pickup = root.AddComponent<WeaponPickup>();
            new Props(pickup).Ref("weaponData", data).Apply();
            return root;
        }

        // ----------------------------------------------------- Modelos compartidos

        /// <summary>Flecha orientada en el eje Z local (la punta hacia +Z).</summary>
        private static void ArrowVisual(Transform parent, float y)
        {
            Build.Prim(PrimitiveType.Cylinder, "Asta", parent, new Vector3(0f, y, 0f), new Vector3(0.025f, 0.35f, 0.025f), Palette.Wood, false, new Vector3(90f, 0f, 0f));
            Build.Prim(PrimitiveType.Cube, "Punta", parent, new Vector3(0f, y, 0.37f), new Vector3(0.045f, 0.045f, 0.08f), Palette.Metal, false, new Vector3(0f, 0f, 45f));
            Build.Prim(PrimitiveType.Cube, "PlumaA", parent, new Vector3(0f, y, -0.31f), new Vector3(0.005f, 0.07f, 0.12f), Palette.Feather, false);
            Build.Prim(PrimitiveType.Cube, "PlumaB", parent, new Vector3(0f, y, -0.31f), new Vector3(0.07f, 0.005f, 0.12f), Palette.Feather, false);
        }

        private static void KeyVisual(Transform parent)
        {
            Build.Prim(PrimitiveType.Cylinder, "Anilla", parent, new Vector3(0f, 0.012f, -0.13f), new Vector3(0.11f, 0.008f, 0.11f), Palette.Gold, false);
            Build.Prim(PrimitiveType.Cube, "Tija", parent, new Vector3(0f, 0.012f, 0.02f), new Vector3(0.03f, 0.02f, 0.22f), Palette.Gold, false);
            Build.Prim(PrimitiveType.Cube, "Paleta", parent, new Vector3(0.04f, 0.012f, 0.1f), new Vector3(0.06f, 0.02f, 0.05f), Palette.Gold, false);
        }

        /// <summary>Zapato de tacón con la punta hacia +Z y el tacón atrás.</summary>
        private static void HeelVisual(Transform parent, float y)
        {
            Build.Prim(PrimitiveType.Cube, "Suela", parent, new Vector3(0f, y + 0.07f, 0f), new Vector3(0.08f, 0.02f, 0.25f), Palette.HeelRed, false, new Vector3(20f, 0f, 0f));
            Build.Prim(PrimitiveType.Cylinder, "Tacon", parent, new Vector3(0f, y + 0.055f, -0.11f), new Vector3(0.025f, 0.055f, 0.025f), Palette.Metal, false);
            Build.Prim(PrimitiveType.Cube, "Empeine", parent, new Vector3(0f, y + 0.06f, 0.08f), new Vector3(0.085f, 0.05f, 0.08f), Palette.HeelRed, false, new Vector3(20f, 0f, 0f));
        }
    }

    /// <summary>
    /// Crea el asset de controles (Input System) si no existe y devuelve las
    /// referencias a sus acciones, que son lo que pide el PlayerInputReader.
    /// </summary>
    internal static class InputActionsFactory
    {
        public static Dictionary<string, InputActionReference> LoadOrCreate()
        {
            string path = SceneBuilder.InputFolder + "/GraveNightControls.inputactions";
            if (!File.Exists(path))
            {
                File.WriteAllText(path, Json);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            }

            Dictionary<string, InputActionReference> result = new Dictionary<string, InputActionReference>();
            Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(path);
            for (int i = 0; i < subAssets.Length; i++)
            {
                InputActionReference reference = subAssets[i] as InputActionReference;
                if (reference == null) continue;

                string actionName = reference.action != null ? reference.action.name : reference.name;
                int slash = actionName.LastIndexOf('/');
                if (slash >= 0) actionName = actionName.Substring(slash + 1);
                result[actionName] = reference;
            }

            if (result.Count == 0)
            {
                SceneBuilderLog.Warn("No se han encontrado acciones en " + path +
                                     ". Comprueba que el paquete Input System está instalado.");
            }
            return result;
        }

        // Mapa "Player". Teclas: WASD/flechas mover, ratón mirar, Shift correr, Ctrl/C agacharse,
        // E interactuar, clic izquierdo atacar, F linterna, rueda/Tab/Q cambiar de arma, Esc/P pausa.
        private const string Json = @"{
    ""version"": 1,
    ""name"": ""GraveNightControls"",
    ""maps"": [
        {
            ""name"": ""Player"",
            ""id"": ""6b1f2c3d-0000-4000-8000-000000000001"",
            ""actions"": [
                { ""name"": ""Move"", ""type"": ""Value"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000101"", ""expectedControlType"": ""Vector2"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": true },
                { ""name"": ""Look"", ""type"": ""Value"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000102"", ""expectedControlType"": ""Vector2"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": true },
                { ""name"": ""Run"", ""type"": ""Button"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000103"", ""expectedControlType"": ""Button"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": false },
                { ""name"": ""Crouch"", ""type"": ""Button"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000104"", ""expectedControlType"": ""Button"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": false },
                { ""name"": ""Interact"", ""type"": ""Button"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000105"", ""expectedControlType"": ""Button"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": false },
                { ""name"": ""Attack"", ""type"": ""Button"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000106"", ""expectedControlType"": ""Button"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": false },
                { ""name"": ""Flashlight"", ""type"": ""Button"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000107"", ""expectedControlType"": ""Button"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": false },
                { ""name"": ""NextWeapon"", ""type"": ""Button"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000108"", ""expectedControlType"": ""Button"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": false },
                { ""name"": ""PreviousWeapon"", ""type"": ""Button"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000109"", ""expectedControlType"": ""Button"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": false },
                { ""name"": ""Pause"", ""type"": ""Button"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000110"", ""expectedControlType"": ""Button"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": false }
            ],
            ""bindings"": [
                { ""name"": ""WASD"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000201"", ""path"": ""2DVector"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Move"", ""isComposite"": true, ""isPartOfComposite"": false },
                { ""name"": ""up"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000202"", ""path"": ""<Keyboard>/w"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Move"", ""isComposite"": false, ""isPartOfComposite"": true },
                { ""name"": ""down"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000203"", ""path"": ""<Keyboard>/s"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Move"", ""isComposite"": false, ""isPartOfComposite"": true },
                { ""name"": ""left"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000204"", ""path"": ""<Keyboard>/a"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Move"", ""isComposite"": false, ""isPartOfComposite"": true },
                { ""name"": ""right"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000205"", ""path"": ""<Keyboard>/d"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Move"", ""isComposite"": false, ""isPartOfComposite"": true },
                { ""name"": ""Flechas"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000206"", ""path"": ""2DVector"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Move"", ""isComposite"": true, ""isPartOfComposite"": false },
                { ""name"": ""up"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000207"", ""path"": ""<Keyboard>/upArrow"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Move"", ""isComposite"": false, ""isPartOfComposite"": true },
                { ""name"": ""down"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000208"", ""path"": ""<Keyboard>/downArrow"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Move"", ""isComposite"": false, ""isPartOfComposite"": true },
                { ""name"": ""left"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000209"", ""path"": ""<Keyboard>/leftArrow"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Move"", ""isComposite"": false, ""isPartOfComposite"": true },
                { ""name"": ""right"", ""id"": ""6b1f2c3d-0000-4000-8000-000000000210"", ""path"": ""<Keyboard>/rightArrow"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Move"", ""isComposite"": false, ""isPartOfComposite"": true },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000211"", ""path"": ""<Mouse>/delta"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Look"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000212"", ""path"": ""<Keyboard>/leftShift"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Run"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000213"", ""path"": ""<Keyboard>/leftCtrl"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Crouch"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000214"", ""path"": ""<Keyboard>/c"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Crouch"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000215"", ""path"": ""<Keyboard>/e"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Interact"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000216"", ""path"": ""<Mouse>/leftButton"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Attack"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000217"", ""path"": ""<Keyboard>/f"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Flashlight"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000218"", ""path"": ""<Mouse>/scroll/up"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""NextWeapon"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000219"", ""path"": ""<Keyboard>/tab"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""NextWeapon"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000220"", ""path"": ""<Mouse>/scroll/down"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""PreviousWeapon"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000221"", ""path"": ""<Keyboard>/q"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""PreviousWeapon"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000222"", ""path"": ""<Keyboard>/escape"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Pause"", ""isComposite"": false, ""isPartOfComposite"": false },
                { ""name"": """", ""id"": ""6b1f2c3d-0000-4000-8000-000000000223"", ""path"": ""<Keyboard>/p"", ""interactions"": """", ""processors"": """", ""groups"": """", ""action"": ""Pause"", ""isComposite"": false, ""isPartOfComposite"": false }
            ]
        }
    ],
    ""controlSchemes"": []
}";
    }
}
