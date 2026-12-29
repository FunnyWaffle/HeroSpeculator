using DG.Tweening;
using System;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Animation.DoTweenAnimations
{
    [Serializable]
    public class DoTweenAnimationPlayerController : AnimationPlayer
    {
        [SerializeField] private ProceduralAnimationConfig _config;

        private Sequence _sequence;

        private float _beforespeedMultiplier;
        private float _afterSpeedMultiplier;

        public override void Play(
            float beforeKeyPointSpeedMultiplier,
            float afterKeyPointSpeedMultiplier)
        {
            if (_sequence != null
                && _sequence.IsPlaying())
                return;

            _beforespeedMultiplier = beforeKeyPointSpeedMultiplier;
            _afterSpeedMultiplier = afterKeyPointSpeedMultiplier;

            _sequence?.Kill();

            _sequence = DOTween.Sequence();

            Animator.enabled = false;

            var boneConfigs = _config.BoneConfigs;

            for (int i = 0; i < boneConfigs.Length; i++)
            {
                var config = boneConfigs[i];
                var bone = config.Bone;

                if (config.TryGetRotationSequence(out var rotSeq))
                {
                    BuildSequence(
                        rotSeq,
                        bone.eulerAngles,
                        beforeKeyPointSpeedMultiplier,
                        afterKeyPointSpeedMultiplier,
                        (toOffset, dur, ease) =>
                        CreateRotationTween(bone, config, toOffset, dur, ease));
                }

                if (config.TryGetDisplacementSequence(out var dispSeq))
                {
                    BuildSequence(
                        dispSeq,
                        bone.position,
                        beforeKeyPointSpeedMultiplier,
                        afterKeyPointSpeedMultiplier,
                        (toOffset, dur, ease) =>
                        CreateDisplacementTween(bone, config, toOffset, dur, ease));
                }
            }

            _sequence.OnComplete(
                () =>
                {
                    Animator.enabled = true;
                    _sequence = null;
                    Complete();
                });

            _sequence.SetUpdate(UpdateType.Late);
        }

        public override void Stop()
        {
            throw new NotImplementedException();
        }

        protected override AnimationInfo CreateAnimationInfo()
        {
            return new AnimationInfo(
                _config.GetDuration(),
                _config.GetKeyTime());
        }

        protected override void FillAnimationInfo(AnimationInfo animationInfo)
        {
            if (_sequence == null)
                return;

            var normalizedTime = _sequence.ElapsedPercentage();

            var elapsed = _sequence.Elapsed();
            var scaledKeyTime = _config.GetKeyTime() / _beforespeedMultiplier;

            var speedMultiplier = elapsed < scaledKeyTime
                ? _beforespeedMultiplier
                : _afterSpeedMultiplier;

            animationInfo.SetActualInfo(
                normalizedTime,
                1f,
                speedMultiplier,
                _sequence.Duration(),
                1f);
        }

        private void BuildSequence(
            ProceduralAnimationSequenceElement[] elements,
            Vector3 startValue,
            float beforeSpeed,
            float afterSpeed,
            Func<Vector3, float, Ease, Tween> createTween)
        {
            if (elements == null || elements.Length == 0)
                return;

            var innerSequence = DOTween.Sequence();
            var keyTime = _config.GetKeyTime();
            var currentStartValue = startValue;
            var elapsedTime = 0f;

            for (int i = 0; i < elements.Length; i++)
            {
                var element = elements[i];
                var targetValue = currentStartValue + element.Value;
                var stepDuration = element.Duration;
                var nextElapsedTime = elapsedTime + stepDuration;

                if (elapsedTime < keyTime
                    && nextElapsedTime > keyTime)
                {
                    var beforeDuration = keyTime - elapsedTime;
                    var afterDuration = nextElapsedTime - keyTime;

                    var t = Mathf.Clamp01(
                        beforeDuration / stepDuration);

                    var easedT = DOVirtual.EasedValue(
                        0f, 1f, t, element.Ease);

                    var midValue = Vector3.LerpUnclamped(
                        currentStartValue, targetValue, easedT);

                    innerSequence.Append(
                        createTween(
                        midValue,
                        beforeDuration / beforeSpeed,
                        element.Ease));

                    innerSequence.Append(
                        createTween(
                        targetValue,
                        afterDuration / afterSpeed,
                        element.Ease));
                }
                else
                {
                    var speed = nextElapsedTime
                        <= keyTime
                        ? beforeSpeed
                        : afterSpeed;

                    innerSequence.Append(
                        createTween(
                        targetValue,
                        stepDuration / speed,
                        element.Ease));
                }

                currentStartValue = targetValue;
                elapsedTime = nextElapsedTime;
            }

            _sequence.Join(innerSequence);
        }

        private Tween CreateRotationTween(
            Transform bone,
            ProceduralAnimationBoneConfig config,
            Vector3 targetRotation,
            float duration,
            Ease ease)
        {
            var rotation = Quaternion.Euler(targetRotation);
            var previousRotation = bone.rotation;

            return bone.DORotateQuaternion(
                rotation,
                duration)
            .OnStart(() =>
                previousRotation = bone.rotation)
            .OnUpdate(() =>
            {
                if (!config.TryGetRotationCompensationBones(
                    out var bones))
                    return;

                var compensation =
                previousRotation
                * Quaternion.Inverse(bone.rotation);

                foreach (var child in bones)
                {
                    child.rotation =
                    compensation * child.rotation;
                }

                previousRotation = bone.rotation;
            })
            .SetEase(ease);
        }

        private Tween CreateDisplacementTween(
            Transform bone,
            ProceduralAnimationBoneConfig config,
            Vector3 targetDisplacement,
            float duration,
            Ease ease)
        {
            var previousPosition = bone.position;

            return bone.DOMove(
                targetDisplacement,
                duration)
                .OnStart(() =>
                    previousPosition = bone.position)
                .OnUpdate(() =>
                {
                    if (!config.TryGetDisplacementCompensationBones(
                        out var bones))
                        return;

                    var position = bone.position;

                    var delta = position - previousPosition;

                    foreach (var child in bones)
                    {
                        if (child != null)
                            child.position -= delta;
                    }

                    previousPosition = position;
                })
                .SetEase(ease);
        }
    }
}
