using UnityEngine;
using UnityEngine.UI;

public class GameUI : UIWindow
{
    [Header("GameUI")]
    [SerializeField] private Button _pauseButton;
    [SerializeField] private string _pauseWindowId = "pauseui";

    public override void Initialize()
    {
        base.Initialize();

        if (_pauseButton != null)
        {
            _pauseButton.onClick.AddListener(() => UIManager.Instance.ShowWindow(_pauseWindowId));
        }
    }
}