using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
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

    /// <summary>Monta al jugador (primera persona) y a la abuela (NavMeshAgent + sensores).</summary>
    internal static class CharacterBuilder
    {
        public const float EyeHeight = 1.6f;

        // ------------------------------------------------------------------ Jugador

        public static PlayerController BuildPlayer(GameAssets assets, Transform spawnPoint)
        {
            GameObject player = new GameObject("Jugador");
            player.tag = "Player";
            player.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.stepOffset = 0.35f;
            controller.skinWidth = 0.05f;
            controller.slopeLimit = 50f;

            // Jerarquía: Jugador → CameraRoot (altura de los ojos) → Main Camera → Linterna
            Transform cameraRoot = Build.Empty("CameraRoot", player.transform, new Vector3(0f, EyeHeight, 0f));
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(cameraRoot, false);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 70f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 90f;
            camera.clearFlags = CameraClearFlags.Skybox; // cielo nocturno; si no hay, se ve el color de fondo
            camera.backgroundColor = SceneBuilder.FogColor;
            cameraObject.AddComponent<AudioListener>();

            GameObject lightObject = new GameObject("Linterna");
            lightObject.transform.SetParent(cameraObject.transform, false);
            lightObject.transform.localPosition = new Vector3(0.18f, -0.15f, 0.1f);
            Light spot = lightObject.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.range = 25f;
            spot.spotAngle = 55f;
            spot.innerSpotAngle = 28f;
            spot.intensity = 18f;
            spot.color = new Color(1f, 0.95f, 0.85f);
            spot.shadows = LightShadows.Soft;
            Flashlight flashlight = lightObject.AddComponent<Flashlight>();
            new Props(flashlight).Ref("config", assets.PlayerConfig).Ref("spotLight", spot).Apply();

            Transform visibility = Build.Empty("PuntoVisible", player.transform, new Vector3(0f, 1.2f, 0f));

            // Componentes del jugador. Al añadir PlayerController, Unity añade solo
            // PlayerMovement, PlayerLook e Inventory (RequireComponent), y estos a su vez
            // el CharacterController (ya puesto) y el PlayerInputReader.
            PlayerInputReader reader = player.AddComponent<PlayerInputReader>();
            WireInput(reader, assets.Actions);

            PlayerMovement movement = player.AddComponent<PlayerMovement>();
            new Props(movement).Ref("config", assets.PlayerConfig).Ref("cameraRoot", cameraRoot).Apply();

            PlayerLook look = player.AddComponent<PlayerLook>();
            new Props(look).Ref("config", assets.PlayerConfig).Ref("cameraRoot", cameraRoot).Apply();

            player.AddComponent<Inventory>();

            PlayerInteractor interactor = player.AddComponent<PlayerInteractor>();
            new Props(interactor).Ref("config", assets.PlayerConfig).Ref("viewPoint", cameraObject.transform).Apply();

            ProjectileSpawner projectiles = player.AddComponent<ProjectileSpawner>();
            PlayerCombat combat = player.AddComponent<PlayerCombat>();
            new Props(combat).Ref("aimPoint", cameraObject.transform).Ref("projectileSpawner", projectiles).Apply();

            player.AddComponent<PlayerInputHandler>();

            PlayerController controllerFacade = player.AddComponent<PlayerController>();
            new Props(controllerFacade).Ref("spawnPoint", spawnPoint).Ref("visibilityPoint", visibility).Apply();
            return controllerFacade;
        }

        private static void WireInput(PlayerInputReader reader, Dictionary<string, InputActionReference> actions)
        {
            Props props = new Props(reader);
            string[,] map =
            {
                { "move", "Move" }, { "look", "Look" }, { "run", "Run" }, { "crouch", "Crouch" },
                { "interact", "Interact" }, { "attack", "Attack" }, { "flashlight", "Flashlight" },
                { "nextWeapon", "NextWeapon" }, { "previousWeapon", "PreviousWeapon" }, { "pause", "Pause" }
            };
            for (int i = 0; i < map.GetLength(0); i++)
            {
                InputActionReference reference;
                if (actions.TryGetValue(map[i, 1], out reference)) props.Ref(map[i, 0], reference);
                else SceneBuilderLog.Warn("Falta la acción de input '" + map[i, 1] + "'.", reader);
            }
            props.Apply();
        }

        // ------------------------------------------------------------------- Abuela

        public static PatrolRoute BuildPatrolRoute()
        {
            GameObject routeObject = new GameObject("RutaPatrulla");
            List<Transform> points = new List<Transform>();
            for (int i = 0; i < Layout.PatrolPoints.Length; i++)
            {
                points.Add(Build.Empty("Punto_" + (i + 1), routeObject.transform, Layout.PatrolPoints[i]));
            }
            PatrolRoute route = routeObject.AddComponent<PatrolRoute>();
            new Props(route).Refs("points", points).Apply();
            return route;
        }

        public static GrannyBrain BuildGranny(GameAssets assets, PlayerController target, PatrolRoute route, Transform spawnPoint)
        {
            GameObject granny = new GameObject("Abuela");
            granny.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
            Transform t = granny.transform;

            // Modelo con primitivas. Solo el cuerpo tiene collider (lo golpean el bate y los proyectiles).
            Build.Prim(PrimitiveType.Capsule, "Cuerpo", t, new Vector3(0f, 0.85f, 0f), new Vector3(0.7f, 0.85f, 0.7f), Palette.Dress);
            Build.Prim(PrimitiveType.Cylinder, "Falda", t, new Vector3(0f, 0.35f, 0f), new Vector3(0.85f, 0.35f, 0.85f), Palette.Dress, false);
            Build.Prim(PrimitiveType.Cube, "Chal", t, new Vector3(0f, 1.42f, 0f), new Vector3(0.8f, 0.32f, 0.5f), Palette.Shawl, false);
            Build.Prim(PrimitiveType.Sphere, "Cabeza", t, new Vector3(0f, 1.85f, 0f), new Vector3(0.36f, 0.38f, 0.36f), Palette.Skin, false);
            Build.Prim(PrimitiveType.Sphere, "Mono", t, new Vector3(0f, 1.98f, -0.13f), new Vector3(0.2f, 0.2f, 0.2f), Palette.Hair, false);
            Build.Prim(PrimitiveType.Sphere, "OjoIzq", t, new Vector3(-0.07f, 1.88f, 0.16f), new Vector3(0.05f, 0.05f, 0.05f), Palette.Eyes, false);
            Build.Prim(PrimitiveType.Sphere, "OjoDer", t, new Vector3(0.07f, 1.88f, 0.16f), new Vector3(0.05f, 0.05f, 0.05f), Palette.Eyes, false);
            Build.Prim(PrimitiveType.Cylinder, "BrazoIzq", t, new Vector3(-0.42f, 1.15f, 0.08f), new Vector3(0.12f, 0.32f, 0.12f), Palette.Shawl, false, new Vector3(-15f, 0f, 8f));
            Build.Prim(PrimitiveType.Cylinder, "BrazoDer", t, new Vector3(0.42f, 1.15f, 0.12f), new Vector3(0.12f, 0.32f, 0.12f), Palette.Shawl, false, new Vector3(-35f, 0f, -8f));

            // Farolillo en la mano: deja ver a la abuela a lo lejos (pista para el jugador).
            Build.Prim(PrimitiveType.Cube, "Farolillo", t, new Vector3(0.45f, 0.85f, 0.3f), new Vector3(0.15f, 0.22f, 0.15f), Palette.Lantern, false);
            Build.PointLight("LuzFarolillo", t, new Vector3(0.45f, 0.9f, 0.45f), new Color(1f, 0.55f, 0.25f), 3f, 6f);

            // Llave colgada de la cintura (se oculta al quitársela).
            GameObject keyVisual = Build.Prim(PrimitiveType.Cube, "LlaveAbuela", t, new Vector3(-0.36f, 0.95f, 0.15f), new Vector3(0.05f, 0.22f, 0.03f), Palette.Gold, false);

            Transform eyes = Build.Empty("Ojos", t, new Vector3(0f, 1.85f, 0.2f));

            NavMeshAgent agent = granny.AddComponent<NavMeshAgent>();
            agent.radius = 0.4f;
            agent.height = 2f;
            agent.speed = 1.8f;
            agent.angularSpeed = 360f;
            agent.acceleration = 12f;
            agent.stoppingDistance = 0.3f;
            agent.autoBraking = true;

            granny.AddComponent<GrannyMotor>(); // sin Animator: el campo es opcional

            VisionSensor vision = granny.AddComponent<VisionSensor>();
            new Props(vision).Ref("config", assets.GrannyConfig).Ref("eyes", eyes).Apply();

            HearingSensor hearing = granny.AddComponent<HearingSensor>();
            new Props(hearing).Ref("config", assets.GrannyConfig).Apply();

            GrannyBrain brain = granny.AddComponent<GrannyBrain>();
            new Props(brain)
                .Ref("config", assets.GrannyConfig)
                .Ref("targetComponent", target)
                .Ref("patrolRoute", route)
                .Ref("spawnPoint", spawnPoint)
                .Ref("vision", vision)
                .Ref("hearing", hearing)
                .Apply();

            GrannyKeyHolder keyHolder = granny.AddComponent<GrannyKeyHolder>();
            new Props(keyHolder).Ref("stunnableComponent", brain).Ref("keyVisual", keyVisual).Apply();

            return brain;
        }
    }
}
