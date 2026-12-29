namespace Assets.Scripts.Animation
{
    public class AnimationInfo
    {
        public AnimationInfo(
            float totalDuration,
            float keyTime)
        {
            TotalDuration = totalDuration;
            KeyTime = keyTime;
        }

        public float NormalizedTime { get; private set; }
        public float Speed { get; private set; }
        public float SpeedMultiplier { get; private set; }
        public float Length { get; private set; }
        public float PlayerSpeed { get; private set; }
        public float TotalDuration { get; }
        public float KeyTime { get; }

        public void SetActualInfo(
            float normalizedTime,
            float speed,
            float speedMultiplier,
            float length,
            float playerSpeed)
        {

            NormalizedTime = normalizedTime;
            Speed = speed;
            SpeedMultiplier = speedMultiplier;
            Length = length;
            PlayerSpeed = playerSpeed;
        }
    }
}
