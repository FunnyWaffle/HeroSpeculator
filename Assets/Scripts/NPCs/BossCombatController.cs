using Assets.Scripts.Animation;
using UnityEngine;

namespace Assets.Scripts.NPCs
{
    public class BossCombatController : MonoBehaviour
    {
        [SerializeField] private BossTargetFinder _targetFinder;
        [SerializeField] private Collider _collider;
        [SerializeField] private AnimationController _animationController;
        [SerializeField] private BossMover _bossMover;
        [SerializeField] private BossMeleeAttack _meleeAttack;
        [SerializeField] private BossRockThrow _rockThrow;
        [SerializeField] private BossStamp _stamp;

        private Health _health;

        private BossCombatMove _preparingMove;
        private BossCombatMove _activeMove;

        private bool _initialized;

        private void Awake()
        {
            _targetFinder.Initialize(transform);

            _meleeAttack.Initialize(
                _animationController,
                transform,
                _targetFinder);

            _rockThrow.Initialize(
                _animationController,
                transform,
                _collider,
                _targetFinder);

            _stamp.Initialize(
                _animationController,
                _targetFinder);
        }

        private void OnEnable()
        {
            _meleeAttack.Performed += OnActionPerformed;
            _rockThrow.Performed += OnActionPerformed;
            _stamp.Performed += OnActionPerformed;

            _meleeAttack.Completed += OnActionCompleted;
            _rockThrow.Completed += OnActionCompleted;
            _stamp.Completed += OnActionCompleted;
        }

        private void OnDisable()
        {
            _meleeAttack.Performed -= OnActionPerformed;
            _rockThrow.Performed -= OnActionPerformed;
            _stamp.Performed -= OnActionPerformed;

            _meleeAttack.Completed -= OnActionCompleted;
            _rockThrow.Completed -= OnActionCompleted;
            _stamp.Completed -= OnActionCompleted;
        }

        private void Update()
        {
            if (_health.Current <= 0)
                return;

            var deltaTime = Time.deltaTime;
            _meleeAttack.Update(deltaTime);
            _rockThrow.Update(deltaTime);
            _stamp.Update(deltaTime);
            _targetFinder.Invalidate();

            if (!_targetFinder.TryGetCurrent(out var heroTarget))
                return;

            if (_activeMove == null)
                _bossMover.TrySetTarget(heroTarget.Hero);

            if (_preparingMove != null)
                return;

            if (_rockThrow.CanPerform())
                StartMove(_rockThrow, heroTarget);
            else if (_stamp.CanPerform())
                StartMove(_stamp, heroTarget);
            else if (_meleeAttack.CanPerform())
                StartMove(_meleeAttack, heroTarget);
        }

        public void Initialize(Health health)
        {
            if (_initialized)
                return;

            _health = health;

            _initialized = true;
        }

        private void StartMove(BossCombatMove move, HeroTarget target)
        {
            move.Schedule(target);

            if (_activeMove == null)
            {
                move.Execute();
                _activeMove = move;
                _activeMove.AcquireMover(_bossMover);
            }

            _preparingMove = move;
        }

        private void OnActionPerformed()
        {
            _preparingMove = null;
        }

        private void OnActionCompleted()
        {
            _activeMove.ReleaseMover();

            if (_preparingMove == _activeMove
                || _preparingMove == null)
            {
                _activeMove = null;
            }
            else
            {
                _activeMove = _preparingMove;
                _activeMove.AcquireMover(_bossMover);
                _activeMove.Execute();
            }
        }
    }
}
