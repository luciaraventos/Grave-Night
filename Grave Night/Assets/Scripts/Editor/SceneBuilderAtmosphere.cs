using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GraveNight.EditorTools
{
    using GraveNight.Level;

    /// <summary>
    /// Ambiente de terror: cielo nocturno, postprocesado de URP (viñeta, grano, colores fríos,
    /// brillo en las luces), niebla baja con partículas y luces que parpadean.
    /// Todo con componentes estándar de Unity/URP: ningún shader propio.
    /// </summary>
    internal static class Atmosphere
    {
        public static readonly Color MistColor = new Color(0.55f, 0.6f, 0.68f, 0.09f);

        // ------------------------------------------------------------------ Cielo

        /// <summary>Cielo procedural de Unity muy oscuro; la "luna" es el disco de la luz direccional.</summary>
        public static void SetupSky()
        {
            string path = SceneBuilder.MaterialsFolder + "/CieloNoche.mat";
            Material sky = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (sky == null)
            {
                Shader shader = Shader.Find("Skybox/Procedural");
                if (shader == null) return;
                sky = new Material(shader);
                SetIfExists(sky, "_SunDisk", 1f);
                SetIfExists(sky, "_SunSize", 0.035f);
                SetIfExists(sky, "_SunSizeConvergence", 8f);
                SetIfExists(sky, "_AtmosphereThickness", 0.35f);
                SetIfExists(sky, "_Exposure", 0.2f);
                if (sky.HasProperty("_SkyTint")) sky.SetColor("_SkyTint", new Color(0.12f, 0.14f, 0.24f));
                if (sky.HasProperty("_GroundColor")) sky.SetColor("_GroundColor", new Color(0.02f, 0.02f, 0.03f));
                AssetDatabase.CreateAsset(sky, path);
            }
            RenderSettings.skybox = sky;
        }

        private static void SetIfExists(Material material, string property, float value)
        {
            if (material.HasProperty(property)) material.SetFloat(property, value);
        }

        // ----------------------------------------------------------- Postprocesado

        public static void BuildPostProcessing(Camera camera)
        {
            string path = SceneBuilder.ConfigFolder + "/PostprocesadoNoche.asset";
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);

                Vignette vignette = profile.Add<Vignette>(true);
                vignette.intensity.Override(0.45f);
                vignette.smoothness.Override(0.5f);
                vignette.color.Override(Color.black);

                FilmGrain grain = profile.Add<FilmGrain>(true);
                grain.type.Override(FilmGrainLookup.Medium3);
                grain.intensity.Override(0.35f);

                ColorAdjustments colors = profile.Add<ColorAdjustments>(true);
                colors.postExposure.Override(0.3f);
                colors.contrast.Override(18f);
                colors.saturation.Override(-35f);
                colors.colorFilter.Override(new Color(0.85f, 0.92f, 1f));

                Bloom bloom = profile.Add<Bloom>(true);
                bloom.threshold.Override(0.9f);
                bloom.intensity.Override(0.7f);
                bloom.scatter.Override(0.65f);

                Tonemapping tonemapping = profile.Add<Tonemapping>(true);
                tonemapping.mode.Override(TonemappingMode.ACES);

                // Los efectos se guardan como sub-assets del perfil.
                for (int i = 0; i < profile.components.Count; i++) AssetDatabase.AddObjectToAsset(profile.components[i], profile);
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
            }

            GameObject volumeObject = new GameObject("Postprocesado");
            Volume volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1f;
            volume.sharedProfile = profile;

            UniversalAdditionalCameraData cameraData = camera.GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing = true;
        }

        // ------------------------------------------------------------ Niebla baja

        /// <summary>Velos de niebla a ras de suelo que se desplazan despacio por el cementerio.</summary>
        public static void BuildGroundMist()
        {
            GameObject mist = new GameObject("NieblaBaja");
            mist.transform.position = new Vector3(0f, 0.6f, 0f);
            ParticleSystem particles = mist.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = particles.main;
            main.duration = 10f;
            main.loop = true;
            main.prewarm = true;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(14f, 22f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.35f);
            main.startSize = new ParticleSystem.MinMaxCurve(4f, 8f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = MistColor;
            main.maxParticles = 300;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 16f;

            // Caja que cubre el recinto; las partículas salen hacia +X (viento suave del oeste).
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(56f, 0.8f, 56f);
            shape.rotation = new Vector3(0f, 90f, 0f);

            ParticleSystem.ColorOverLifetimeModule fade = particles.colorOverLifetime;
            fade.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
            fade.color = new ParticleSystem.MinMaxGradient(gradient);

            ParticleSystem.RotationOverLifetimeModule spin = particles.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);

            ParticleSystemRenderer renderer = mist.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = MistMaterial();
            renderer.maxParticleSize = 3f;
            renderer.sortMode = ParticleSystemSortMode.Distance;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        /// <summary>Material transparente de partículas de URP con la textura suave por defecto de Unity.</summary>
        private static Material MistMaterial()
        {
            string path = SceneBuilder.MaterialsFolder + "/Niebla.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
            Material material = new Material(shader);
            Texture2D soft = AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd");
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", soft);
            if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", soft);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);

            // Superficie transparente con mezcla alfa normal (lo mismo que elegirlo en el Inspector).
            SetIfExists(material, "_Surface", 1f);
            SetIfExists(material, "_Blend", 0f);
            SetIfExists(material, "_SrcBlend", (float)BlendMode.SrcAlpha);
            SetIfExists(material, "_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            SetIfExists(material, "_SrcBlendAlpha", (float)BlendMode.One);
            SetIfExists(material, "_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            SetIfExists(material, "_ZWrite", 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;

            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        // ------------------------------------------------------------- Parpadeo

        public static void AddFlicker(Light light, float amount, float speed, float blackoutChance)
        {
            if (light == null) return;
            LightFlicker flicker = light.gameObject.AddComponent<LightFlicker>();
            new Props(flicker)
                .Float("flickerAmount", amount)
                .Float("speed", speed)
                .Float("blackoutChance", blackoutChance)
                .Apply();
        }
    }
}
