using UnityEngine;

namespace Assets.Scripts.Animation
{
    [CreateAssetMenu(fileName = nameof(AnimationConfig), menuName = "Config/" + nameof(AnimationConfig))]
    public class AnimationConfig : ScriptableObject, IAnimationElement
    {
        [SerializeField] private AnimationClip _clip;
        [SerializeField] private string _speedMultiplier;
        [SerializeField] private float _keyPoint;
        [SerializeField] private bool _isKey;

        public int SpeedMultiplierHash { get; private set; }
        public float Duration => _clip.length;
        public float KeyPoint => _keyPoint;
        public bool IsKey => _isKey;

        public void Initialize()
        {
            SpeedMultiplierHash = Animator.StringToHash(_speedMultiplier);
        }
    }
}
