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

        public float TotalDuration { get; private set; }

        public void Initialize()
        {
            var totalduration = 0f;

            if (_rotationSequence != null)
                foreach (var element in _rotationSequence)
                {
                    totalduration += element.Duration;
                }

            TotalDuration = totalduration;

            if (_displacementSequence != null)
                foreach (var element in _displacementSequence)
                {
                    totalduration += element.Duration;
                }

            TotalDuration = Mathf.Max(TotalDuration, totalduration);
        }
    }

    [Serializable]
    public class ProceduralAnimationSequenceElement
    {
        [SerializeField] private float _duration;
        [SerializeField] private Vector3 _value;
        [SerializeField] private Ease _ease;

        public float Duration => _duration;
        public Vector3 Value => _value;
        public Ease Ease => _ease;
    }
}
