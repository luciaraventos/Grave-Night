using System;
using GraveNight.Noise;
using UnityEngine;

namespace GraveNight.Weapons
{
    /// <summary>Qué hace un proyectil al impactar.</summary>
    public struct ImpactSettings
    {
        public float StunDuration { get; private set; }
        public float NoiseRadius { get; private set; }

        public ImpactSettings(float stunDuration, float noiseRadius)
        {
            StunDuration = stunDuration;
            NoiseRadius = noiseRadius;
        }
    }

    /// <summary>
    /// Proyectil físico (flecha, urna, tacón). Al chocar aturde lo que
    /// implemente IStunnable y emite un ruido. Después vuelve a su pool.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float lifetimeAfterImpact = 3f;
        [SerializeField, Min(0.1f)] private float maxLifetime = 10f;

        private Rigidbody body;
        private Collider[] ownColliders;
        private ImpactSettings impact;
        private Action<Projectile> releaseToPool;
        private Transform owner;
        private bool hasHit;
        private float timeLeft;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            ownColliders = GetComponentsInChildren<Collider>();
        }

        /// <summary>Lo llama el ProjectileSpawner para saber cómo devolverlo al pool.</summary>
        public void SetReleaseAction(Action<Projectile> release)
        {
            releaseToPool = release;
        }

        public void Launch(Vector3 velocity, ImpactSettings settings, Transform launcher)
        {
            impact = settings;
            owner = launcher;
            hasHit = false;
            timeLeft = maxLifetime;
            IgnoreOwnerCollisions(true);
            body.isKinematic = false;
            body.linearVelocity = velocity;
            body.angularVelocity = Vector3.zero;
        }

        private void Update()
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f) Release();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (hasHit) return;
            hasHit = true;
            timeLeft = lifetimeAfterImpact;

            IStunnable stunnable = collision.collider.GetComponentInParent<IStunnable>();
            if (stunnable != null && impact.StunDuration > 0f && !stunnable.IsStunned)
            {
                stunnable.Stun(impact.StunDuration);
            }

            NoiseSystem.Emit(transform.position, impact.NoiseRadius, NoiseSource.Impact);
        }

        private void Release()
        {
            IgnoreOwnerCollisions(false);
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            if (releaseToPool != null) releaseToPool(this);
            else Destroy(gameObject);
        }

        private void IgnoreOwnerCollisions(bool ignore)
        {
            if (owner == null) return;
            Collider[] ownerColliders = owner.GetComponentsInChildren<Collider>();
            for (int i = 0; i < ownColliders.Length; i++)
            {
                for (int j = 0; j < ownerColliders.Length; j++)
                {
                    Physics.IgnoreCollision(ownColliders[i], ownerColliders[j], ignore);
                }
            }
        }
    }
}
