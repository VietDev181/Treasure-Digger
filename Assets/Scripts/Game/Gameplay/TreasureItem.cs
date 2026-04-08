using UnityEngine;

public class TreasureItem : MonoBehaviour
{
    [Header("Treasure Properties")]
    [SerializeField] private TreasureType treasureType;
    [SerializeField] private int scoreValue;
    [SerializeField] private float weight = 1f;

    public TreasureType TreasureType => treasureType;
    public int ScoreValue => scoreValue;
    public float Weight => weight;

    public void Setup(TreasureType type, int value, float itemWeight)
    {
        treasureType = type;
        scoreValue = value;
        weight = itemWeight;
    }

    public static (int score, float weight, Vector2 scale) GetProperties(TreasureType type)
    {
        switch (type)
        {
            case TreasureType.SmallGold:
                return (50, 1f, new Vector2(0.4f, 0.4f));
            case TreasureType.LargeGold:
                return (250, 3f, new Vector2(0.7f, 0.7f));
            case TreasureType.Diamond:
                return (500, 0.5f, new Vector2(0.35f, 0.35f));
            case TreasureType.Rock:
                return (10, 4f, new Vector2(0.8f, 0.8f));
            case TreasureType.Artifact:
                return (350, 2f, new Vector2(0.5f, 0.5f));
            case TreasureType.Bone:
                return (25, 1.5f, new Vector2(0.45f, 0.45f));
            default:
                return (10, 1f, new Vector2(0.4f, 0.4f));
        }
    }
}
