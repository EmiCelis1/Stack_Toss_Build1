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

    public void UnregisterWindow(UIWindow window)
    {
        if (window != null && _uiWindows.Contains(window))
        {
            _uiWindows.Remove(window);
        }
    }

    public void RegisterWindow(UIWindow window)
    {
        if (window == null) return;
        _uiWindows.RemoveAll(w => w == null);          // NUEVO: purga entradas muertas
        if (!_uiWindows.Contains(window))
            _uiWindows.Add(window);
    }

    private UIWindow FindWindow(string windowName)
    {
        foreach (var window in _uiWindows)
        {
            if (window != null && window.Id == windowName)   // NUEVO: ignora destruidas
                return window;
        }
        return null;
    }

    public void ShowWindow(string windowName)
    {
        UIWindow window = FindWindow(windowName);
        if (window == null) { Debug.LogError("Window not found: " + windowName); return; }
        Debug.Log($"Showing window: {windowName}");
        window.Show();
    }

    public void HideWindow(string windowName)
    {
        UIWindow window = FindWindow(windowName);
        if (window == null) { Debug.LogError("Window not found: " + windowName); return; }
        Debug.Log($"Hiding window: {windowName}");
        window.Hide();
    }

   
    
}