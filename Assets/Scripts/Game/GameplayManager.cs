using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class GameplayManager : MonoBehaviour
{
    public enum GameState { Aiming, Dropping, Paused, GameOver }

    [Header("Referencias de la Escena")]
    [SerializeField] private ClawController clawController;
    [SerializeField] private Transform blockSpawnPoint;
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private LoseLife loseLifeZone;
    [SerializeField] private CameraController cameraController;

    [Header("Ajustes de Juego")]
    [SerializeField] private float speedIncrementPerRound = 0.15f;
    [SerializeField] private bool ignoreTapsOverUI = true;

    [Header("Límites (red de seguridad)")]
    [Tooltip("Margen fuera de la pantalla a partir del cual un bloque en caída se da por perdido.")]
    [SerializeField] private float outOfViewMargin = 1.5f;
    [Tooltip("Segundos máximos en estado Dropping antes de dar el bloque por perdido. 0 = desactivado.")]
    [SerializeField] private float maxDroppingTime = 20f;

    [Header("Game Over")]
    [SerializeField] private string gameOverWindowId = "gameoverui";

    public event Action OnGameOver;
    public GameState State { get; private set; } = GameState.Aiming;

    private BlockFreezer currentBlock;
    private bool tapRequested;
    private bool isSubscribed;
    private float droppingTime;
    private GameState stateBeforePause;
    private readonly List<RaycastResult> _uiRaycastResults = new List<RaycastResult>();

    private void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        if (clawController == null || blockPrefab == null || blockSpawnPoint == null)
        {
            Debug.LogError("[GameplayManager] Falta asignar clawController, blockPrefab o blockSpawnPoint. Se desactiva el script.", this);
            enabled = false; // Start() no se ejecutará
        }
    }

    private void Start()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnTapEvent += HandleTap;
            isSubscribed = true;
        }
        else
        {
            Debug.LogError("[GameplayManager] InputManager.Instance es null. Inicia el juego desde MenuScene.", this);
        }

        if (UIManager.Instance == null)
            Debug.LogError("[GameplayManager] UIManager.Instance es null. Inicia el juego desde MenuScene.", this);

        if (loseLifeZone != null)
        {
            loseLifeZone.OnBlockFallen += HandleBlockLost;
        }

        SpawnNewBlock();
    }

    private void OnDestroy()
    {
        if (isSubscribed && InputManager.Instance != null)
            InputManager.Instance.OnTapEvent -= HandleTap;

        if (loseLifeZone != null)
            loseLifeZone.OnBlockFallen -= HandleBlockLost;

        UnsubscribeCurrentBlock();
    }

    private void HandleTap(bool pressed)
    {
        if (!pressed || State != GameState.Aiming) return;

        // Solo marcamos la petición; la detección de UI se evalúa en Update()
        tapRequested = true;
    }

    private void Update()
    {
        // Sin taps mientras el tiempo está detenido por la pausa
        if (Time.timeScale == 0f)
        {
            tapRequested = false;
            return;
        }

        if (State == GameState.Aiming && tapRequested)
        {
            tapRequested = false;

            if (ignoreTapsOverUI && IsPointerOverUI())
                return;

            DropCurrentBlock();
        }
        else if (State == GameState.Dropping)
        {
            CheckDroppingWatchdog();
        }
    }

    // Red de seguridad: un bloque fuera de pantalla o que tarda demasiado no deja la partida bloqueada
    private void CheckDroppingWatchdog()
    {
        if (currentBlock == null) return;

        droppingTime += Time.deltaTime;

        bool outOfView = cameraController != null &&
                         cameraController.IsOutOfView(currentBlock.transform.position, outOfViewMargin);
        bool timedOut = maxDroppingTime > 0f && droppingTime > maxDroppingTime;

        if (outOfView || timedOut)
        {
            GameObject lost = currentBlock.gameObject;
            HandleBlockLost(lost);
            Destroy(lost);
        }
    }

    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null || Pointer.current == null)
            return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = Pointer.current.position.ReadValue()
        };

        _uiRaycastResults.Clear();
        EventSystem.current.RaycastAll(eventData, _uiRaycastResults);
        return _uiRaycastResults.Count > 0;
    }

    public void SetPaused(bool paused)
    {
        if (paused)
        {
            if (State == GameState.Paused || State == GameState.GameOver) return;
            stateBeforePause = State;
            tapRequested = false;
            State = GameState.Paused;
        }
        else if (State == GameState.Paused)
        {
            State = stateBeforePause;
        }
    }

    private void DropCurrentBlock()
    {
        if (currentBlock == null) return;

        State = GameState.Dropping;
        droppingTime = 0f;

        // Obtener el vector de velocidad actual de la garra y pasárselo al bloque
        Vector2 clawVelocity = (clawController != null) ? clawController.CurrentVelocity : Vector2.zero;
        currentBlock.ReleaseBlock(clawVelocity);
    }

    private void SpawnNewBlock()
    {
        if (State == GameState.GameOver) return;

        State = GameState.Aiming;
        tapRequested = false;
        droppingTime = 0f;

        GameObject blockGO = Instantiate(blockPrefab, blockSpawnPoint.position, Quaternion.identity, blockSpawnPoint);

        // Asignación de color aleatorio
        if (blockGO.TryGetComponent<SpriteRenderer>(out var sr))
        {
            sr.color = UnityEngine.Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.8f, 1f);
        }

        currentBlock = blockGO.GetComponent<BlockFreezer>();
        if (currentBlock != null)
        {
            currentBlock.OnFrozen += HandleBlockFrozen;
        }
        else
        {
            Debug.LogError("[GameplayManager] blockPrefab no tiene BlockFreezer.", blockGO);
        }
    }

    private void HandleBlockFrozen(BlockFreezer frozenBlock)
    {
        if (State == GameState.GameOver) return;

        UnsubscribeCurrentBlock();

        if (clawController != null)
            clawController.IncreaseDifficulty(speedIncrementPerRound);

        // Verificar si la torre alcanzó la mitad de la pantalla para subir la vista
        if (cameraController != null && clawController != null)
        {
            cameraController.CheckBlockHeight(frozenBlock.transform.position.y, out float deltaY);
            if (deltaY > 0f)
            {
                // Elevar la garra en conjunto con la cámara para mantener la distancia de caída
                clawController.UpdateAnchorY(deltaY);
            }
        }

        SpawnNewBlock();
    }

    private void HandleBlockLost(GameObject fallenBlock)
    {
        if (State == GameState.GameOver) return;

        // Solo cuenta el bloque que realmente estamos siguiendo
        if (currentBlock == null || fallenBlock != currentBlock.gameObject) return;

        UnsubscribeCurrentBlock();
        ChangeState(GameState.GameOver);
    }

    private void ChangeState(GameState newState)
    {
        State = newState;

        if (newState == GameState.GameOver)
        {
            if (clawController != null) clawController.SetSwinging(false);
            OnGameOver?.Invoke();

            if (UIManager.Instance != null)
                UIManager.Instance.ShowWindow(gameOverWindowId);
        }
    }

    private void UnsubscribeCurrentBlock()
    {
        if (currentBlock != null)
        {
            currentBlock.OnFrozen -= HandleBlockFrozen;
            currentBlock = null;
        }
    }
}