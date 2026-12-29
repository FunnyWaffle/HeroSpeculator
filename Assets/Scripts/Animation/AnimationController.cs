using Assets.Scripts.Timers;
using System;
using UnityEngine;

namespace Assets.Scripts.Animation
{
    [Serializable]
    public class AnimationController
    {
        private const float MinSpeedMultiplier = 0.1f;
        private const float MinDuration = 0.01f;

        [SerializeField] private Animator _animator;

        private readonly Timer _timer = new(0f);

        private AnimationPlayer _currentAnimationPlayer;

        private float _beforeSpeed;
        private float _afterSpeed;

        public void Update(float deltaTime)
        {
            _timer?.Tick(deltaTime);
        }

        public void Play(
            AnimationPlayer animationPlayer,
            float keyFrameTime)
        {
            animationPlayer.SetAnimator(_animator);

            AnimationInfo currentAnimationStateInfo;

            if (_currentAnimationPlayer == null)
                currentAnimationStateInfo = new AnimationInfo(0f, 0f);
            else
                currentAnimationStateInfo = _currentAnimationPlayer.GetActualAnimationInfo();

            var animationError = GetRemainingAnimationTime(currentAnimationStateInfo);
            _currentAnimationPlayer = animationPlayer;

            var targetKeyTime = Mathf.Max(
                keyFrameTime - animationError,
                MinDuration);

            var targetAnimationStateInfo = _currentAnimationPlayer.GetActualAnimationInfo();

            var totalDuration = targetAnimationStateInfo.TotalDuration;

            var afterKeyDuration = totalDuration
                - targetAnimationStateInfo.KeyTime;
            var beforeKeyDuration = totalDuration - afterKeyDuration;

            CalculateSpeeds(
                targetKeyTime,
                beforeKeyDuration,
                afterKeyDuration);

            var actualBeforeDuration =
                beforeKeyDuration / _beforeSpeed;

            var actualAfterDuration =
                afterKeyDuration / _afterSpeed;

            var scaledTotalDuration =
                actualBeforeDuration + actualAfterDuration;

            _timer.Restart(scaledTotalDuration);

            _currentAnimationPlayer.Play(
                _beforeSpeed,
                _afterSpeed);
        }

        private float GetRemainingAnimationTime(AnimationInfo state)
        {
            var normalizedRemaining =
                Mathf.Max(0f, 1f - state.NormalizedTime);

            var effectiveSpeed =
                state.PlayerSpeed *
                state.Speed *
                state.SpeedMultiplier;

            if (effectiveSpeed <= 0f)
                return 0f;

            return state.Length *
                   normalizedRemaining /
                   effectiveSpeed;
        }

        private void CalculateSpeeds(
            float targetKeyTime,
            float beforeKeyDuration,
            float afterKeyDuration)
        {
            if (targetKeyTime <= 0f ||
                beforeKeyDuration <= 0f)
            {
                _beforeSpeed = MinSpeedMultiplier;
            }
            else
            {
                _beforeSpeed = Mathf.Max(
                    beforeKeyDuration / targetKeyTime,
                    MinSpeedMultiplier);
            }

            var afterTargetDuration =
                Mathf.Max(targetKeyTime * 0.5f, MinDuration);

            if (afterKeyDuration <= 0f)
            {
                _afterSpeed = MinSpeedMultiplier;
            }
            else
            {
                _afterSpeed = Mathf.Max(
                    afterKeyDuration / afterTargetDuration,
                    MinSpeedMultiplier);
            }
        }
    }
}
