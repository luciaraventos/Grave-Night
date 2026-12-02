using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GraveNight.EditorTools
{
    /// <summary>
    /// Asigna campos privados [SerializeField] de un componente o asset desde el Editor,
    /// igual que si se arrastraran en el Inspector. Si un campo no existe (por ejemplo,
    /// porque se ha renombrado en el código), avisa en la Consola en lugar de fallar.
    /// </summary>
    internal sealed class Props
    {
        private readonly Object target;
        private readonly SerializedObject serialized;

        public Props(Object target)
        {
            this.target = target;
            serialized = new SerializedObject(target);
        }

        private SerializedProperty Get(string field)
        {
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                SceneBuilderLog.Warn("No existe el campo '" + field + "' en " + target.GetType().Name +
                                     ". ¿Se ha renombrado en el código?", target);
            }
            return property;
        }

        public Props Ref(string field, Object value)
        {
            SerializedProperty p = Get(field);
            if (p == null) return this;
            p.objectReferenceValue = value;
            if (value != null && p.objectReferenceValue == null)
            {
                SceneBuilderLog.Warn("El campo '" + field + "' de " + target.GetType().Name + " no acepta " +
                                     value.GetType().FullName + " (tipos distintos).", target);
            }
            return this;
        }

        public Props Refs<T>(string field, IList<T> values) where T : Object
        {
            SerializedProperty p = Get(field);
            if (p == null) return this;
            p.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            return this;
        }

        public Props Float(string field, float value)
        {
            SerializedProperty p = Get(field);
            if (p != null) p.floatValue = value;
            return this;
        }

        public Props Int(string field, int value)
        {
            SerializedProperty p = Get(field);
            if (p != null) p.intValue = value;
            return this;
        }

        public Props Bool(string field, bool value)
        {
            SerializedProperty p = Get(field);
            if (p != null) p.boolValue = value;
            return this;
        }

        public Props Str(string field, string value)
        {
            SerializedProperty p = Get(field);
            if (p != null) p.stringValue = value;
            return this;
        }

        /// <summary>Asigna un enum por su posición en la declaración (p. ej. (int)WeaponType.Bow).</summary>
        public Props Enum(string field, int index)
        {
            SerializedProperty p = Get(field);
            if (p != null) p.enumValueIndex = index;
            return this;
        }

        /// <summary>Acceso directo a la propiedad (para arrays de clases serializables).</summary>
        public SerializedProperty Raw(string field)
        {
            return Get(field);
        }

        public void Apply()
        {
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Mensajes del constructor con un prefijo común y contador de avisos.</summary>
    internal static class SceneBuilderLog
    {
        public static int Warnings { get; private set; }

        public static void Reset() { Warnings = 0; }

        public static void Info(string message)
        {
            Debug.Log("[Grave Night] " + message);
        }

        public static void Warn(string message, Object context = null)
        {
            Warnings++;
            Debug.LogWarning("[Grave Night] " + message, context);
        }
    }

    /// <summary>Utilidades para crear carpetas, objetos y primitivas desde el Editor.</summary>
    internal static class Build
    {
        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            string leaf = Path.GetFileName(path);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }

        /// <summary>Objeto vacío (contenedor o punto) con posición y giro locales.</summary>
        public static Transform Empty(string name, Transform parent, Vector3 localPosition, float yaw = 0f)
        {
            GameObject go = new GameObject(name);
            Transform t = go.transform;
            if (parent != null) t.SetParent(parent, false);
            t.localPosition = localPosition;
            t.localRotation = Quaternion.Euler(0f, yaw, 0f);
            return t;
        }

        /// <summary>
        /// Primitiva de Unity (cubo, cilindro...) con material. Si keepCollider es false
        /// se le quita el collider: es solo decoración.
        /// </summary>
        public static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPosition,
            Vector3 localScale, Material material, bool keepCollider = true, Vector3 localEuler = default(Vector3))
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Transform t = go.transform;
            if (parent != null) t.SetParent(parent, false);
            t.localPosition = localPosition;
            t.localRotation = Quaternion.Euler(localEuler);
            t.localScale = localScale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null && material != null) renderer.sharedMaterial = material;

            if (!keepCollider)
            {
                Collider collider = go.GetComponent<Collider>();
                if (collider != null) Object.DestroyImmediate(collider);
            }
            return go;
        }

        public static Light PointLight(string name, Transform parent, Vector3 localPosition, Color color,
            float intensity, float range, bool shadows = false)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            Light light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            return light;
        }

        /// <summary>Quita todos los colliders de los hijos (se deja uno solo en la raíz).</summary>
        public static void StripChildColliders(GameObject root)
        {
            Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].gameObject != root) Object.DestroyImmediate(colliders[i]);
            }
        }

        /// <summary>
        /// Coloca una copia de un modelo de un paquete de assets: lo escala para que mida
        /// targetHeight metros de alto (si es mayor que 0), lo apoya en el suelo (y = posición)
        /// y le quita colliders y Rigidbody (la colisión la ponemos nosotros, con medidas conocidas).
        /// Devuelve null si el modelo no tiene nada visible.
        /// </summary>
        public static GameObject PlaceModel(GameObject source, string name, Transform parent, Vector3 position,
            float yaw, float targetHeight)
        {
            if (source == null) return null;
            GameObject copy = Object.Instantiate(source);
            copy.name = name;
            Transform t = copy.transform;
            if (parent != null) t.SetParent(parent, true);
            t.position = position;
            t.rotation = Quaternion.Euler(0f, yaw, 0f) * source.transform.rotation;

            Collider[] colliders = copy.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++) Object.DestroyImmediate(colliders[i]);
            Rigidbody[] bodies = copy.GetComponentsInChildren<Rigidbody>(true);
            for (int i = 0; i < bodies.Length; i++) Object.DestroyImmediate(bodies[i]);

            Bounds bounds;
            if (!TryGetBounds(copy, out bounds))
            {
                Object.DestroyImmediate(copy);
                return null;
            }
            if (targetHeight > 0f && bounds.size.y > 0.001f)
            {
                t.localScale = t.localScale * (targetHeight / bounds.size.y);
                TryGetBounds(copy, out bounds);
            }
            // Apoyar en el suelo y centrar en el punto pedido.
            t.position += new Vector3(position.x - bounds.center.x, position.y - bounds.min.y, position.z - bounds.center.z);
            return copy;
        }

        /// <summary>
        /// Si el modelo ocupa más de maxX × maxZ en planta, lo encoge (manteniendo proporciones)
        /// y lo vuelve a apoyar en el suelo centrado en anchor.
        /// </summary>
        public static void FitFootprint(GameObject model, Vector3 anchor, float maxX, float maxZ)
        {
            Bounds bounds;
            if (!TryGetBounds(model, out bounds)) return;
            float factor = 1f;
            if (bounds.size.x > maxX) factor = Mathf.Min(factor, maxX / bounds.size.x);
            if (bounds.size.z > maxZ) factor = Mathf.Min(factor, maxZ / bounds.size.z);
            if (factor >= 1f) return;

            Transform t = model.transform;
            t.localScale = t.localScale * factor;
            TryGetBounds(model, out bounds);
            t.position += new Vector3(anchor.x - bounds.center.x, anchor.y - bounds.min.y, anchor.z - bounds.center.z);
        }

        /// <summary>Caja que envuelve todo lo visible de un objeto (en coordenadas del mundo).</summary>
        public static bool TryGetBounds(GameObject root, out Bounds bounds)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
            bounds = new Bounds(root.transform.position, Vector3.zero);
            bool found = false;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] is ParticleSystemRenderer) continue;
                if (!found) { bounds = renderers[i].bounds; found = true; }
                else bounds.Encapsulate(renderers[i].bounds);
            }
            return found;
        }

        public static T LoadOrCreateAsset<T>(string path, System.Action<T> initialize) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            T asset = ScriptableObject.CreateInstance<T>();
            if (initialize != null) initialize(asset);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        /// <summary>
        /// Devuelve el componente T del prefab si ya existe y está bien (así se respetan los cambios
        /// que hayáis hecho). Si no existe, o se guardó con el script perdido ("Missing script"),
        /// lo construye de nuevo con la función dada y lo guarda.
        /// </summary>
        /// <summary>
        /// Busca en la raíz un componente que sea T o herede de T. Se recorren los componentes
        /// uno a uno porque GetComponent con una clase base abstracta (Pickup) puede devolver
        /// null en un prefab recién guardado aunque el componente esté.
        /// </summary>
        public static T FindComponent<T>(GameObject root) where T : Component
        {
            T direct = root.GetComponent<T>();
            if (direct != null) return direct;

            Component[] components = root.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                T match = components[i] as T;
                if (match != null) return match;
            }
            return null;
        }

        private static string DescribeComponents(GameObject root)
        {
            if (root == null) return "(prefab nulo)";
            Component[] components = root.GetComponents<Component>();
            string text = "";
            for (int i = 0; i < components.Length; i++)
            {
                if (i > 0) text += ", ";
                text += components[i] == null ? "Missing script" :
                    components[i].GetType().FullName + " [" + components[i].GetType().Assembly.GetName().Name + "]";
            }
            return text;
        }

        public static T LoadOrBuildPrefab<T>(string path, System.Func<GameObject> build) where T : Component
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                T found = FindComponent<T>(existing);
                if (found != null) return found;
                SceneBuilderLog.Info("El prefab " + path + " había perdido su script " + typeof(T).Name + ": se vuelve a crear.");
                AssetDatabase.DeleteAsset(path);
            }

            GameObject temp = build();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
            Object.DestroyImmediate(temp);

            // Se recarga el asset desde disco por si el objeto devuelto aún no está completo.
            if (prefab == null) prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            T component = prefab != null ? FindComponent<T>(prefab) : null;
            if (component == null)
            {
                throw new System.InvalidOperationException(
                    "El prefab " + path + " no tiene el script " + typeof(T).Name + " (" + typeof(T).Assembly.GetName().Name + "). " +
                    "Componentes que ve Unity: " + DescribeComponents(prefab) +
                    ". Cierra Unity, vuelve a abrirlo (sin darle a Play) y ejecuta otra vez el menú.");
            }
            return component;
        }
    }
}
