using UnityEngine;

namespace Assets.Scripts.Animation.DoTweenAnimations
{
    public class ProceduralAnimationConfig : MonoBehaviour
    {
        [SerializeField] private ProceduralAnimationBoneConfig[] _bones;

        public float TotalDuration { get; private set; }
        public ProceduralAnimationBoneConfig[] BoneCinfigs => _bones;

        private void Awake()
        {
            foreach (var bone in _bones)
            {
                bone.Initialize();
                TotalDuration = Mathf.Max(
                    TotalDuration, bone.TotalDuration);
            }
        }
    }
}
