using Assets.Scripts.Animation;
using Assets.Scripts.Animation.DoTweenAnimations;
using Assets.Scripts.Heroes.Control;
using Assets.Scripts.Projectiles;
using Assets.Scripts.SpawnZones;
using System;
using UnityEngine;

namespace Assets.Scripts.NPCs
{
    [Serializable]
    public class BossStamp : BossCombatMove
    {
        [SerializeField] private float _damage;
        [SerializeField] private float _radius;
        [SerializeField] private Transform _stampSource;
        [SerializeField] private SafeZoneSpawnZone _safeZoneSpawnZone;
        [SerializeField] private DoTweenAnimationPlayerController _animationPlayer;
        [SerializeField] private ParticleSystem _effect;

        private readonly Collider[] _hits = new Collider[15];
        private int _mask;

        public override bool IsPerformedInPlace => true;

        public void Initialize(
            AnimationController animationController,
            BossTargetFinder bossTargetFinder)
        {
            _animationPlayer.Initialize();
            _mask = LayerMask.GetMask("HitBox");
            Initialize(
                bossTargetFinder,
                animationController,
                _animationPlayer);
        }

        protected override bool OnCanPerform()
        {
            return true;
        }

        protected override void OnPerformed(HeroController target)
        {
            var hitCount = Physics.OverlapSphereNonAlloc(
                _stampSource.position,
                _radius,
                _hits,
                _mask);

            _effect.Play();

            if (hitCount <= 0)
                return;

            for (int i = 0; i < hitCount; i++)
            {
                var hit = _hits[i];

                var hitBox = hit.GetComponent<HitBox>();

                if (hitBox.Allie != Allie.Hero)
                    continue;

                if (_safeZoneSpawnZone.IsSaved(hitBox))
                    continue;

                hitBox.TryTakeHit(_damage, Allie.Boss);
            }
        }

        protected override void OnMoverAcquired()
        {
            Mover.Stop();
        }
    }
}
