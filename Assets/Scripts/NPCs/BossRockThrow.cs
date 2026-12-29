using Assets.Scripts.Animation;
using Assets.Scripts.Heroes.Control;
using Assets.Scripts.Projectiles;
using Assets.Scripts.SpawnZones;
using System;
using UnityEngine;

namespace Assets.Scripts.NPCs
{
    [Serializable]
    public class BossRockThrow : BossCombatMove
    {
        [SerializeField] private float _damage;
        [SerializeField] private float _pickUpRange;
        [SerializeField] private Transform _projectileSpawnPosition;
        [SerializeField] private RockSpawnZone _rockSpawnZone;
        [SerializeField] private AnimatorController _animatorController;

        private Transform _transform;
        private Collider _collider;

        private Rock _rock;

        public void Initialize(
            AnimationController animationController,
            Transform transform,
            Collider collider,
            BossTargetFinder targetFinder)
        {
            _animatorController.Initialize();
            Initialize(
                targetFinder,
                animationController,
                _animatorController);

            _transform = transform;
            _collider = collider;
        }

        protected override void OnUpdate()
        {
            if (Mover == null)
                return;

            if (IsReady
                && _rock == null
                && _rockSpawnZone.TryReserveClosestRock(
                    _transform.position,
                    out _rock))
            {
                _rock.Initialize(
                    _damage,
                    Allie.Boss,
                    _collider);

                Mover.TrySetTarget(_rock);
            }
        }

        protected override void OnPerform()
        {
            _rock.Take(_projectileSpawnPosition);

            Mover.SetRadius(3f);
        }

        protected override bool OnCanPerform() => CanPickupRock();

        protected override void OnPerformed(
            HeroController target)
        {
            var spawnPosition = _projectileSpawnPosition
                .transform.position;

            var direction = Vector3.Normalize(
                target.Position
                - spawnPosition);

            _rock.Throw(direction);
            _rock = null;

            Mover.SetRadius(1.5f);
            Mover.Stop();
        }

        private bool CanPickupRock()
        {
            if (_rock == null)
                return false;

            var axis = _rock.Position -
                _transform.position;

            var distance = Vector3.Magnitude(axis);
            var direction = Vector3.Normalize(axis);

            var pickRange =
                _rock.GetBoundaryDistance(direction)
                 + Mover.Radius
                 + _pickUpRange;

            return distance < pickRange;
        }
    }
}
