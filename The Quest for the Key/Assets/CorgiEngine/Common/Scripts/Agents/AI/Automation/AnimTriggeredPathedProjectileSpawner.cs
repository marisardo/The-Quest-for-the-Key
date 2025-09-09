using UnityEngine;
using System.Collections;
using MoreMountains.Tools;

namespace MoreMountains.CorgiEngine
{
    /// <summary>
    /// Spawns pathed projectiles according with anim events
    /// </summary>
    [AddComponentMenu("Corgi Engine/Character/AI/Automation/Anim Triggered Pathed Projectile Spawner")]
    public class AnimTriggeredPathedProjectileSpawner : CorgiMonoBehaviour
    {
        [MMInformation("A GameObject with this component will spawn projectiles at the specified fire rate.", MoreMountains.Tools.MMInformationAttribute.InformationType.Info, false)]
        /// the pathed projectile's destination
        [Tooltip("the pathed projectile's destination")]
        public Transform Destination;
        /// the projectiles to spawn
        [Tooltip("the projectiles to spawn")]
        public PathedProjectile Projectile;
        /// the speed of the projectiles
        [Tooltip("the speed of the projectiles")]
        public float Speed;
        /// the effect to instantiate at each spawn
        [Tooltip("the effect to instantiate at each spawn")]
        public GameObject SpawnEffect;


        /// <summary>
        /// Initialization
        /// </summary>
        protected virtual void Start()
        {

        }

        /// <summary>
        /// Every frame, we check if we need to instantiate a new projectile
        /// </summary>
        protected virtual void Update()
        {
            //PathedProjectile projectile = (PathedProjectile)Instantiate(Projectile, transform.position, transform.rotation);
            //projectile.Initialize(Destination, Speed);
        }

        public void animEventSpawn()
        {
            PathedProjectile projectile = (PathedProjectile)Instantiate(Projectile, transform.position, transform.rotation);
            projectile.Initialize(Destination, Speed);
        }

        /// <summary>
        /// Debug mode
        /// </summary>
        public virtual void OnDrawGizmos()
        {
            if (Destination == null)
                return;

            Gizmos.color = Color.gray;
            Gizmos.DrawLine(transform.position, Destination.position);
        }
    }
}