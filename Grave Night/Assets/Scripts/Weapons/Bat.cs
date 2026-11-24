using UnityEngine;

namespace GraveNight.Weapons
{
    /// <summary>Bate: cuerpo a cuerpo. Solo gasta un uso si golpea a algo aturdible.</summary>
    public class Bat : Weapon
    {
        private const float SwingRadius = 0.4f;

        public Bat(WeaponData data) : base(data) { }

        protected override bool PerformAttack(WeaponContext context)
        {
            RaycastHit hit;
            if (!Physics.SphereCast(context.Origin, SwingRadius, context.Direction, out hit, Data.Range,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                return false;
            }

            IStunnable target = hit.collider.GetComponentInParent<IStunnable>();
            if (target == null || target.IsStunned) return false;

            target.Stun(Data.StunDuration);
            return true;
        }
    }
}
