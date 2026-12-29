using System;
using UnityEngine;

namespace Assets.Scripts.Animation
{
    [Serializable]
    public abstract class AnimationPlayer
    {
        private Animator _animator;
        private AnimationInfo _animationInfo;

        protected Animator Animator => _animator;

        public event Action Completed;

        public void Initialize()
        {
            _animationInfo = CreateAnimationInfo();
            OnInitialize();
        }

        public void SetAnimator(Animator animator)
        {
            _animator = animator;
        }

        public AnimationInfo GetActualAnimationInfo()
        {
            FillAnimationInfo(_animationInfo);

            return _animationInfo;
        }

        public abstract void Play(
            float beforeKeyPointSpeedMultiplier,
            float afterKeyPointSpeedMultiplier);
        public abstract void Stop();

        protected void Complete()
        {
            Completed?.Invoke();
        }

        protected virtual void OnInitialize() { }

        protected abstract AnimationInfo CreateAnimationInfo();
        protected abstract void FillAnimationInfo(
            AnimationInfo animationInfo);
    }
}
