using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.NPCs
{
    public class BossMover : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent _agent;
        [SerializeField] private Animator _animator;

        private readonly int _forwardSpeedHash = Animator.StringToHash("Forward Speed");

        private IMoveTarget _target;
        private Vector3 _targetLastPosition;

        private bool _disabled = false;

        public float Radius => _agent.radius;
        public Vector3 Velocity => _agent.velocity;

        private void Update()
        {
            if (_disabled ||
                _target == null)
                return;

            var position = _target.Position;

            if (Vector3.Distance(
                _targetLastPosition, position) > 0.1f)
            {
                SetDestination(position);
            }

            _animator.SetFloat(_forwardSpeedHash,
                Velocity.magnitude);
        }

        public bool TrySetTarget(
            IMoveTarget moveTarget)
        {
            if (_disabled)
                return false;

            _target = moveTarget;

            return true;
        }

        public void SetRadius(float units)
        {
            _agent.radius = units;
        }

        public void Stop()
        {
            _target = null;

            _agent.isStopped = true;
            _agent.ResetPath();
        }

        public Vector3 PositionUnderFeet()
        {
            Physics.Raycast(
                _agent.nextPosition,
                Vector3.down,
                out var hit,
                _agent.height,
                ~LayerMask.GetMask("HitBox"),
                QueryTriggerInteraction.Ignore);

            return hit.point;
        }

        public void Disable()
        {
            _disabled = true;
        }

        private void SetDestination(Vector3 position)
        {
            _targetLastPosition = position;

            var direction = Vector3.Normalize(
                transform.position - position);

            _agent.SetDestination(
                position
                + direction
                * (_target.GetBoundaryDistance(direction)
                + _agent.radius + 0.2f));
        }
    }

    public interface IMoveTarget
    {
        public Vector3 Position { get; }
        public float GetBoundaryDistance(Vector3 direction);
    }
}
