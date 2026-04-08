using System.Collections.Generic;
using UnityEngine;

public class TreasureSpawner : MonoBehaviour
{
    [Header("Spawn Area")]
    [SerializeField] private float minX = -3.5f;
    [SerializeField] private float maxX = 3.5f;
    [SerializeField] private float minY = -4f;
    [SerializeField] private float maxY = -0.5f;

    [Header("Sprites")]
    [SerializeField] private Sprite smallGoldSprite;
    [SerializeField] private Sprite largeGoldSprite;
    [SerializeField] private Sprite diamondSprite;
    [SerializeField] private Sprite rockSprite;
    [SerializeField] private Sprite artifactSprite;
    [SerializeField] private Sprite boneSprite;

    [Header("Colors (fallback if no sprites)")]
    [SerializeField] private Color smallGoldColor = new Color(1f, 0.84f, 0f);
    [SerializeField] private Color largeGoldColor = new Color(1f, 0.7f, 0f);
    [SerializeField] private Color diamondColor = new Color(0.6f, 0.9f, 1f);
    [SerializeField] private Color rockColor = new Color(0.5f, 0.5f, 0.5f);
    [SerializeField] private Color artifactColor = new Color(0.8f, 0.5f, 0.2f);
    [SerializeField] private Color boneColor = new Color(0.95f, 0.95f, 0.85f);

    private List<GameObject> spawnedTreasures = new List<GameObject>();

    public void SpawnTreasures(List<TreasureSpawnData> treasureList)
    {
        ClearTreasures();

        foreach (var data in treasureList)
        {
            for (int i = 0; i < data.count; i++)
            {
                SpawnSingleTreasure(data.type);
            }
        }
    }

    public void ClearTreasures()
    {
        foreach (var obj in spawnedTreasures)
        {
            if (obj != null)
                Destroy(obj);
        }
        spawnedTreasures.Clear();
    }

    private void SpawnSingleTreasure(TreasureType type)
    {
        var (score, weight, scale) = TreasureItem.GetProperties(type);

        Vector2 position = GetRandomPosition();

        GameObject treasureObj = new GameObject($"Treasure_{type}");
        treasureObj.transform.position = position;
        treasureObj.transform.localScale = new Vector3(scale.x, scale.y, 1f);

        // Sprite renderer
        SpriteRenderer sr = treasureObj.AddComponent<SpriteRenderer>();
        sr.sprite = GetSprite(type);
        if (sr.sprite == null)
        {
            // Fallback: create colored square
            sr.sprite = CreateDefaultSprite();
            sr.color = GetColor(type);
        }
        sr.sortingOrder = 5;

        // Collider for hook detection
        CircleCollider2D col = treasureObj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.5f;

        // Treasure component
        TreasureItem treasure = treasureObj.AddComponent<TreasureItem>();
        treasure.Setup(type, score, weight);

        treasureObj.tag = "Treasure";
        spawnedTreasures.Add(treasureObj);
    }

    private Vector2 GetRandomPosition()
    {
        int maxAttempts = 30;
        float minDistance = 0.6f;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2 pos = new Vector2(
                Random.Range(minX, maxX),
                Random.Range(minY, maxY)
            );

            bool tooClose = false;
            foreach (var obj in spawnedTreasures)
            {
                if (obj != null && Vector2.Distance(pos, obj.transform.position) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }

            if (!tooClose) return pos;
        }

        return new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
    }

    private Sprite GetSprite(TreasureType type)
    {
        switch (type)
        {
            case TreasureType.SmallGold: return smallGoldSprite;
            case TreasureType.LargeGold: return largeGoldSprite;
            case TreasureType.Diamond: return diamondSprite;
            case TreasureType.Rock: return rockSprite;
            case TreasureType.Artifact: return artifactSprite;
            case TreasureType.Bone: return boneSprite;
            default: return null;
        }
    }

    private Color GetColor(TreasureType type)
    {
        switch (type)
        {
            case TreasureType.SmallGold: return smallGoldColor;
            case TreasureType.LargeGold: return largeGoldColor;
            case TreasureType.Diamond: return diamondColor;
            case TreasureType.Rock: return rockColor;
            case TreasureType.Artifact: return artifactColor;
            case TreasureType.Bone: return boneColor;
            default: return Color.white;
        }
    }

    private Sprite CreateDefaultSprite()
    {
        Texture2D tex = new Texture2D(32, 32);
        Color[] colors = new Color[32 * 32];
        for (int i = 0; i < colors.Length; i++)
            colors[i] = Color.white;
        tex.SetPixels(colors);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
    }
}
