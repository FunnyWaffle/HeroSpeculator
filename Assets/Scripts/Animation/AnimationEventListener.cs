using System;
using UnityEngine;

namespace Assets.Scripts.Animation
{
    public class AnimationEventListener : MonoBehaviour
    {
        public event Action EventPerformed;
        public event Action AnimationCompleted;

        public void OnEventPerformed()
        {
            EventPerformed?.Invoke();
        }

        public void OnAnimationCompleted()
        {
            AnimationCompleted?.Invoke();
        }
    }
}
