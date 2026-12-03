using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseUI : UIWindow
{
    [Header("Pause Buttons")]
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _menuButton;

    [Header("Navigation Settings")]
    [SerializeField] private string _settingsWindowId = "settingsui";
    [SerializeField] private string _menuWindowId = "menuui";
    [SerializeField] private string _menuSceneName = "MenuScene";

    public override void Initialize()
    {
        base.Initialize();

        _resumeButton.onClick.AddListener(() => Hide());
        _settingsButton.onClick.AddListener(() => UIManager.Instance.ShowWindow(_settingsWindowId));
        _menuButton.onClick.AddListener(OnMenuClicked);
    }

    public override void Show(bool instant = false)
    {
        base.Show(instant);      // si falla aquí, no dejamos el juego congelado
        Time.timeScale = 0f;
    }
    public override void Hide(bool instant = false)
    {
        Time.timeScale = 1f;
        base.Hide(instant);
    }

    private void OnMenuClicked()
    {
        Time.timeScale = 1f;
        Hide(true);
        UIManager.Instance.ShowWindow(_menuWindowId);
        SceneManager.LoadScene(_menuSceneName);
    }
}