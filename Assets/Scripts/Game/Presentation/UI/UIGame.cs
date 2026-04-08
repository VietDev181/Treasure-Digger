using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGame : MonoBehaviour
{
    private IAudioService _audio;
    private ISceneService _sceneService;

    public Button homeButton;
    public Button pauseButton;
    public Button settingButton;
    public Button resumeButton;
    public Button resumeSettingButton;
    public Button replayButton;
    public Button replayGameOverButton;

    [Header("UI Texts")]
    [SerializeField] private TextMeshProUGUI gameOverScoreText;
    [SerializeField] private TextMeshProUGUI gameOverHighScoreText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI targetScoreText;

    [Header("UI Panel")]
    public GameObject pausePanel;
    public GameObject setttingPanel;
    public GameObject gameOverPanel;
    public GameObject levelCompletePanel;

    [Header("Level Complete")]
    [SerializeField] private TextMeshProUGUI levelCompleteText;
    [SerializeField] private Button nextLevelButton;

    public event Action OnPauseRequested;
    public event Action OnResumeRequested;

    private Action onNextLevelCallback;

    public void Initialize(IAudioService audio, ISceneService sceneService)
    {
        _audio = audio;
        _sceneService = sceneService;

        homeButton.onClick.AddListener(OnHomeGame);
        pauseButton.onClick.AddListener(OnPauseGame);
        settingButton.onClick.AddListener(OnSettingGame);
        resumeButton.onClick.AddListener(OnResumeGame);
        resumeSettingButton.onClick.AddListener(OnResumeGame);
        replayButton.onClick.AddListener(OnReplayGame);
        replayGameOverButton.onClick.AddListener(OnReplayGame);

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(OnNextLevel);

        pausePanel.SetActive(false);
        setttingPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }

    private void OnHomeGame()
    {
        _audio.PlayClick();
        _sceneService.LoadStartScene();
    }

    private void OnPauseGame()
    {
        _audio.PlayClick();
        pausePanel.SetActive(true);
        OnPauseRequested?.Invoke();
    }

    private void OnSettingGame()
    {
        _audio.PlayClick();
        setttingPanel.SetActive(true);
        OnPauseRequested?.Invoke();
    }

    private void OnResumeGame()
    {
        _audio.PlayClick();
        pausePanel.SetActive(false);
        setttingPanel.SetActive(false);
        OnResumeRequested?.Invoke();
    }

    private void OnReplayGame()
    {
        _audio.PlayClick();
        _audio.PlayGameBGM();
        _sceneService.ReloadCurrentScene();
    }

    private void OnNextLevel()
    {
        _audio.PlayClick();
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        OnResumeRequested?.Invoke();
        onNextLevelCallback?.Invoke();
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    public void UpdateTimer(float remainingTime)
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(Mathf.Max(0f, remainingTime));
            timerText.text = seconds.ToString() + "s";
        }
    }

    public void UpdateLevelInfo(int level, int targetScore)
    {
        if (levelText != null)
            levelText.text = "Level " + level;

        if (targetScoreText != null)
            targetScoreText.text = "Target: " + targetScore;
    }

    public void ShowLevelComplete(int level, Action onNextLevel)
    {
        onNextLevelCallback = onNextLevel;

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            OnPauseRequested?.Invoke();
        }

        if (levelCompleteText != null)
            levelCompleteText.text = "Level " + level + "\nComplete!";
    }

    public void HideLevelComplete()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }

    public void ShowGameOver(int currentScore, int highScore)
    {
        _audio.PlayGameOverBGM();
        gameOverPanel.SetActive(true);
        OnPauseRequested?.Invoke();

        gameOverScoreText.text = "Score: " + currentScore;
        gameOverHighScoreText.text = "Best Score\n" + highScore;
    }
}
