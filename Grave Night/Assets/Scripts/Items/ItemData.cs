using UnityEngine;

namespace GraveNight.Items
{
    /// <summary>Datos de un objeto recogible (nombre, icono, descripción).</summary>
    [CreateAssetMenu(menuName = "Grave Night/Item Data", fileName = "NewItemData")]
    public class ItemData : ScriptableObject
    {
        [SerializeField] private string displayName = "Objeto";
        [SerializeField] private Sprite icon;
        [SerializeField, TextArea] private string description;

        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public string Description => description;
    }
}
