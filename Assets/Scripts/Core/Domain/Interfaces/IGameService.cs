using System;

public interface IGameService
{
    GameStateMachine StateMachine { get; }

    event Action<int> OnScoreChanged;
    event Action<int, int> OnGameOver;
    event Action<int> OnLevelCompleted;
    event Action<int, int, float> OnLevelStarted; // level, targetScore, timeLimit

    void AddScore(int value);
    void ResetGame();
    void GameOver();
    int GetCurrentScore();
}
