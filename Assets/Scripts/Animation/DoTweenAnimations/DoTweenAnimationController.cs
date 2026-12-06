using DG.Tweening;
using System;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Animation.DoTweenAnimations
{
    [Serializable]
    public class DoTweenAnimationController : IAnimationController
    {
        [SerializeField] private ProceduralAnimationConfig _config;

        private Animator _animator;

        private Sequence _sequence;

        public void Initialize(Animator animator)
        {
            _animator = animator;
        }

        public void Update(float deltaTime)
        {
        }

        public void Play(float keyFrameTime)
        {
            if (_sequence != null
                && _sequence.IsPlaying())
                return;

            _sequence?.Kill();

            _sequence = DOTween.Sequence();

            _animator.enabled = false;

            var boneConfigs = _config.BoneCinfigs;

            for (int i = 0; i < boneConfigs.Length; i++)
            {
                var config = boneConfigs[i];
                var bone = config.Bone;

                SetRotation(keyFrameTime, bone, config);
                SetDisplacement(keyFrameTime, bone, config);
            }

            _sequence.AppendCallback(
                () => _animator.enabled = true);

            _sequence.SetUpdate(UpdateType.Late);
        }

        private void SetRotation(
            float keyFrameTime,
            Transform bone,
            ProceduralAnimationBoneConfig config)
        {
            if (!config.TryGetRotationSequence(
                out var rotationSequence))
                return;

            var innerSequence = DOTween.Sequence();

            var boneEulerAngles = bone.eulerAngles;
            var previousRotation = bone.rotation;

            for (int i = 0; i < rotationSequence.Length; i++)
            {
                var element = rotationSequence[i];

                var targetEuler =
                    boneEulerAngles + element.Value;
                var targetRotation = Quaternion.Euler(targetEuler);

                innerSequence.Append(
                    bone.DORotateQuaternion(
                        targetRotation,
                        element.Duration)
                    .OnStart(() =>
                        previousRotation = bone.rotation)
                    .OnUpdate(() =>
                    {
                        var compensation =
                        previousRotation
                        * Quaternion.Inverse(bone.rotation);

                        foreach (var child in
                        config
                        .BonesToCompensationRotation)
                        {
                            child.rotation =
                            compensation * child.rotation;
                        }

                        previousRotation = bone.rotation;
                    })
                    .SetEase(element.Ease));

                boneEulerAngles = targetEuler;
                previousRotation = targetRotation;
            }

            _sequence.Join(innerSequence);
        }

        private void SetDisplacement(
            float keyFrameTime,
            Transform bone,
            ProceduralAnimationBoneConfig config)
        {
            var hasFixationPoint = config.TryGetFixationPoint(
                 out var point,
                 out var offset);

            if (hasFixationPoint)
            {
                var tweener = DOVirtual.Float(
                    0f,
                    1f,
                    _config.TotalDuration,
                    t =>
                {
                    bone.position =
                    point.position
                    + offset;
                });

                AddDisplacementCompensation(
                    tweener,
                    bone,
                    config);

                _sequence.Join(tweener);
            }

            if (!config.TryGetDisplacementSequence(out _))
                return;

            if (hasFixationPoint)
                MoveFixationPoint(point, config);
            else
                MoveBone(bone, config);
        }

        private void MoveFixationPoint(
            Transform fixationPoint,
            ProceduralAnimationBoneConfig config)
        {
            var displacementSequence = config.DisplacementSequence;
            var sequenceLength = displacementSequence.Length;

            var innerSequence = DOTween.Sequence();

            var fixationPointPosition = fixationPoint.position;

            for (int i = 0; i < sequenceLength; i++)
            {
                var displacement = displacementSequence[i];

                var targetPositionOffset =
                    displacement.Value;

                if (targetPositionOffset != Vector3.zero)
                {
                    var targetMove =
                        fixationPointPosition
                        + targetPositionOffset;

                    innerSequence.Append(
                        fixationPoint.DOMove(
                        targetMove,
                        2f)
                        .SetEase(displacement.Ease));

                    fixationPointPosition = targetMove;
                }
                else
                    innerSequence.AppendInterval(2f);
            }

            _sequence.Join(innerSequence);
        }

        private void MoveBone(
            Transform bone,
            ProceduralAnimationBoneConfig config)
        {
            var innerSequence = DOTween.Sequence();

            var bonePosition = bone.position;

            var displacementSequence = config.DisplacementSequence;

            for (int i = 0; i < displacementSequence.Length; i++)
            {
                var displacement = displacementSequence[i];
                var targetPositionOffset =
                    displacement.Value;

                var targetMove =
                    bonePosition
                    + targetPositionOffset;

                var tweener = bone.DOMove(targetMove, 2f)
                    .SetEase(displacement.Ease);

                AddDisplacementCompensation(
                    tweener,
                    bone,
                    config);

                innerSequence.Append(tweener);

                bonePosition = targetMove;
            }

            _sequence.Join(innerSequence);
        }

        private void AddDisplacementCompensation<T>(
            T tweener,
            Transform bone,
            ProceduralAnimationBoneConfig config)
            where T : Tween
        {
            if (!config.TryGetDisplacementCompensationBones(
                out var bones))
                return;

            var previousPosition = bone.position;

            tweener
                .OnStart(() =>
                    previousPosition = bone.position)
                .OnUpdate(() =>
                    {
                        var position = bone.position;

                        var delta = position - previousPosition;

                        foreach (var child in bones)
                        {
                            if (child != null)
                                child.position -= delta;
                        }

                        previousPosition = position;
                    });
        }
    }
}
