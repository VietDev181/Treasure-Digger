using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private TreasureSpawner treasureSpawner;
    [SerializeField] private HookController hookController;

    private List<LevelData> levels;
    private int currentLevelIndex = 0;
    private float remainingTime;
    private bool isRunning;

    public event Action<int, int, float> OnLevelStarted; // level, targetScore, timeLimit
    public event Action<float> OnTimerUpdated; // remainingTime
    public event Action<int> OnLevelCompleted; // level
    public event Action OnTimerExpired;

    public int CurrentLevel => currentLevelIndex + 1;
    public float RemainingTime => remainingTime;

    private void Awake()
    {
        InitializeDefaultLevels();
    }

    public void StartLevel()
    {
        if (currentLevelIndex >= levels.Count)
        {
            // Looped back or generate harder levels
            currentLevelIndex = 0;
        }

        var level = levels[currentLevelIndex];
        remainingTime = level.timeLimit;
        isRunning = true;

        hookController.ResetHook();
        treasureSpawner.SpawnTreasures(level.treasures);

        OnLevelStarted?.Invoke(level.levelNumber, level.targetScore, level.timeLimit);
    }

    public void GameUpdate()
    {
        if (!isRunning) return;

        remainingTime -= Time.deltaTime;
        OnTimerUpdated?.Invoke(remainingTime);

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isRunning = false;
            OnTimerExpired?.Invoke();
        }
    }

    public bool CheckLevelComplete(int currentScore)
    {
        if (currentLevelIndex >= levels.Count) return false;

        var level = levels[currentLevelIndex];
        if (currentScore >= level.targetScore)
        {
            isRunning = false;
            OnLevelCompleted?.Invoke(level.levelNumber);
            return true;
        }
        return false;
    }

    public void AdvanceToNextLevel()
    {
        currentLevelIndex++;
        StartLevel();
    }

    public void ResetToFirstLevel()
    {
        currentLevelIndex = 0;
    }

    public int GetCurrentTargetScore()
    {
        if (currentLevelIndex < levels.Count)
            return levels[currentLevelIndex].targetScore;
        return 0;
    }

    private void InitializeDefaultLevels()
    {
        levels = new List<LevelData>
        {
            // Level 1 - Easy
            new LevelData
            {
                levelNumber = 1,
                targetScore = 300,
                timeLimit = 60f,
                treasures = new List<TreasureSpawnData>
                {
                    new TreasureSpawnData { type = TreasureType.SmallGold, count = 5 },
                    new TreasureSpawnData { type = TreasureType.LargeGold, count = 2 },
                    new TreasureSpawnData { type = TreasureType.Rock, count = 3 },
                    new TreasureSpawnData { type = TreasureType.Bone, count = 2 }
                }
            },
            // Level 2
            new LevelData
            {
                levelNumber = 2,
                targetScore = 500,
                timeLimit = 55f,
                treasures = new List<TreasureSpawnData>
                {
                    new TreasureSpawnData { type = TreasureType.SmallGold, count = 4 },
                    new TreasureSpawnData { type = TreasureType.LargeGold, count = 2 },
                    new TreasureSpawnData { type = TreasureType.Diamond, count = 1 },
                    new TreasureSpawnData { type = TreasureType.Rock, count = 4 },
                    new TreasureSpawnData { type = TreasureType.Bone, count = 2 }
                }
            },
            // Level 3
            new LevelData
            {
                levelNumber = 3,
                targetScore = 800,
                timeLimit = 50f,
                treasures = new List<TreasureSpawnData>
                {
                    new TreasureSpawnData { type = TreasureType.SmallGold, count = 3 },
                    new TreasureSpawnData { type = TreasureType.LargeGold, count = 3 },
                    new TreasureSpawnData { type = TreasureType.Diamond, count = 2 },
                    new TreasureSpawnData { type = TreasureType.Artifact, count = 1 },
                    new TreasureSpawnData { type = TreasureType.Rock, count = 5 },
                    new TreasureSpawnData { type = TreasureType.Bone, count = 3 }
                }
            },
            // Level 4
            new LevelData
            {
                levelNumber = 4,
                targetScore = 1200,
                timeLimit = 50f,
                treasures = new List<TreasureSpawnData>
                {
                    new TreasureSpawnData { type = TreasureType.SmallGold, count = 3 },
                    new TreasureSpawnData { type = TreasureType.LargeGold, count = 3 },
                    new TreasureSpawnData { type = TreasureType.Diamond, count = 3 },
                    new TreasureSpawnData { type = TreasureType.Artifact, count = 2 },
                    new TreasureSpawnData { type = TreasureType.Rock, count = 6 },
                    new TreasureSpawnData { type = TreasureType.Bone, count = 3 }
                }
            },
            // Level 5 - Hard
            new LevelData
            {
                levelNumber = 5,
                targetScore = 1800,
                timeLimit = 45f,
                treasures = new List<TreasureSpawnData>
                {
                    new TreasureSpawnData { type = TreasureType.SmallGold, count = 2 },
                    new TreasureSpawnData { type = TreasureType.LargeGold, count = 4 },
                    new TreasureSpawnData { type = TreasureType.Diamond, count = 3 },
                    new TreasureSpawnData { type = TreasureType.Artifact, count = 3 },
                    new TreasureSpawnData { type = TreasureType.Rock, count = 8 },
                    new TreasureSpawnData { type = TreasureType.Bone, count = 4 }
                }
            }
        };
    }
}
