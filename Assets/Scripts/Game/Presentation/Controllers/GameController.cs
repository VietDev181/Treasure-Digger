using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private UIGame uiGame;
    [SerializeField] private HookController hookController;
    [SerializeField] private LevelManager levelManager;

    private IGameService gameService;
    private IAudioService audioService;
    private bool levelCompleteShown;

    public void Initialize(IGameService service, IAudioService audio)
    {
        gameService = service;
        audioService = audio;

        gameService.OnScoreChanged += OnScoreChanged;
        gameService.OnGameOver += HandleGameOver;

        hookController.OnTreasureCollected += OnTreasureCollected;

        levelManager.OnLevelStarted += OnLevelStarted;
        levelManager.OnTimerUpdated += OnTimerUpdated;
        levelManager.OnTimerExpired += OnTimerExpired;
        levelManager.OnLevelCompleted += OnLevelCompleted;
    }

    private void Start()
    {
        audioService.PlayGameBGM();
        levelManager.StartLevel();
    }

    private void Update()
    {
        if (gameService.StateMachine.CurrentStateType != GameStateType.Playing)
            return;

        gameService.StateMachine.Update();

        // Handle input
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            hookController.TryShoot();
        }

        hookController.GameUpdate();
        levelManager.GameUpdate();
    }

    private void OnTreasureCollected(int scoreValue)
    {
        gameService.AddScore(scoreValue);
        audioService.PlayClick();

        // Check if level target reached
        int currentScore = gameService.GetCurrentScore();
        if (levelManager.CheckLevelComplete(currentScore))
        {
            // Level complete handled via event
        }
    }

    private void OnScoreChanged(int score)
    {
        uiGame.UpdateScore(score);
    }

    private void OnLevelStarted(int level, int targetScore, float timeLimit)
    {
        levelCompleteShown = false;
        uiGame.UpdateLevelInfo(level, targetScore);
        uiGame.UpdateTimer(timeLimit);
        uiGame.HideLevelComplete();

        if (gameService is GameService gs)
        {
            gs.NotifyLevelStarted(level, targetScore, timeLimit);
        }
    }

    private void OnTimerUpdated(float remainingTime)
    {
        uiGame.UpdateTimer(remainingTime);
    }

    private void OnTimerExpired()
    {
        int currentScore = gameService.GetCurrentScore();
        int targetScore = levelManager.GetCurrentTargetScore();

        if (currentScore < targetScore)
        {
            gameService.GameOver();
        }
    }

    private void OnLevelCompleted(int level)
    {
        if (levelCompleteShown) return;
        levelCompleteShown = true;

        if (gameService is GameService gs)
        {
            gs.NotifyLevelCompleted(level);
        }

        uiGame.ShowLevelComplete(level, () =>
        {
            gameService.ResetGame();
            levelManager.AdvanceToNextLevel();
        });
    }

    private void HandleGameOver(int current, int high)
    {
        uiGame.ShowGameOver(current, high);
    }

    private void OnDestroy()
    {
        if (gameService != null)
        {
            gameService.OnScoreChanged -= OnScoreChanged;
            gameService.OnGameOver -= HandleGameOver;
        }

        if (hookController != null)
        {
            hookController.OnTreasureCollected -= OnTreasureCollected;
        }

        if (levelManager != null)
        {
            levelManager.OnLevelStarted -= OnLevelStarted;
            levelManager.OnTimerUpdated -= OnTimerUpdated;
            levelManager.OnTimerExpired -= OnTimerExpired;
            levelManager.OnLevelCompleted -= OnLevelCompleted;
        }
    }
}
