using UnityEngine;

namespace StackTossUI
{
    public class SplashIntroTransition : MonoBehaviour
    {
        public static bool PlayIntroFromSplash { get; set; }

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

        // Este método lo llamará el AnimationEvent al final del clip de apertura
        public void OnTransitionFinished()
        {
            gameObject.SetActive(false);
        }
    }
}