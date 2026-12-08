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
            var foundKey = false;

            var totalduration = 0f;

            if (_rotationSequence != null)
                foreach (var element in _rotationSequence)
                {
                    totalduration += element.Duration;

                    if (element.IsKey)
                    {
                        if (foundKey)
                            throw new Exception(
                                "There must be only one key in a sequence.");

                        foundKey = element.IsKey;
                    }
                }

            TotalDuration = totalduration;

            if (_displacementSequence != null)
                foreach (var element in _displacementSequence)
                {
                    totalduration += element.Duration;

                    if (element.IsKey)
                    {
                        if (foundKey)
                            throw new Exception(
                                "There must be only one key in a sequence.");

                        foundKey = element.IsKey;
                    }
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
        [SerializeField] private bool _isKey;

        public float Duration => _duration;
        public Vector3 Value => _value;
        public Ease Ease => _ease;
        public bool IsKey => _isKey;
    }
}
