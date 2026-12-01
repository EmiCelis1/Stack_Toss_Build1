using UnityEngine;
using DG.Tweening;

namespace StackTossUI
{
    public class MenuIntroAnimator : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private SplashIntroTransition splashTransition;
        [SerializeField] private RectTransform tituloRect;
        [SerializeField] private RectTransform[] botonesIzquierda;
        [SerializeField] private RectTransform[] botonesDerecha;

        [Header("Configuración de Entrada")]
        [SerializeField] private float desplazamientoLateral = 1200f;
        [SerializeField] private float desplazamientoTituloY = 450f;
        [SerializeField] private float duracion = 0.45f;
        [SerializeField] private float retrasoCascada = 0.07f;

        private Vector2 _posFinalTitulo;
        private Vector2[] _posFinalIzquierda;
        private Vector2[] _posFinalDerecha;
        private Sequence _introSequence;
        private bool _isStarted;

        private void Awake()
        {
            GuardarPosicionesFinales();
            ColocarFueraDePantalla();
        }

        private void Start()
        {
            _isStarted = true;

            // Si la transición del splash está activa, esperamos a que termine de abrir
            if (splashTransition != null && splashTransition.gameObject.activeSelf)
            {
                splashTransition.OnFinished += AlTerminarTransicionSplash;
            }
            else
            {
                ReproducirEntrada();
            }
        }

        private void OnEnable()
        {
            // Si el panel se desactiva y vuelve a activarse (ej. al volver de Tienda/Ajustes)
            if (_isStarted)
            {
                ColocarFueraDePantalla();
                ReproducirEntrada();
            }
        }

        private void OnDisable()
        {
            _introSequence?.Kill();
        }

        private void OnDestroy()
        {
            _introSequence?.Kill();
            if (splashTransition != null)
                splashTransition.OnFinished -= AlTerminarTransicionSplash;
        }

        private void AlTerminarTransicionSplash()
        {
            if (splashTransition != null)
                splashTransition.OnFinished -= AlTerminarTransicionSplash;

            ReproducirEntrada();
        }

        private void GuardarPosicionesFinales()
        {
            if (tituloRect != null)
                _posFinalTitulo = tituloRect.anchoredPosition;

            _posFinalIzquierda = new Vector2[botonesIzquierda.Length];
            for (int i = 0; i < botonesIzquierda.Length; i++)
                _posFinalIzquierda[i] = botonesIzquierda[i].anchoredPosition;

            _posFinalDerecha = new Vector2[botonesDerecha.Length];
            for (int i = 0; i < botonesDerecha.Length; i++)
                _posFinalDerecha[i] = botonesDerecha[i].anchoredPosition;
        }

        private void ColocarFueraDePantalla()
        {
            _introSequence?.Kill();

            if (tituloRect != null)
                tituloRect.anchoredPosition = _posFinalTitulo + new Vector2(0f, desplazamientoTituloY);

            for (int i = 0; i < botonesIzquierda.Length; i++)
                botonesIzquierda[i].anchoredPosition = _posFinalIzquierda[i] + new Vector2(-desplazamientoLateral, 0f);

            for (int i = 0; i < botonesDerecha.Length; i++)
                botonesDerecha[i].anchoredPosition = _posFinalDerecha[i] + new Vector2(desplazamientoLateral, 0f);
        }

        public void ReproducirEntrada()
        {
            ColocarFueraDePantalla();

            // SetUpdate(true) evita que la UI quede congelada si Time.timeScale quedó en 0 al salir de una pausa
            _introSequence = DOTween.Sequence().SetUpdate(true);

            if (tituloRect != null)
            {
                _introSequence.Insert(0f,
                    tituloRect.DOAnchorPos(_posFinalTitulo, duracion).SetEase(Ease.OutBack));
            }

            for (int i = 0; i < botonesIzquierda.Length; i++)
            {
                float delay = i * retrasoCascada;
                _introSequence.Insert(delay,
                    botonesIzquierda[i].DOAnchorPos(_posFinalIzquierda[i], duracion).SetEase(Ease.OutCubic));
            }

            for (int i = 0; i < botonesDerecha.Length; i++)
            {
                float delay = i * retrasoCascada;
                _introSequence.Insert(delay,
                    botonesDerecha[i].DOAnchorPos(_posFinalDerecha[i], duracion).SetEase(Ease.OutCubic));
            }
        }
    }
}