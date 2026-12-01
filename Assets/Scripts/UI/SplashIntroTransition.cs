using System;
using UnityEngine;

namespace StackTossUI
{
    public class SplashIntroTransition : MonoBehaviour
    {
        public static bool PlayIntroFromSplash { get; set; }
        public event Action OnFinished;

        private void Awake()
        {
            if (PlayIntroFromSplash)
            {
                PlayIntroFromSplash = false;
                gameObject.SetActive(true);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        // Llamado por el AnimationEvent al final del clip de apertura
        public void OnTransitionFinished()
        {
            OnFinished?.Invoke();
            OnFinished = null;
            gameObject.SetActive(false);
        }
    }
}