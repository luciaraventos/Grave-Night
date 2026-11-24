using UnityEngine;

namespace GraveNight.Weapons
{
    /// <summary>
    /// Datos de diseño de un arma (ScriptableObject).
    /// Se ajustan desde el Inspector sin tocar código: un asset por arma.
    /// </summary>
    [CreateAssetMenu(menuName = "Grave Night/Weapon Data", fileName = "NewWeaponData")]
    public class WeaponData : ScriptableObject
    {
        [Header("Identidad")]
        [SerializeField] private WeaponType type;
        [SerializeField] private string displayName = "Arma";
        [SerializeField] private Sprite icon;

        [Header("Uso")]
        [SerializeField, Min(1)] private int maxUses = 3;
        [SerializeField, Min(0f)] private float cooldown = 0.8f;
        [SerializeField] private bool discardWhenEmpty = true;

        [Header("Efecto")]
        [SerializeField, Min(0f)] private float stunDuration = 3f;
        [SerializeField, Min(0f)] private float range = 2f;

        [Header("Ruido")]
        [Tooltip("Radio del ruido al usar el arma (golpear, disparar).")]
        [SerializeField, Min(0f)] private float useNoiseRadius = 8f;
        [Tooltip("Radio del ruido cuando el proyectil impacta (urna rota, tacón).")]
        [SerializeField, Min(0f)] private float impactNoiseRadius = 0f;

        [Header("Proyectil (solo armas a distancia o arrojadizas)")]
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField, Min(0f)] private float projectileSpeed = 15f;
        [SerializeField, Min(0f)] private float throwArc = 0.15f;

        public WeaponType Type => type;
        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public int MaxUses => maxUses;
        public float Cooldown => cooldown;
        public bool DiscardWhenEmpty => discardWhenEmpty;
        public float StunDuration => stunDuration;
        public float Range => range;
        public float UseNoiseRadius => useNoiseRadius;
        public float ImpactNoiseRadius => impactNoiseRadius;
        public Projectile ProjectilePrefab => projectilePrefab;
        public float ProjectileSpeed => projectileSpeed;
        public float ThrowArc => throwArc;
    }
}
