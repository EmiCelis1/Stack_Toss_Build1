using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StackTossUI
{
    public class SplashScreen : MonoBehaviour
    {
        [SerializeField] private string menuSceneName = "MenuScene";

        private Image _myLogo;
        private bool _loadFinished;
        private bool _logoEnded;
        private bool _sceneLoading;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.Locked;
            _myLogo = GetComponent<Image>(); // O GetComponentInChildren<Image>() según donde tengas el script
            _loadFinished = false;
            _logoEnded = false;
            _sceneLoading = false;
            _myLogo.color = new Color(_myLogo.color.r, _myLogo.color.g, _myLogo.color.b, 0f);
        }

        private void Start()
        {
#if UNITY_EDITOR
            PlayerPrefs.DeleteAll();
#endif
            // Carga inicial de opciones
            _loadFinished = true;
        }

        private void Update()
        {
            if (_loadFinished && _logoEnded && !_sceneLoading)
            {
                _sceneLoading = true;
                SplashIntroTransition.PlayIntroFromSplash = true;
                SceneManager.LoadScene(menuSceneName);
            }
        }

        public void EndAnimationLogo()
        {
            _logoEnded = true;
        }
    }
}