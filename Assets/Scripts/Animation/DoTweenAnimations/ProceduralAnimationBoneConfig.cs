using System;
using UnityEngine;

namespace Assets.Scripts.Animation.DoTweenAnimations
{
    [Serializable]
    public class ProceduralAnimationBoneConfig
    {
        [SerializeField] private Transform _bone;
        [SerializeField] private ProceduralAnimationBoneConfigData _data;
        [SerializeField] private Transform[] _bonesToCompensationDisplacement;
        [SerializeField] private Transform[] _bonesToCompensationRotation;

        public Transform Bone => _bone;

        public Vector3 InitialRotation { get; private set; }
        public float Duration => _data.Duration;
        public float KeyTime => _data.KeyTime;
        public bool HasKey => _data.HasKey;

        public void Initialize()
        {
            _data.Initialize();

            InitialRotation = _bone.eulerAngles;
        }

        public bool TryGetRotationSequence(
            out ProceduralAnimationSequenceElement[] sequence)
        {
            sequence = _data.RotationSequence;
            return ValidateCollection(sequence);
        }

        public bool TryGetDisplacementSequence(
            out ProceduralAnimationSequenceElement[] sequence)
        {
            sequence = _data.DisplacementSequence;
            return ValidateCollection(sequence);
        }

        public bool TryGetDisplacementCompensationBones(
            out Transform[] bones)
        {
            bones = _bonesToCompensationDisplacement;
            return ValidateCollection(bones);
        }

        public bool TryGetRotationCompensationBones(
            out Transform[] bones)
        {
            bones = _bonesToCompensationRotation;
            return ValidateCollection(bones);
        }

        private bool ValidateCollection<T>(T[] collection)
        {
            return collection != null
                && collection.Length > 0;
        }
    }
}
