using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace GraveNight.EditorTools
{
    // Dentro del namespace para que tengan prioridad sobre scripts de la plantilla sin namespace
    // (la plantilla de Unity trae, por ejemplo, su propia clase "Pickup").
    using GraveNight.Interaction;

    /// <summary>
    /// Plano del cementerio (en metros, origen en el centro, +Z = norte).
    /// La verja está al sur, el mausoleo al noreste, la caseta del guarda
    /// al noroeste y el tractor al oeste. Todo cabe en un cuadrado de 50 × 50.
    /// </summary>
    internal static class Layout
    {
        public const float Half = 25f;               // medio lado del recinto
        public const float WallHeight = 3.2f;
        public const float WallThickness = 0.5f;

        public static readonly Vector3 PlayerSpawn = new Vector3(0f, 0.05f, -21f);
        public static readonly Vector3 GrannySpawn = new Vector3(-17f, 0.05f, 13.5f);
        public const float GrannySpawnYaw = 180f;

        public static readonly Vector3 MausoleumCenter = new Vector3(16f, 0f, 17f);
        public static readonly Vector3 HutCenter = new Vector3(-18f, 0f, 18f);
        public static readonly Vector3 TractorPosition = new Vector3(-21f, 0f, 4f);

        // Filas y columnas de lápidas (se deja libre el pasillo central x ∈ [-2, 2] y el transversal z ∈ [-1.5, 1.5]).
        public static readonly float[] GraveRows = { -15f, -10f, -5f, 5f, 10f };
        public static readonly float[] GraveCols = { -18f, -14f, -10f, -6f, 6f, 10f, 14f };
        public static readonly float[] NorthRows = { 15f, 20f };
        public static readonly float[] NorthCols = { -10f, -6f, 6f };

        /// <summary>Lápidas lisas (sin inclinar) donde puede aparecer el post-it.</summary>
        public static readonly Vector2[] PostItGraves =
        {
            new Vector2(6f, -5f), new Vector2(-10f, 5f), new Vector2(14f, -10f), new Vector2(-6f, 15f)
        };

        /// <summary>Escondites (tumbas abiertas): posición y giro en Y.</summary>
        public static readonly Vector3[] Tombs =
        {
            new Vector3(-12f, 0f, -12.5f), new Vector3(12f, 0f, -12.5f), new Vector3(-4f, 0f, -7.5f),
            new Vector3(16f, 0f, 2.5f), new Vector3(-16f, 0f, 2.5f), new Vector3(-8f, 0f, 12.5f)
        };
        /// <summary>Escondite dentro del mausoleo (sobre el suelo de 0,1 m), girado para salir hacia la sala.</summary>
        public static readonly Vector3 CryptTomb = new Vector3(13.35f, 0.1f, 17.2f);
        public const float CryptTombYaw = -90f;

        public static readonly Vector3[] Trees =
        {
            new Vector3(-23f, 0f, -23f), new Vector3(23f, 0f, -22f), new Vector3(-23f, 0f, 8f), new Vector3(23f, 0f, 5f),
            new Vector3(-4f, 0f, 22f), new Vector3(8f, 0f, 22.5f), new Vector3(22.5f, 0f, 22.5f),
            new Vector3(-12f, 0f, -20f), new Vector3(12f, 0f, -20f), new Vector3(-22f, 0f, -6f)
        };

        public static readonly Vector3[] PatrolPoints =
        {
            new Vector3(0f, 0f, -12f), new Vector3(-20f, 0f, 0f), new Vector3(20f, 0f, 0f), new Vector3(0f, 0f, 8f),
            new Vector3(0f, 0f, 18f), new Vector3(-8f, 0f, -17.5f), new Vector3(8f, 0f, -17.5f),
            new Vector3(-20f, 0f, -12.5f), new Vector3(20f, 0f, -8f), new Vector3(8f, 0f, 12f),
            new Vector3(-10f, 0f, 17f), new Vector3(17.5f, 0f, 11.5f), new Vector3(-20f, 0f, 10f)
        };

        // Puntos candidatos para el ItemSpawner (se eligen al azar en cada partida).
        public static readonly Vector3[] GateKeyPoints =
        {
            new Vector3(-18f, 0.02f, -14.25f), new Vector3(22.2f, 0.02f, -21.2f), new Vector3(-18f, 0.02f, 21.5f),
            new Vector3(-22.8f, 0.02f, 1.8f), new Vector3(12f, 0.02f, -11.6f), new Vector3(22.5f, 0.02f, 18.5f)
        };
        public static readonly Vector3[] BatteryPoints =
        {
            new Vector3(-2.5f, 0.02f, -16f), new Vector3(5f, 0.02f, -12.5f), new Vector3(-22f, 0.02f, -18f),
            new Vector3(21f, 0.02f, -2f), new Vector3(-8f, 0.02f, 7.5f), new Vector3(2.5f, 0.02f, 13f),
            new Vector3(-13f, 0.02f, 21.8f), new Vector3(9f, 0.02f, 18.5f), new Vector3(18.5f, 0.12f, 15.5f)
        };
        public static readonly Vector3[] ArrowPoints =
        {
            new Vector3(-15f, 0.02f, -20f), new Vector3(15f, 0.02f, -18f), new Vector3(-21f, 0.02f, -8f),
            new Vector3(19f, 0.02f, 7.5f), new Vector3(-3f, 0.02f, 20f), new Vector3(7.5f, 0.02f, 2.5f)
        };
        public static readonly Vector3[] BatPoints = { new Vector3(-6.5f, 0.02f, -18f), new Vector3(20.5f, 0.02f, -13f) };
        public static readonly Vector3[] BowPoints = { new Vector3(-12f, 0.02f, -2.5f), new Vector3(21f, 0.02f, 12f) };
        public static readonly Vector3[] HeelPoints = { new Vector3(3f, 0.02f, -19f), new Vector3(-8f, 0.02f, -12.5f), new Vector3(10f, 0.02f, -2.5f) };
        /// <summary>Sitios para la decoración del tema (pegados a muros y esquinas, fuera de los pasillos).</summary>
        public static readonly Vector3[] DecorPoints =
        {
            new Vector3(-24f, 0f, -24f), new Vector3(24f, 0f, -10f), new Vector3(24f, 0f, 14f), new Vector3(-24f, 0f, -14f),
            new Vector3(9f, 0f, -23.5f), new Vector3(-9f, 0f, -23.5f), new Vector3(5f, 0f, 23.8f), new Vector3(-14f, 0f, 23.8f),
            new Vector3(19f, 0f, -23.5f), new Vector3(-24f, 0f, 22f), new Vector3(10.5f, 0f, 7.5f), new Vector3(-21.5f, 0f, 14f)
        };

        public static readonly Vector3[] UrnPoints = { new Vector3(18.5f, 0.12f, 18.8f), new Vector3(-4f, 0.02f, 10f) };
    }

    /// <summary>Lo que el resto del constructor necesita del nivel.</summary>
    internal sealed class LevelRefs
    {
        public Transform LevelRoot;                 // lleva la NavMeshSurface
        public NavMeshSurface Surface;
        public Door MausoleumDoor;
        public CombinationLock Lock;
        public Vector3 TractorKeyPosition;
        public Transform PostItContainer;
        public readonly List<Transform> PostItPoints = new List<Transform>();
        public readonly List<Light> LampLights = new List<Light>();   // farolas: parpadeo con apagones
        public Light HutLight;
        public Light CandleLight;
    }

    internal static class LevelBuilder
    {
        private const int NotWalkableArea = 1;

        /// <summary>Tema visual (modelos y materiales de un paquete). Puede estar vacío.</summary>
        public static SceneTheme Theme;

        public static LevelRefs BuildLevel()
        {
            LevelRefs refs = new LevelRefs();

            BuildDecoration();

            GameObject level = new GameObject("Nivel");
            refs.LevelRoot = level.transform;
            refs.PostItContainer = Build.Empty("PuntosPostIt", null, Vector3.zero);

            Build.Prim(PrimitiveType.Cube, "Suelo", refs.LevelRoot, new Vector3(0f, -0.1f, 0f),
                new Vector3(Layout.Half * 2f + 1f, 0.2f, Layout.Half * 2f + 1f), Palette.Ground);

            BuildWalls(refs.LevelRoot);
            BuildGate(refs.LevelRoot);
            BuildMausoleum(refs.LevelRoot, refs);
            BuildHut(refs.LevelRoot, refs);
            BuildTractor(refs.LevelRoot);
            BuildGraves(refs.LevelRoot, refs);
            BuildHidingSpots(refs.LevelRoot);
            BuildTrees(refs.LevelRoot);
            BuildLampPosts(refs.LevelRoot, refs);

            // Puntos extra para el post-it: pared de la caseta y fachada del mausoleo.
            Transform postIts = refs.PostItContainer;
            refs.PostItPoints.Add(Build.Empty("PostIt_Caseta", postIts, new Vector3(-19.6f, 1.3f, Layout.HutCenter.z - 2.5f - 0.01f), 180f));
            refs.PostItPoints.Add(Build.Empty("PostIt_Mausoleo", postIts, new Vector3(13.2f, 1.3f, Layout.MausoleumCenter.z - 3.0f - 0.01f), 180f));

            NavMeshSurface surface = level.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            refs.Surface = surface;
            return refs;
        }

        // ---------------------------------------------------------------- Partes

        /// <summary>Suelo exterior y caminos: solo se ven, no entran en el NavMesh.</summary>
        private static void BuildDecoration()
        {
            Transform deco = Build.Empty("Decorado", null, Vector3.zero);
            Build.Prim(PrimitiveType.Cube, "SueloExterior", deco, new Vector3(0f, -0.12f, 0f), new Vector3(140f, 0.2f, 140f), Palette.GroundOuter);
            Build.Prim(PrimitiveType.Cube, "CaminoCentral", deco, new Vector3(0f, 0.005f, 0f), new Vector3(3f, 0.02f, 49f), Palette.Path, false);
            Build.Prim(PrimitiveType.Cube, "CaminoTransversal", deco, new Vector3(0f, 0.006f, 0f), new Vector3(49f, 0.02f, 3f), Palette.Path, false);
            Build.Prim(PrimitiveType.Cube, "CaminoMausoleo", deco, new Vector3(9f, 0.007f, 12f), new Vector3(16f, 0.02f, 1.6f), Palette.Path, false);

            // Bosque muerto alrededor del recinto: se ve entre los barrotes y a través de la niebla.
            Transform forest = Build.Empty("BosqueExterior", deco, Vector3.zero);
            System.Random random = new System.Random(31);
            for (int i = 0; i < 48; i++)
            {
                double angle = random.NextDouble() * System.Math.PI * 2.0;
                float radius = 29f + (float)random.NextDouble() * 20f;
                Vector3 position = new Vector3((float)System.Math.Cos(angle) * radius, 0f, (float)System.Math.Sin(angle) * radius);
                BuildTree(forest, "ArbolBosque_" + (i + 1), position, random, false);
            }

            // Objetos de ambiente del tema (sin colisión; no entran en el NavMesh).
            if (Theme != null)
            {
                Transform props = Build.Empty("DecoracionTema", deco, Vector3.zero);
                for (int i = 0; i < Layout.DecorPoints.Length; i++)
                {
                    GameObject model = SceneTheme.Pick(Theme.decoracion, random);
                    if (model == null) break;
                    Build.PlaceModel(model, "Decoracion_" + (i + 1), props, Layout.DecorPoints[i], random.Next(0, 360), 0f);
                }
            }
        }

        private static void BuildWalls(Transform parent)
        {
            Transform walls = Build.Empty("Muros", parent, Vector3.zero);
            float h = Layout.WallHeight, t = Layout.WallThickness, edge = Layout.Half + t * 0.5f, len = Layout.Half * 2f + t * 2f;
            float y = h * 0.5f;

            // Los muros son invisibles: solo bloquean el paso (y la vista). Lo que se ve es la verja de hierro.
            InvisibleWall(walls, "MuroNorte", new Vector3(0f, y, edge), new Vector3(len, h, t));
            InvisibleWall(walls, "MuroOeste", new Vector3(-edge, y, 0f), new Vector3(t, h, len));
            InvisibleWall(walls, "MuroEste", new Vector3(edge, y, 0f), new Vector3(t, h, len));

            // Muro sur partido por la verja (hueco de 4 m entre los pilares).
            float pieceLength = edge - 2.8f;
            float pieceCenter = 2.8f + pieceLength * 0.5f;
            InvisibleWall(walls, "MuroSurOeste", new Vector3(-pieceCenter, y, -edge), new Vector3(pieceLength, h, t));
            InvisibleWall(walls, "MuroSurEste", new Vector3(pieceCenter, y, -edge), new Vector3(pieceLength, h, t));

            Transform fence = Build.Empty("Valla", walls, Vector3.zero);
            float far = edge + t * 0.5f;
            Vector3[,] segments =
            {
                { new Vector3(-far, 0f, edge), new Vector3(far, 0f, edge) },
                { new Vector3(-edge, 0f, -far), new Vector3(-edge, 0f, far) },
                { new Vector3(edge, 0f, -far), new Vector3(edge, 0f, far) },
                { new Vector3(-far, 0f, -edge), new Vector3(-2.8f, 0f, -edge) },
                { new Vector3(2.8f, 0f, -edge), new Vector3(far, 0f, -edge) }
            };
            for (int i = 0; i < segments.GetLength(0); i++) FenceSegment(fence, segments[i, 0], segments[i, 1]);

            for (int side = -1; side <= 1; side += 2)
            {
                Build.Prim(PrimitiveType.Cube, side < 0 ? "PilarOeste" : "PilarEste", walls, new Vector3(2.4f * side, 1.8f, -edge), new Vector3(0.8f, 3.6f, 0.8f), Palette.Stone);
                Build.Prim(PrimitiveType.Sphere, "Remate", walls, new Vector3(2.4f * side, 3.85f, -edge), new Vector3(0.55f, 0.55f, 0.55f), Palette.Stone, false);
            }
        }

        /// <summary>Verja principal (final 1). Un collider en la raíz bloquea el paso hasta que se abre.</summary>
        private static void BuildGate(Transform parent)
        {
            GameObject gate = new GameObject("Verja");
            gate.transform.SetParent(parent, false);
            gate.transform.localPosition = new Vector3(0f, 0f, -(Layout.Half + Layout.WallThickness * 0.5f));

            BoxCollider block = gate.AddComponent<BoxCollider>();
            block.size = new Vector3(4f, 3f, 0.3f);
            block.center = new Vector3(0f, 1.5f, 0f);

            Transform t = gate.transform;
            if (Theme != null && Theme.verja != null)
            {
                // Se mide primero para girarla si su lado largo va en Z (la verja debe ir a lo ancho, en X).
                GameObject probe = Build.PlaceModel(Theme.verja, "Medida", null, Vector3.zero, 0f, 3f);
                if (probe != null)
                {
                    Bounds bounds;
                    Build.TryGetBounds(probe, out bounds);
                    Object.DestroyImmediate(probe);
                    float extraYaw = bounds.size.z > bounds.size.x ? 90f : 0f;

                    GameObject model = Build.PlaceModel(Theme.verja, "ModeloVerja", t, t.position, extraYaw + Theme.giroModelos, 3f);
                    Build.FitFootprint(model, t.position, 4.4f, 0.8f);
                    gate.AddComponent<Gate>();
                    return;
                }
            }
            for (int i = 0; i < 15; i++)
            {
                float x = -1.75f + i * 0.25f;
                Build.Prim(PrimitiveType.Cube, "Barrote", t, new Vector3(x, 1.4f, 0f), new Vector3(0.05f, 2.8f, 0.05f), Palette.Metal, false);
                Build.Prim(PrimitiveType.Cube, "Pincho", t, new Vector3(x, 2.88f, 0f), new Vector3(0.07f, 0.07f, 0.07f), Palette.Metal, false, new Vector3(45f, 0f, 45f));
            }
            float[] railHeights = { 0.25f, 1.4f, 2.7f };
            for (int i = 0; i < railHeights.Length; i++)
            {
                Build.Prim(PrimitiveType.Cube, "Travesano", t, new Vector3(0f, railHeights[i], 0f), new Vector3(4f, 0.08f, 0.08f), Palette.Metal, false);
            }
            // Las dos cerraduras (hacen falta las dos llaves).
            Build.Prim(PrimitiveType.Cube, "Cerradura1", t, new Vector3(-0.18f, 1.25f, 0.08f), new Vector3(0.22f, 0.3f, 0.1f), Palette.Rust, false);
            Build.Prim(PrimitiveType.Cube, "Cerradura2", t, new Vector3(0.18f, 1.25f, 0.08f), new Vector3(0.22f, 0.3f, 0.1f), Palette.Rust, false);

            gate.AddComponent<Gate>();
        }

        /// <summary>Mausoleo: puerta con candado de 4 cifras, altar con la llave del tractor y un escondite.</summary>
        private static void BuildMausoleum(Transform parent, LevelRefs refs)
        {
            Transform m = Build.Empty("Mausoleo", parent, Layout.MausoleumCenter);

            Build.Prim(PrimitiveType.Cube, "SueloInterior", m, new Vector3(0f, 0.05f, 0f), new Vector3(7.2f, 0.1f, 5.2f), Palette.DarkStone);
            Build.Prim(PrimitiveType.Cube, "Escalon", m, new Vector3(0f, 0.05f, -3.4f), new Vector3(2.4f, 0.1f, 0.8f), Palette.Stone);
            Build.Prim(PrimitiveType.Cube, "ParedFondo", m, new Vector3(0f, 2f, 2.8f), new Vector3(8f, 4f, 0.4f), Palette.Stone);
            Build.Prim(PrimitiveType.Cube, "ParedOeste", m, new Vector3(-3.8f, 2f, 0f), new Vector3(0.4f, 4f, 5.2f), Palette.Stone);
            Build.Prim(PrimitiveType.Cube, "ParedEste", m, new Vector3(3.8f, 2f, 0f), new Vector3(0.4f, 4f, 5.2f), Palette.Stone);
            Build.Prim(PrimitiveType.Cube, "FachadaOeste", m, new Vector3(-2.4f, 2f, -2.8f), new Vector3(3.2f, 4f, 0.4f), Palette.Stone);
            Build.Prim(PrimitiveType.Cube, "FachadaEste", m, new Vector3(2.4f, 2f, -2.8f), new Vector3(3.2f, 4f, 0.4f), Palette.Stone);
            Build.Prim(PrimitiveType.Cube, "Dintel", m, new Vector3(0f, 3.2f, -2.8f), new Vector3(1.6f, 1.6f, 0.4f), Palette.Stone);

            GameObject roof = Build.Prim(PrimitiveType.Cube, "Tejado", m, new Vector3(0f, 4.15f, 0f), new Vector3(8.8f, 0.3f, 6.8f), Palette.Roof);
            MarkNotWalkable(roof);
            Build.Prim(PrimitiveType.Cube, "CruzVertical", m, new Vector3(0f, 4.8f, -2.6f), new Vector3(0.15f, 1f, 0.15f), Palette.Stone, false);
            Build.Prim(PrimitiveType.Cube, "CruzHorizontal", m, new Vector3(0f, 5f, -2.6f), new Vector3(0.6f, 0.15f, 0.15f), Palette.Stone, false);

            // Altar con velas y la llave del tractor encima.
            Build.Prim(PrimitiveType.Cube, "Altar", m, new Vector3(0f, 0.6f, 1.9f), new Vector3(1.8f, 1f, 0.8f), Palette.Stone);
            Build.Prim(PrimitiveType.Cylinder, "Vela1", m, new Vector3(-0.6f, 1.2f, 1.95f), new Vector3(0.05f, 0.1f, 0.05f), Palette.Lantern, false);
            Build.Prim(PrimitiveType.Cylinder, "Vela2", m, new Vector3(0.6f, 1.2f, 1.95f), new Vector3(0.05f, 0.1f, 0.05f), Palette.Lantern, false);
            refs.CandleLight = Build.PointLight("LuzVelas", m, new Vector3(0f, 1.6f, 1.5f), new Color(1f, 0.6f, 0.3f), 2.5f, 6f);
            refs.TractorKeyPosition = Layout.MausoleumCenter + new Vector3(0f, 1.105f, 1.9f);

            // Puerta: la bisagra está en el borde oeste del hueco y gira hacia dentro.
            Transform hinge = Build.Empty("Puerta", m, new Vector3(-0.8f, 0f, -2.8f));
            GameObject leaf = Build.Prim(PrimitiveType.Cube, "Hoja", hinge, new Vector3(0.79f, 1.2f, 0f), new Vector3(1.58f, 2.36f, 0.15f), Palette.DarkWood);
            Build.Prim(PrimitiveType.Cube, "Pomo", hinge, new Vector3(1.4f, 1.1f, -0.1f), new Vector3(0.06f, 0.06f, 0.06f), Palette.Brass, false);

            // La puerta no se hornea en el NavMesh: la "talla" un obstáculo móvil,
            // así la abuela no puede pasar con la puerta cerrada pero sí cuando se abre.
            NavMeshModifier ignore = hinge.gameObject.AddComponent<NavMeshModifier>();
            ignore.ignoreFromBuild = true;
            NavMeshObstacle obstacle = leaf.AddComponent<NavMeshObstacle>();
            obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.size = Vector3.one;
            obstacle.center = Vector3.zero;
            obstacle.carving = true;
            obstacle.carveOnlyStationary = false;

            Door door = hinge.gameObject.AddComponent<Door>();
            new Props(door).Ref("hinge", hinge).Float("openAngle", -100f).Float("openDuration", 1.2f).Apply();
            refs.MausoleumDoor = door;

            // Candado en la fachada, a la derecha de la puerta.
            GameObject lockObject = Build.Prim(PrimitiveType.Cube, "Candado", m, new Vector3(1.25f, 1.2f, -3.06f), new Vector3(0.25f, 0.32f, 0.12f), Palette.Brass);
            CombinationLock combinationLock = lockObject.AddComponent<CombinationLock>();
            new Props(combinationLock).Ref("door", door).Apply();
            refs.Lock = combinationLock;
        }

        /// <summary>Caseta del guarda (donde aparece la abuela). Bloque cerrado, solo decorado.</summary>
        private static void BuildHut(Transform parent, LevelRefs refs)
        {
            Transform h = Build.Empty("CasetaGuarda", parent, Layout.HutCenter);
            Build.Prim(PrimitiveType.Cube, "Cuerpo", h, new Vector3(0f, 1.5f, 0f), new Vector3(6f, 3f, 5f), Palette.Wood);
            GameObject roof = Build.Prim(PrimitiveType.Cube, "Tejado", h, new Vector3(0f, 3.15f, 0f), new Vector3(6.8f, 0.25f, 5.8f), Palette.Roof);
            MarkNotWalkable(roof);
            Build.Prim(PrimitiveType.Cube, "Cumbrera", h, new Vector3(0f, 3.45f, 0f), new Vector3(6.8f, 0.4f, 0.5f), Palette.Roof, false);
            Build.Prim(PrimitiveType.Cube, "Puerta", h, new Vector3(0f, 1.05f, -2.53f), new Vector3(1.1f, 2.1f, 0.05f), Palette.DarkWood, false);
            Build.Prim(PrimitiveType.Cube, "Ventana1", h, new Vector3(1.8f, 1.8f, -2.53f), new Vector3(0.8f, 0.6f, 0.05f), Palette.Window, false);
            Build.Prim(PrimitiveType.Cube, "Ventana2", h, new Vector3(-1.8f, 1.8f, -2.53f), new Vector3(0.8f, 0.6f, 0.05f), Palette.Window, false);
            Build.Prim(PrimitiveType.Cube, "Farol", h, new Vector3(0f, 2.55f, -2.65f), new Vector3(0.22f, 0.3f, 0.22f), Palette.Lantern, false);
            refs.HutLight = Build.PointLight("LuzCaseta", h, new Vector3(0f, 2.5f, -3.2f), new Color(1f, 0.65f, 0.35f), 4f, 8f);
        }

        /// <summary>Tractor abandonado (final 2). Un solo collider en la raíz.</summary>
        private static void BuildTractor(Transform parent)
        {
            GameObject tractor = new GameObject("Tractor");
            tractor.transform.SetParent(parent, false);
            tractor.transform.localPosition = Layout.TractorPosition;
            Transform t = tractor.transform;

            Build.Prim(PrimitiveType.Cube, "Chasis", t, new Vector3(0f, 0.9f, 0f), new Vector3(1.2f, 0.6f, 2.6f), Palette.TractorPaint);
            Build.Prim(PrimitiveType.Cube, "Capo", t, new Vector3(0f, 1.4f, 0.6f), new Vector3(0.9f, 0.6f, 1.2f), Palette.TractorPaint);
            Build.Prim(PrimitiveType.Cube, "Asiento", t, new Vector3(0f, 1.35f, -0.7f), new Vector3(0.6f, 0.15f, 0.5f), Palette.Tire);
            Build.Prim(PrimitiveType.Cube, "Respaldo", t, new Vector3(0f, 1.65f, -0.95f), new Vector3(0.6f, 0.6f, 0.1f), Palette.Tire);
            Build.Prim(PrimitiveType.Cylinder, "Columna", t, new Vector3(0f, 1.6f, -0.2f), new Vector3(0.05f, 0.3f, 0.05f), Palette.Metal, true, new Vector3(-30f, 0f, 0f));
            Build.Prim(PrimitiveType.Cylinder, "Volante", t, new Vector3(0f, 1.88f, -0.35f), new Vector3(0.4f, 0.02f, 0.4f), Palette.Metal, true, new Vector3(-30f, 0f, 0f));
            Build.Prim(PrimitiveType.Cylinder, "Escape", t, new Vector3(0.35f, 2f, 0.9f), new Vector3(0.08f, 0.4f, 0.08f), Palette.Rust);
            for (int side = -1; side <= 1; side += 2)
            {
                Build.Prim(PrimitiveType.Cylinder, "RuedaTrasera", t, new Vector3(0.85f * side, 0.7f, -0.7f), new Vector3(1.4f, 0.15f, 1.4f), Palette.Tire, true, new Vector3(0f, 0f, 90f));
                Build.Prim(PrimitiveType.Cylinder, "RuedaDelantera", t, new Vector3(0.6f * side, 0.4f, 1f), new Vector3(0.8f, 0.12f, 0.8f), Palette.Tire, true, new Vector3(0f, 0f, 90f));
            }

            Build.StripChildColliders(tractor);
            BoxCollider body = tractor.AddComponent<BoxCollider>();
            body.size = new Vector3(2.2f, 2.2f, 3f);
            body.center = new Vector3(0f, 1.1f, 0f);
            MarkNotWalkable(tractor);

            Tractor component = tractor.AddComponent<Tractor>();
            new Props(component).Float("engineNoiseRadius", 40f).Apply();
        }

        /// <summary>
        /// Lápidas en filas. Usa una semilla fija: si se vuelve a construir la escena,
        /// todas quedan igual. Las lápidas del post-it son lisas y rectas.
        /// </summary>
        private static void BuildGraves(Transform parent, LevelRefs refs)
        {
            Transform graves = Build.Empty("Lapidas", parent, Vector3.zero);
            System.Random random = new System.Random(20261130);

            List<Vector2> positions = new List<Vector2>();
            foreach (float z in Layout.GraveRows) foreach (float x in Layout.GraveCols) positions.Add(new Vector2(x, z));
            foreach (float z in Layout.NorthRows) foreach (float x in Layout.NorthCols) positions.Add(new Vector2(x, z));

            for (int i = 0; i < positions.Count; i++)
            {
                Vector2 p = positions[i];
                bool forPostIt = System.Array.IndexOf(Layout.PostItGraves, p) >= 0;
                int variant = forPostIt ? 0 : random.Next(0, 4);
                float tiltX = forPostIt ? 0f : (float)(random.NextDouble() * 10.0 - 5.0);
                float tiltZ = forPostIt ? 0f : (float)(random.NextDouble() * 8.0 - 4.0);
                float yaw = forPostIt ? 0f : (float)(random.NextDouble() * 8.0 - 4.0);

                Transform grave = Build.Empty("Lapida_" + i, graves, new Vector3(p.x, 0f, p.y), yaw);

                GameObject source = Theme != null ? SceneTheme.Pick(Theme.lapidas, random) : null;
                if (source != null && PlaceGraveModel(source, grave, yaw, forPostIt, i, refs)) continue;

                Build.Prim(PrimitiveType.Cube, "Base", grave, new Vector3(0f, 0.05f, 0f), new Vector3(1f, 0.1f, 0.5f), Palette.DarkStone);
                Transform pivot = Build.Empty("Pivote", grave, new Vector3(0f, 0.1f, 0f));
                pivot.localRotation = Quaternion.Euler(tiltX, 0f, tiltZ);

                switch (variant)
                {
                    case 0: // lisa
                        Build.Prim(PrimitiveType.Cube, "Losa", pivot, new Vector3(0f, 0.55f, 0f), new Vector3(0.8f, 1.1f, 0.2f), Palette.Stone);
                        break;
                    case 1: // redondeada
                        Build.Prim(PrimitiveType.Cube, "Losa", pivot, new Vector3(0f, 0.45f, 0f), new Vector3(0.8f, 0.9f, 0.2f), Palette.Stone);
                        Build.Prim(PrimitiveType.Cylinder, "Arco", pivot, new Vector3(0f, 0.9f, 0f), new Vector3(0.8f, 0.1f, 0.8f), Palette.Stone, false, new Vector3(90f, 0f, 0f));
                        break;
                    case 2: // cruz
                        Build.Prim(PrimitiveType.Cube, "Palo", pivot, new Vector3(0f, 0.65f, 0f), new Vector3(0.18f, 1.3f, 0.18f), Palette.Stone);
                        Build.Prim(PrimitiveType.Cube, "Brazo", pivot, new Vector3(0f, 0.95f, 0f), new Vector3(0.7f, 0.16f, 0.16f), Palette.Stone);
                        break;
                    default: // rota
                        Build.Prim(PrimitiveType.Cube, "Losa", pivot, new Vector3(0f, 0.28f, 0f), new Vector3(0.8f, 0.55f, 0.2f), Palette.DarkStone, true, new Vector3(0f, 0f, 8f));
                        break;
                }

                if (forPostIt)
                {
                    // Cara sur de la losa (grosor 0,2 m) con el post-it mirando hacia el pasillo.
                    refs.PostItPoints.Add(Build.Empty("PostIt_Lapida_" + i, refs.PostItContainer, new Vector3(p.x, 0.75f, p.y - 0.11f), 180f));
                }
            }
        }

        /// <summary>
        /// Lápida del tema: se escala a la altura elegida, se limita su planta a 1,3 × 0,9 m
        /// (para no tapar pasillos ni puntos de objetos) y lleva un BoxCollider con su tamaño.
        /// </summary>
        private static bool PlaceGraveModel(GameObject source, Transform grave, float yaw, bool forPostIt, int index, LevelRefs refs)
        {
            GameObject model = Build.PlaceModel(source, "Modelo", grave, grave.position, yaw + Theme.giroModelos, Theme.alturaLapida);
            if (model == null) return false;
            Build.FitFootprint(model, grave.position, 1.3f, 0.9f);

            Bounds bounds;
            Build.TryGetBounds(model, out bounds);
            BoxCollider box = grave.gameObject.AddComponent<BoxCollider>();
            box.center = grave.InverseTransformPoint(bounds.center);
            box.size = new Vector3(Mathf.Max(bounds.size.x, 0.2f), Mathf.Max(bounds.size.y, 0.2f), Mathf.Max(bounds.size.z, 0.15f));

            if (forPostIt)
            {
                // Cara sur del modelo (las lápidas del post-it no se giran).
                Vector3 point = new Vector3(grave.position.x, bounds.min.y + bounds.size.y * 0.55f, bounds.min.z - 0.012f);
                refs.PostItPoints.Add(Build.Empty("PostIt_Lapida_" + index, refs.PostItContainer, point, 180f));
            }
            return true;
        }

        private static void BuildHidingSpots(Transform parent)
        {
            Transform spots = Build.Empty("Escondites", parent, Vector3.zero);
            for (int i = 0; i < Layout.Tombs.Length; i++)
            {
                BuildTomb(spots, "TumbaAbierta_" + (i + 1), Layout.Tombs[i], 0f);
            }
            BuildTomb(spots, "TumbaCripta", Layout.CryptTomb, Layout.CryptTombYaw);
        }

        /// <summary>
        /// Sarcófago hueco (base, 4 paredes y la tapa corrida). El jugador se mete dentro:
        /// HidePoint queda bajo tierra para que la cámara (a 1,6 m) acabe a medio metro, dentro de la caja.
        /// </summary>
        private static void BuildTomb(Transform parent, string name, Vector3 position, float yaw)
        {
            Transform tomb = Build.Empty(name, parent, position, yaw);
            Build.Prim(PrimitiveType.Cube, "Fondo", tomb, new Vector3(0f, 0.05f, 0f), new Vector3(2.3f, 0.1f, 1f), Palette.DarkStone);
            Build.Prim(PrimitiveType.Cube, "ParedSur", tomb, new Vector3(0f, 0.45f, -0.45f), new Vector3(2.3f, 0.9f, 0.1f), Palette.Stone);
            Build.Prim(PrimitiveType.Cube, "ParedNorte", tomb, new Vector3(0f, 0.45f, 0.45f), new Vector3(2.3f, 0.9f, 0.1f), Palette.Stone);
            Build.Prim(PrimitiveType.Cube, "ParedOeste", tomb, new Vector3(-1.1f, 0.45f, 0f), new Vector3(0.1f, 0.9f, 0.8f), Palette.Stone);
            Build.Prim(PrimitiveType.Cube, "ParedEste", tomb, new Vector3(1.1f, 0.45f, 0f), new Vector3(0.1f, 0.9f, 0.8f), Palette.Stone);
            Build.Prim(PrimitiveType.Cube, "TapaCorrida", tomb, new Vector3(0.7f, 0.98f, 0f), new Vector3(2.4f, 0.12f, 1.1f), Palette.Stone, true, new Vector3(0f, 0f, -6f));

            Transform hidePoint = Build.Empty("PuntoEscondido", tomb, new Vector3(-0.6f, -1.1f, 0f), 180f);
            Transform exitPoint = Build.Empty("PuntoSalida", tomb, new Vector3(0f, 0.05f, -1.3f), 180f);
            Transform inspectPoint = Build.Empty("PuntoRevision", tomb, new Vector3(0f, 0f, -1.5f));

            HidingSpot spot = tomb.gameObject.AddComponent<HidingSpot>();
            new Props(spot).Ref("hidePoint", hidePoint).Ref("exitPoint", exitPoint).Ref("inspectPoint", inspectPoint).Apply();
        }

        private static void BuildTrees(Transform parent)
        {
            Transform trees = Build.Empty("Arboles", parent, Vector3.zero);
            System.Random random = new System.Random(7);
            for (int i = 0; i < Layout.Trees.Length; i++)
            {
                BuildTree(trees, "ArbolSeco_" + (i + 1), Layout.Trees[i], random, true);
            }
        }

        /// <summary>Árbol del tema (con un collider en el tronco) o árbol seco hecho con cilindros.</summary>
        private static void BuildTree(Transform parent, string name, Vector3 position, System.Random random, bool withCollider)
        {
            Transform tree = Build.Empty(name, parent, position, random.Next(0, 360));

            GameObject source = Theme != null ? SceneTheme.Pick(Theme.arboles, random) : null;
            if (source != null)
            {
                float targetHeight = Theme.alturaArbol * (0.85f + 0.3f * (float)random.NextDouble());
                GameObject model = Build.PlaceModel(source, "Modelo", tree, position, tree.eulerAngles.y + Theme.giroModelos, targetHeight);
                if (model != null)
                {
                    if (withCollider)
                    {
                        CapsuleCollider trunk = tree.gameObject.AddComponent<CapsuleCollider>();
                        trunk.radius = 0.35f;
                        trunk.height = targetHeight;
                        trunk.center = new Vector3(0f, targetHeight * 0.5f, 0f);
                    }
                    return;
                }
            }

            float height = 3.6f + (float)random.NextDouble() * 1.6f;
            Build.Prim(PrimitiveType.Cylinder, "Tronco", tree, new Vector3(0f, height * 0.5f, 0f), new Vector3(0.35f, height * 0.5f, 0.35f), Palette.Bark, withCollider);
            for (int b = 0; b < 4; b++)
            {
                float y = height * (0.6f + 0.1f * b);
                float tilt = 35f + random.Next(0, 25);
                Vector3 euler = new Vector3(0f, b * 90f + random.Next(-20, 20), tilt);
                // La rama sale del tronco hacia fuera: se desplaza a lo largo de su propio eje.
                Vector3 offset = Quaternion.Euler(euler) * Vector3.up * 0.75f;
                Build.Prim(PrimitiveType.Cylinder, "Rama", tree, new Vector3(0f, y, 0f) + offset, new Vector3(0.1f, 0.8f, 0.1f), Palette.Bark, false, euler);
            }
        }

        private static void InvisibleWall(Transform parent, string name, Vector3 position, Vector3 size)
        {
            GameObject wall = Build.Prim(PrimitiveType.Cube, name, parent, position, size, Palette.Wall);
            wall.GetComponent<Renderer>().enabled = false;
        }

        /// <summary>
        /// Tramo de verja entre a y b: con el modelo del tema repetido, o con murete de piedra,
        /// postes y barrotes de hierro hechos con cubos.
        /// </summary>
        private static void FenceSegment(Transform parent, Vector3 a, Vector3 b)
        {
            Vector3 delta = b - a;
            float length = delta.magnitude;
            Vector3 direction = delta / length;
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

            if (Theme != null && Theme.valla != null && ThemeFence(parent, a, direction, length, yaw)) return;

            Transform segment = Build.Empty("TramoVerja", parent, (a + b) * 0.5f, yaw);
            Build.Prim(PrimitiveType.Cube, "Murete", segment, new Vector3(0f, 0.35f, 0f), new Vector3(0.6f, 0.7f, length), Palette.Wall, false);
            Build.Prim(PrimitiveType.Cube, "Albardilla", segment, new Vector3(0f, 0.74f, 0f), new Vector3(0.7f, 0.08f, length), Palette.Stone, false);
            Build.Prim(PrimitiveType.Cube, "BarraBaja", segment, new Vector3(0f, 1.0f, 0f), new Vector3(0.05f, 0.05f, length), Palette.Metal, false);
            Build.Prim(PrimitiveType.Cube, "BarraAlta", segment, new Vector3(0f, 2.55f, 0f), new Vector3(0.05f, 0.05f, length), Palette.Metal, false);

            int posts = Mathf.Max(2, Mathf.RoundToInt(length / 3f) + 1);
            for (int i = 0; i < posts; i++)
            {
                float z = -length * 0.5f + length * i / (posts - 1);
                Build.Prim(PrimitiveType.Cube, "Poste", segment, new Vector3(0f, 1.5f, z), new Vector3(0.22f, 3f, 0.22f), Palette.Wall, false);
            }
            int bars = Mathf.FloorToInt(length / 0.35f);
            for (int i = 0; i < bars; i++)
            {
                float z = -length * 0.5f + 0.175f + i * 0.35f;
                Build.Prim(PrimitiveType.Cube, "Barrote", segment, new Vector3(0f, 1.75f, z), new Vector3(0.035f, 2.05f, 0.035f), Palette.Metal, false);
                Build.Prim(PrimitiveType.Cube, "Punta", segment, new Vector3(0f, 2.82f, z), new Vector3(0.05f, 0.05f, 0.05f), Palette.Metal, false, new Vector3(45f, 0f, 0f));
            }
        }

        /// <summary>Repite el modelo de valla del tema a lo largo del tramo, girándolo según su lado largo.</summary>
        private static bool ThemeFence(Transform parent, Vector3 start, Vector3 direction, float length, float yaw)
        {
            // Se mide una copia para saber cuánto ocupa un tramo y hacia qué eje es largo.
            GameObject probe = Build.PlaceModel(Theme.valla, "Medida", null, Vector3.zero, 0f, Theme.alturaValla);
            if (probe == null) return false;
            Bounds bounds;
            Build.TryGetBounds(probe, out bounds);
            Object.DestroyImmediate(probe);

            bool longAlongX = bounds.size.x >= bounds.size.z;
            float piece = Mathf.Max(0.3f, longAlongX ? bounds.size.x : bounds.size.z);
            float extraYaw = longAlongX ? -90f : 0f;

            Transform segment = Build.Empty("TramoVallaTema", parent, Vector3.zero);
            int count = Mathf.CeilToInt(length / piece);
            for (int i = 0; i < count; i++)
            {
                Vector3 position = start + direction * Mathf.Min(length - piece * 0.5f, piece * (i + 0.5f));
                Build.PlaceModel(Theme.valla, "Valla_" + (i + 1), segment, position, yaw + extraYaw + Theme.giroModelos, Theme.alturaValla);
            }
            return true;
        }

        private static void BuildLampPosts(Transform parent, LevelRefs refs)
        {
            Transform lamps = Build.Empty("Farolas", parent, Vector3.zero);
            refs.LampLights.Add(LampPost(lamps, "FarolaVerja", new Vector3(-3.6f, 0f, -23.2f), 0f, new Color(0.7f, 0.8f, 1f), 5f, 10f));
            refs.LampLights.Add(LampPost(lamps, "FarolaCruce", new Vector3(2.6f, 0f, 2.6f), 180f, new Color(0.8f, 0.85f, 1f), 4f, 9f));
            refs.LampLights.Add(LampPost(lamps, "FarolaMausoleo", new Vector3(13.4f, 0f, 12.2f), 0f, new Color(1f, 0.7f, 0.4f), 4.5f, 9f));
        }

        private static Light LampPost(Transform parent, string name, Vector3 position, float yaw, Color color, float intensity, float range)
        {
            Transform lamp = Build.Empty(name, parent, position, yaw);
            Build.Prim(PrimitiveType.Cylinder, "Poste", lamp, new Vector3(0f, 1.6f, 0f), new Vector3(0.12f, 1.6f, 0.12f), Palette.Metal);
            Build.Prim(PrimitiveType.Cube, "Brazo", lamp, new Vector3(0.3f, 3.1f, 0f), new Vector3(0.6f, 0.06f, 0.06f), Palette.Metal, false);
            Build.Prim(PrimitiveType.Cube, "Farol", lamp, new Vector3(0.55f, 2.9f, 0f), new Vector3(0.25f, 0.35f, 0.25f), Palette.Lantern, false);
            return Build.PointLight("Luz", lamp, new Vector3(0.55f, 2.7f, 0f), color, intensity, range);
        }

        /// <summary>Tejados y techo del tractor: la abuela no debe "ver" suelo ahí arriba.</summary>
        private static void MarkNotWalkable(GameObject go)
        {
            NavMeshModifier modifier = go.AddComponent<NavMeshModifier>();
            modifier.overrideArea = true;
            modifier.area = NotWalkableArea;
        }
    }
}
