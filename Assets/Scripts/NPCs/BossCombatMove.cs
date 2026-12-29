using Assets.Scripts.Animation;
using Assets.Scripts.Heroes.Control;
using Assets.Scripts.Timers;
using System;
using UnityEngine;

namespace Assets.Scripts.NPCs
{
    [Serializable]
    public abstract class BossCombatMove
    {
        [SerializeField] private Timer _speed;
        [SerializeField] private Timer _cooldown;

        private BossTargetFinder _targetFinder;
        private AnimationController _animationController;
        private AnimationPlayer _animationPlayer;

        private HeroTarget _target;

        public virtual bool IsPerformedInPlace => false;

        protected bool IsReady => _cooldown.IsReady;

        protected BossMover Mover { get; private set; }

        public event Action Performed;
        public event Action Completed;

        public void Initialize(
            BossTargetFinder targetFinder,
            AnimationController animationController,
            AnimationPlayer animationPlayer)
        {
            _targetFinder = targetFinder;

            _animationController = animationController;
            _animationPlayer = animationPlayer;

            _speed.Expired += OnActionPerformed;
            _animationPlayer.Completed += AnimationCompleted;
        }

        public void Update(float deltaTime)
        {
            _cooldown.Tick(deltaTime);
            _speed.Tick(deltaTime);
            _animationController.Update(deltaTime);

            OnUpdate();
        }

        public bool CanPerform()
        {
            return _targetFinder.TryGetCurrent(out _target)
                && _cooldown.IsReady
                && OnCanPerform();
        }

        public void Schedule(HeroTarget target)
        {
            _target = target;
            _cooldown.Trigger();
            _speed.Trigger();
        }

        public void Execute()
        {
            _animationController.Play(
                _animationPlayer,
                _speed.RemainingTime);

            OnPerform();
        }

        public void AcquireMover(BossMover bossMover)
        {
            Mover = bossMover;
            OnMoverAcquired();
        }

        public void ReleaseMover()
        {
            Mover = null;
        }

        private void OnActionPerformed()
        {
            OnPerformed(_target.Hero);
            Performed?.Invoke();
        }

        private void AnimationCompleted()
        {
            Completed?.Invoke();
        }

        protected bool TryGetCurrentTarget(out HeroController target)
        {
            if (_targetFinder.TryGetCurrent(out var heroTarget))
            {
                target = heroTarget.Hero;
                return true;
            }

            target = null;
            return false;
        }

        protected HeroController GetSavedTarget()
        {
            return _target.Hero;
        }

        protected virtual void OnPerform() { }

        protected virtual void OnUpdate() { }
        protected virtual void OnMoverAcquired() { }

        protected abstract void OnPerformed(
            HeroController target);

        protected abstract bool OnCanPerform();
    }
}
