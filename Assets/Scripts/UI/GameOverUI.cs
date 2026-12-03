using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : UIWindow
{
    [Header("GameOverUI")]
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _menuButton;

    [Header("Navigation Settings")]
    [SerializeField] private string _gameplaySceneName = "Gameplay";
    [SerializeField] private string _menuSceneName = "MenuScene";
    [SerializeField] private string _menuWindowId = "menuui";

    [Header("Animación")]
    [SerializeField] private float _fadeDuration = 0.3f;

    private bool _isLeaving;

    public override void Initialize()
    {
        base.Initialize();

        if (_restartButton != null) _restartButton.onClick.AddListener(OnRestartClicked);
        if (_menuButton != null) _menuButton.onClick.AddListener(OnMenuClicked);
    }

    public override void Show(bool instant = false)
    {
        _isLeaving = false;

        base.Show(instant);   // escala 0 → 1 con OutBack (UIWindow)

        if (CanvasGroup == null) return;

        CanvasGroup.DOKill();

        if (instant)
        {
            CanvasGroup.alpha = 1f;
        }
        else
        {
            CanvasGroup.alpha = 0f;
            CanvasGroup.DOFade(1f, _fadeDuration)
                .SetUpdate(true)          // funciona con timeScale = 0
                .SetLink(gameObject);     // se mata si el objeto se destruye
        }
    }

    public override void Hide(bool instant = false)
    {
        if (CanvasGroup != null)
        {
            CanvasGroup.DOKill();
            CanvasGroup.alpha = 1f;       // deja el alpha limpio para la próxima vez
        }

        base.Hide(instant);
    }

    private void OnRestartClicked()
    {
        if (_isLeaving) return;
        _isLeaving = true;

        Time.timeScale = 1f;
        Hide(true);
        SceneManager.LoadScene(_gameplaySceneName);
    }

    private void OnMenuClicked()
    {
        if (_isLeaving) return;
        _isLeaving = true;

        Time.timeScale = 1f;
        Hide(true);
        UIManager.Instance.ShowWindow(_menuWindowId);
        SceneManager.LoadScene(_menuSceneName);
    }
}