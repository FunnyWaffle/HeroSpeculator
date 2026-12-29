using Assets.Scripts.Projectiles;
using UnityEngine;

namespace Assets.Scripts
{
    public class HitBox : MonoBehaviour
    {
        private IDamageable _damageable;

        public Allie Allie { get; private set; }

        public void Initialize(
            IDamageable damageable,
            Allie allie)
        {
            _damageable = damageable;
            Allie = allie;
        }

        public bool TryTakeHit(float damage, Allie allie)
        {
            if (Allie == allie)
                return false;

            _damageable.TakeDamage(damage);
            return true;
        }
    }
}
