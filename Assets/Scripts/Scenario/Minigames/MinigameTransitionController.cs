using System;
using System.Collections;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(Minigame))]
public class MinigameTransitionController : MonoBehaviour
{
    public event Action OnCompleted;

    [SerializeField] private PlayerTranslator _enter;
    [SerializeField] private PlayerTranslator _exit;
    private Minigame _minigame;

    private GameObject _player;
    private TransitionManager _transitionManager;
    private SaveManager _saveManager;
    private SceneLoader _sceneLoader;
    private InventoryVisualizer _inventoryVisualizer;

    [Inject]
    private void Construct(GameObject player, TransitionManager transitionManager, SaveManager saveManager, SceneLoader sceneLoader, InventoryVisualizer inventoryVisualizer)
    {
        _player = player;
        _transitionManager = transitionManager;
        _saveManager = saveManager;
        _sceneLoader = sceneLoader;
        _inventoryVisualizer = inventoryVisualizer;
    }

    private void Start()
    {
        _minigame = GetComponent<Minigame>();

        _minigame.OnCompleted += OnMinigameCompleted;
        _minigame.OnReloaded += OnMinigameReloaded;
        _enter.OnTransitionComplete.AddListener(OnTransitionFromEnterComplete);
        _enter.OnTeleported += OnTeleportFromEnter;
        _exit.OnTransitionComplete.AddListener(OnTransitionFromExitComplete);
    }

    /// <summary>
    /// При выигрыше
    /// </summary>
    private void OnMinigameCompleted()
    {
        StartCoroutine(OnCompletedRoutine());

        IEnumerator OnCompletedRoutine()
        {
            yield return new WaitForSeconds(2f);

            // 1. Заставка-переход, в это время
            _transitionManager.Transition(1f, () =>
            {
                // 2. Перенос обратно
                _exit.TeleportWithoutNotify(_player.transform);
                _inventoryVisualizer.IsHidden = false;

                // 3. Включение сохранений
                _saveManager.CanSave = true;

                // 4. Сохранение данных
                _saveManager.TrySave();

                OnCompleted?.Invoke();
            });
        }
    }

    /// <summary>
    /// При проигрыше
    /// </summary>
    private void OnMinigameReloaded()
    {
        // 1. Заставка-переход, в это время:

        _transitionManager.Transition(1f, () =>
        {
            // 2. Перезапуск мини-игры (ЗАГРУЗИТЬ СТАРОЕ СОХРАНЕНИЕ)
            _saveManager.Load();

            // 3. Перенос на локацию с мини-игрой
            _enter.TeleportWithoutNotify(_player.transform);
            _inventoryVisualizer.IsHidden = true;
        });
    }

    private void OnTransitionFromEnterComplete()
    {
        // 1. Ставим игрока к выходу из мини-игры
        _player.transform.position = _enter.TargetPosition;

        // 2. Сохранение данных
        // 3. Отключение всех сохранений
        _saveManager.TrySave();
        _saveManager.CanSave = false;

        _inventoryVisualizer.IsHidden = true;
    }

    private void OnTeleportFromEnter()
    {
        _minigame.TryStart();
    }

    private void OnTransitionFromExitComplete()
    {
        // 1. Закончить мини-игру
        _minigame.Dispose();

        // 2. Загрузить старое сохранение
        // 3. Включить сохранения
        _saveManager.CanSave = true;
        _sceneLoader.Reload();
    }

    private void OnDestroy()
    {
        _minigame.OnCompleted -= OnMinigameCompleted;
        _minigame.OnReloaded -= OnMinigameReloaded;
        _enter.OnTransitionComplete.RemoveListener(OnTransitionFromEnterComplete);
        _enter.OnTeleported -= OnTeleportFromEnter;
        _exit.OnTransitionComplete.RemoveListener(OnTransitionFromExitComplete);
    }
}
