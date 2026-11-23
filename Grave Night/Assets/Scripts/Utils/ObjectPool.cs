using System.Collections.Generic;
using UnityEngine;

namespace GraveNight.Utils
{
    /// <summary>
    /// Patrón Object Pool genérico: reutiliza instancias de un prefab
    /// en lugar de crearlas y destruirlas (flechas y objetos lanzados).
    /// </summary>
    public class ObjectPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Transform parent;
        private readonly Stack<T> available = new Stack<T>();

        public int CountInactive => available.Count;

        public ObjectPool(T prefab, int prewarm, Transform parent)
        {
            this.prefab = prefab;
            this.parent = parent;
            for (int i = 0; i < prewarm; i++)
            {
                available.Push(CreateInstance());
            }
        }

        public T Get(Vector3 position, Quaternion rotation)
        {
            T item = available.Count > 0 ? available.Pop() : CreateInstance();
            item.transform.SetPositionAndRotation(position, rotation);
            item.gameObject.SetActive(true);
            return item;
        }

        public void Release(T item)
        {
            if (item == null) return;
            item.gameObject.SetActive(false);
            available.Push(item);
        }

        private T CreateInstance()
        {
            T item = Object.Instantiate(prefab, parent);
            item.gameObject.SetActive(false);
            return item;
        }
    }
}
