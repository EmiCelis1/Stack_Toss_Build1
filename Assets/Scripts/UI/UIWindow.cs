using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Clase base para todas las ventanas de UI en la escena.
/// Proporciona funcionalidad para mostrar y ocultar ventanas con animaciones.
/// </summary>
public class UIWindow : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private string _id;

    [Header("UI Settings")]
    [SerializeField] private RectTransform _canvasRectTransform;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private bool _hideOnStart;
    [SerializeField] private Button _closeButton;

    [Header("Animation Settings")]
    [SerializeField] private float showDuration = 0.5f;
    [SerializeField] private float hideDuration = 0.5f;

    [SerializeField] private Ease showEase = Ease.OutBack;
    [SerializeField] private Ease hideEase = Ease.InBack;

    public CanvasGroup CanvasGroup => _canvasGroup;
    public RectTransform CanvasRectTransform => _canvasRectTransform;
    public string Id => _id;

    void Start()
    {
        Initialize();
    }

    public virtual void Initialize()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RegisterWindow(this);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(() => Hide());
        }

        if (_hideOnStart)
        {
            Hide(true);
        }
    }

    protected virtual void OnDestroy()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UnregisterWindow(this);
        }
    }

    [Button("Show")]
    public virtual void Show(bool instant = false)
    {
        RectTransform rectTransform = _canvasGroup.GetComponent<RectTransform>();
        rectTransform.DOKill();

        if (instant)
        {
            rectTransform.localScale = Vector3.one;
            _canvasRectTransform.gameObject.SetActive(true);
        }
        else
        {
            rectTransform.localScale = Vector3.zero;
            _canvasRectTransform.gameObject.SetActive(true);
            rectTransform.DOScale(Vector3.one, showDuration)
                .SetEase(showEase)
                .SetUpdate(true);
        }
    }

    [Button("Hide")]
    public virtual void Hide(bool instant = false)
    {
        RectTransform rectTransform = _canvasGroup.GetComponent<RectTransform>();
        rectTransform.DOKill();

        if (instant)
        {
            _canvasRectTransform.gameObject.SetActive(false);
        }
        else
        {
            rectTransform.DOScale(Vector3.zero, hideDuration)
                .SetEase(hideEase)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    _canvasRectTransform.gameObject.SetActive(false);
                });
        }
    }
}