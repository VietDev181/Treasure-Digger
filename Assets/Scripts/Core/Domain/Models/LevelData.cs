using System;
using System.Collections.Generic;

[Serializable]
public class LevelData
{
    public int levelNumber;
    public int targetScore;
    public float timeLimit;
    public List<TreasureSpawnData> treasures;
}

[Serializable]
public class TreasureSpawnData
{
    public TreasureType type;
    public int count;
}
