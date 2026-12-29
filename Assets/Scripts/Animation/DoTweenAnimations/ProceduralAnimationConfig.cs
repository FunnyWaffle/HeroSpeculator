using System;
using UnityEngine;

namespace Assets.Scripts.Animation.DoTweenAnimations
{
    public class ProceduralAnimationConfig : MonoBehaviour
    {
        [SerializeField] private ProceduralAnimationBoneConfig[] _bones;

        public ProceduralAnimationBoneConfig[] BoneConfigs => _bones;

        private void Awake()
        {
            var keyCount = 0;

            foreach (var bone in _bones)
            {
                bone.Initialize();

                if (bone.HasKey)
                {
                    keyCount++;
                }

                if (keyCount > 1)
                    throw new Exception(
                                "There must be only one key in a sequence.");
            }
        }

        public float GetDuration()
        {
            var duration = 0f;

            foreach (var bone in _bones)
            {
                duration = Mathf.Max(
                    duration, bone.Duration);
            }

            return duration;
        }

        public float GetKeyTime()
        {
            var keyTime = 0f;

            foreach (var bone in _bones)
            {
                if (bone.HasKey)
                {
                    keyTime = bone.KeyTime;
                    break;
                }
            }

            return keyTime;
        }
    }
}
