using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private List<UIWindow> _uiWindows;

    public List<UIWindow> UIWindows => _uiWindows;

    public static UIManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public void RegisterWindow(UIWindow window)
    {
        if (window != null && !_uiWindows.Contains(window))
        {
            _uiWindows.Add(window);
        }
    }

    public void UnregisterWindow(UIWindow window)
    {
        if (window != null && _uiWindows.Contains(window))
        {
            _uiWindows.Remove(window);
        }
    }

    public void ShowWindow(string windowName)
    {
        foreach (var window in _uiWindows)
        {
            if (window.Id == windowName)
            {
                Debug.Log($"Showing window: {windowName}");
                window.Show();
                return;
            }
        }

        Debug.LogError("Window not found: " + windowName);
    }

    public void HideWindow(string windowName)
    {
        foreach (var window in _uiWindows)
        {
            if (window.Id == windowName)
            {
                Debug.Log($"Hiding window: {windowName}");
                window.Hide();
                return;
            }
        }

        Debug.LogError("Window not found: " + windowName);
    }
}