using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] private List<UIWindow> _uiWindows;

    [Header("Ventanas por escena")]
    [SerializeField] private string _menuSceneName = "MenuScene";
    [SerializeField] private string _gameplaySceneName = "Gameplay";

    [Tooltip("Ids de ventanas que se muestran al entrar a Gameplay. Deben coincidir con el Id del Inspector.")]
    [SerializeField] private List<string> _showOnGameplay = new List<string> { "gameui" };

    [Tooltip("Ids de ventanas que se ocultan al entrar a Gameplay.")]
    [SerializeField] private List<string> _hideOnGameplay = new List<string> { "pauseui", "gameoverui", "menuui" };

    [Tooltip("Ids de ventanas que se ocultan al volver al Menú.")]
    [SerializeField] private List<string> _hideOnMenu = new List<string> { "gameui", "pauseui", "gameoverui" };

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

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        // Solo la instancia válida se suscribió; el duplicado sale en Awake sin suscribirse
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == _gameplaySceneName)
        {
            Time.timeScale = 1f; // por si se llegó aquí con el juego pausado
            foreach (string id in _hideOnGameplay) HideInstant(id);
            foreach (string id in _showOnGameplay) ShowInstant(id);
        }
        else if (scene.name == _menuSceneName)
        {
            Time.timeScale = 1f;
            foreach (string id in _hideOnMenu) HideInstant(id);
        }
    }

    // Versiones silenciosas: en la primera carga de MenuScene las ventanas aún no están registradas
    private void ShowInstant(string id)
    {
        UIWindow window = FindWindow(id);
        if (window != null) window.Show(true);
    }

    private void HideInstant(string id)
    {
        UIWindow window = FindWindow(id);
        if (window != null) window.Hide(true);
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
        _uiWindows.RemoveAll(w => w == null);   // purga entradas muertas
        if (!_uiWindows.Contains(window))
            _uiWindows.Add(window);
    }

    private UIWindow FindWindow(string windowName)
    {
        foreach (var window in _uiWindows)
        {
            if (window != null && window.Id == windowName)   // ignora destruidas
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