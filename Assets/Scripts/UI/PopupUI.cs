using UnityEngine;
using UnityEngine.UI;

public class PopupUI : UIWindow
{
    [Header("PopupUI")]
    [SerializeField] private Button _confirmExitButton;

    public override void Initialize()
    {
        base.Initialize();

        if (_confirmExitButton != null)
        {
            _confirmExitButton.onClick.AddListener(OnConfirmExitClicked);
        }
    }

    private void OnConfirmExitClicked()
    {
        Debug.Log("Saliendo del juego...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}