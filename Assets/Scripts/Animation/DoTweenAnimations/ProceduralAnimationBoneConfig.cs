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
        public ProceduralAnimationSequenceElement[] DisplacementSequence
            => _data.DisplacementSequence;
        public Vector3 InitialRotation { get; private set; }
        public Transform[] BonesToCompensationRotation
            => _bonesToCompensationRotation;
        public float TotalDuration => _data.TotalDuration;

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

        private bool ValidateCollection<T>(T[] collection)
        {
            return collection != null
                && collection.Length > 0;
        }
    }
}
