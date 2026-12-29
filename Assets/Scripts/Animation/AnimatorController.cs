using System;
using UnityEngine;

namespace Assets.Scripts.Animation
{
    [Serializable]
    public class AnimatorController : AnimationPlayer
    {
        [SerializeField] private string _parameterName;
        [SerializeField] private AnimationConfig[] _clips;
        [SerializeField] private AnimationEventListener _animationEventListener;

        private int _parameterHash;
        private AnimationConfig _keyConfig;

        private float _afterSpeed;

        public override void Play(
            float beforeKeyPointSpeedMultiplier,
            float afterKeyPointSpeedMultiplier)
        {
            _afterSpeed = afterKeyPointSpeedMultiplier;

            ApplySpeedMultipliers(
                beforeKeyPointSpeedMultiplier,
                afterKeyPointSpeedMultiplier);

            Animator.ResetTrigger(_parameterHash);
            Animator.SetTrigger(_parameterHash);

            _animationEventListener.EventPerformed += OnKeyPointReached;
            _animationEventListener.AnimationCompleted += OnAnimationCompleted;
        }

        public override void Stop()
        {
            throw new System.NotImplementedException();
        }

        protected override void OnInitialize()
        {
            _parameterHash = Animator.StringToHash(_parameterName);
            int keyCount = 0;

            foreach (var config in _clips)
            {
                config.Initialize();
                if (config.IsKey)
                {
                    keyCount++;
                    _keyConfig = config;
                }
            }

            if (keyCount != 1)
            {
                Debug.LogError(
                    $"Expected exactly one key clip. Found: {keyCount}");
            }
        }

        protected override AnimationInfo CreateAnimationInfo()
        {
            var totalDuration = 0f;
            var keyTime = 0f;

            foreach (var clip in _clips)
            {
                totalDuration += clip.Duration;

                if (clip.IsKey)
                {
                    keyTime = clip.KeyPoint;
                }
            }

            return new AnimationInfo(totalDuration, keyTime);
        }

        protected override void FillAnimationInfo(AnimationInfo animationInfo)
        {
            var state = Animator.GetCurrentAnimatorStateInfo(1);

            animationInfo.SetActualInfo(
                state.normalizedTime,
                state.speed,
                state.speedMultiplier,
                state.length,
                Animator.speed);
        }

        private void OnKeyPointReached()
        {
            _animationEventListener.EventPerformed -= OnKeyPointReached;

            Animator.SetFloat(
                _keyConfig.SpeedMultiplierHash,
                _afterSpeed);
        }

        private void ApplySpeedMultipliers(
            float beforeKeyPointSpeedMultiplier,
            float afterKeyPointSpeedMultiplier)
        {
            bool keyFound = false;

            foreach (var clip in _clips)
            {
                if (clip.IsKey)
                {
                    keyFound = true;

                    Animator.SetFloat(
                        clip.SpeedMultiplierHash,
                        beforeKeyPointSpeedMultiplier);
                }
                else
                {
                    Animator.SetFloat(
                        clip.SpeedMultiplierHash,
                        keyFound
                        ? afterKeyPointSpeedMultiplier
                        : beforeKeyPointSpeedMultiplier);
                }
            }
        }

        private void OnAnimationCompleted()
        {
            _animationEventListener.AnimationCompleted -= OnAnimationCompleted;

            Complete();
        }
    }
}
