namespace Assets.Scripts.Animation
{
    public interface IAnimationController
    {
        public void Update(float deltaTime);
        public void Play(float keyFrameTime);
    }
}
