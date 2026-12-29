using DG.Tweening;
using System;
using UnityEngine;

namespace Assets.Scripts.Animation.DoTweenAnimations
{
    [CreateAssetMenu(fileName = nameof(ProceduralAnimationBoneConfigData),
        menuName = "Config/" + nameof(ProceduralAnimationBoneConfigData))]
    public class ProceduralAnimationBoneConfigData : ScriptableObject
    {
        [SerializeField] private ProceduralAnimationSequenceElement[] _rotationSequence;
        [SerializeField] private ProceduralAnimationSequenceElement[] _displacementSequence;

        public ProceduralAnimationSequenceElement[] RotationSequence
            => _rotationSequence;
        public ProceduralAnimationSequenceElement[] DisplacementSequence
            => _displacementSequence;

        public float Duration { get; private set; }
        public float KeyTime { get; private set; }
        public bool HasKey { get; private set; }

        public void Initialize()
        {
            var foundKey = false;

            ProcessSequence(
                RotationSequence,
                ref foundKey,
                out var duration);

            Duration = duration;

            ProcessSequence(
                DisplacementSequence,
                ref foundKey,
                out duration);

            HasKey = foundKey;

            Duration = Mathf.Max(Duration, duration);
        }

        private void ProcessSequence(
            ProceduralAnimationSequenceElement[] sequence,
            ref bool foundKey,
            out float duration)
        {
            duration = 0f;

            if (sequence == null)
                return;

            foreach (var element in sequence)
            {
                duration += element.Duration;

                if (element.IsKey)
                {
                    KeyTime = duration;

                    if (foundKey)
                        throw new Exception(
                            "There must be only one key in a sequence.");

                    foundKey = element.IsKey;
                }
            }
        }
    }

    [Serializable]
    public class ProceduralAnimationSequenceElement : IAnimationElement
    {
        [SerializeField] private float _duration;
        [SerializeField] private Vector3 _value;
        [SerializeField] private Ease _ease;
        [SerializeField] private bool _isKey;

        public Vector3 Value => _value;
        public Ease Ease => _ease;
        public bool IsKey => _isKey;
        public float KeyPoint => _duration;
        public float Duration => _duration;
    }
}
