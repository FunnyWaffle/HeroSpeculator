namespace Assets.Scripts.Animation
{
    public interface IAnimationElement
    {
        public bool IsKey { get; }
        public float KeyPoint { get; }
        public float Duration { get; }
    }
}
