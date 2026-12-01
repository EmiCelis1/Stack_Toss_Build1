using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUI : UIWindow
{
    [Header("Menu Buttons")]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _shopButton;
    [SerializeField] private Button _rankButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _exitButton;

    [Header("Navigation Settings")]
    [SerializeField] private string _gameplaySceneName = "Gameplay";
    [SerializeField] private string _shopWindowId = "shopui";
    [SerializeField] private string _rankWindowId = "rankui";
    [SerializeField] private string _settingsWindowId = "settingsui";
    [SerializeField] private string _exitPopupWindowId = "popupui";

    public override void Initialize()
    {
        base.Initialize();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        _playButton.onClick.AddListener(OnPlayClicked);
        _shopButton.onClick.AddListener(() => UIManager.Instance.ShowWindow(_shopWindowId));
        _rankButton.onClick.AddListener(() => UIManager.Instance.ShowWindow(_rankWindowId));
        _settingsButton.onClick.AddListener(() => UIManager.Instance.ShowWindow(_settingsWindowId));
        _exitButton.onClick.AddListener(() => UIManager.Instance.ShowWindow(_exitPopupWindowId));
    }

    private void OnPlayClicked()
    {
        // Ocultamos MenuUI al instante antes de cambiar de escena porque UIManager persiste con DontDestroyOnLoad
        Hide(true);
        SceneManager.LoadScene(_gameplaySceneName);
    }
}