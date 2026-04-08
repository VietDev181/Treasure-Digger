using System;
using UnityEngine;

public class HookController : MonoBehaviour
{
    [Header("Hook Settings")]
    [SerializeField] private float swingSpeed = 80f;
    [SerializeField] private float maxAngle = 75f;
    [SerializeField] private float shootSpeed = 8f;
    [SerializeField] private float reelBaseSpeed = 4f;
    [SerializeField] private float maxRopeLength = 8f;

    [Header("References")]
    [SerializeField] private Transform hookHead;
    [SerializeField] private LineRenderer ropeLine;
    [SerializeField] private Transform pivotPoint;

    private enum HookState { Swinging, Shooting, Reeling }
    private HookState currentState = HookState.Swinging;

    private float currentAngle = 0f;
    private int swingDirection = 1;
    private Vector2 shootDirection;
    private float currentRopeLength = 0f;
    private TreasureItem grabbedTreasure;
    private Rigidbody2D hookHeadRb;

    public event Action<int> OnTreasureCollected;
    public bool IsReady => currentState == HookState.Swinging;

    private void Start()
    {
        if (ropeLine == null)
        {
            ropeLine = gameObject.AddComponent<LineRenderer>();
            ropeLine.startWidth = 0.03f;
            ropeLine.endWidth = 0.03f;
            ropeLine.material = new Material(Shader.Find("Sprites/Default"));
            ropeLine.startColor = Color.white;
            ropeLine.endColor = Color.white;
            ropeLine.positionCount = 2;
            ropeLine.sortingOrder = 10;
        }

        if (hookHead == null)
        {
            GameObject head = new GameObject("HookHead");
            head.transform.SetParent(transform);
            hookHead = head.transform;

            SpriteRenderer sr = head.AddComponent<SpriteRenderer>();
            Texture2D tex = new Texture2D(16, 16);
            Color[] colors = new Color[16 * 16];
            for (int i = 0; i < colors.Length; i++)
                colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16);
            sr.sortingOrder = 11;
            head.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
        }

        // Ensure hookHead has the required components for collision
        SetupHookHeadPhysics();

        hookHead.position = GetPivotPosition();
    }

    private void SetupHookHeadPhysics()
    {
        // Add Rigidbody2D (Kinematic so we control movement via transform)
        hookHeadRb = hookHead.GetComponent<Rigidbody2D>();
        if (hookHeadRb == null)
        {
            hookHeadRb = hookHead.gameObject.AddComponent<Rigidbody2D>();
        }
        hookHeadRb.isKinematic = true;
        hookHeadRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Add CircleCollider2D trigger
        CircleCollider2D col = hookHead.GetComponent<CircleCollider2D>();
        if (col == null)
        {
            col = hookHead.gameObject.AddComponent<CircleCollider2D>();
        }
        col.isTrigger = true;
        col.radius = 0.3f;

        // Add the detection script on the hookHead itself
        HookHeadTrigger trigger = hookHead.GetComponent<HookHeadTrigger>();
        if (trigger == null)
        {
            trigger = hookHead.gameObject.AddComponent<HookHeadTrigger>();
        }
        trigger.Initialize(this);
    }

    public void GameUpdate()
    {
        switch (currentState)
        {
            case HookState.Swinging:
                UpdateSwing();
                break;
            case HookState.Shooting:
                UpdateShoot();
                break;
            case HookState.Reeling:
                UpdateReel();
                break;
        }

        // Sync Rigidbody position with transform for accurate collision
        if (hookHeadRb != null)
        {
            hookHeadRb.MovePosition(hookHead.position);
        }

        UpdateRopeLine();
    }

    public void TryShoot()
    {
        if (currentState != HookState.Swinging) return;

        float rad = currentAngle * Mathf.Deg2Rad;
        shootDirection = new Vector2(Mathf.Sin(rad), -Mathf.Cos(rad)).normalized;
        currentRopeLength = 0f;
        currentState = HookState.Shooting;
    }

    private void UpdateSwing()
    {
        currentAngle += swingDirection * swingSpeed * Time.deltaTime;

        if (currentAngle >= maxAngle)
        {
            currentAngle = maxAngle;
            swingDirection = -1;
        }
        else if (currentAngle <= -maxAngle)
        {
            currentAngle = -maxAngle;
            swingDirection = 1;
        }

        Vector3 pivot = GetPivotPosition();
        float rad = currentAngle * Mathf.Deg2Rad;
        float visualLength = 0.5f;
        Vector3 dir = new Vector3(Mathf.Sin(rad), -Mathf.Cos(rad), 0f);
        hookHead.position = pivot + dir * visualLength;

        // Rotate hook to point in swing direction
        RotateHookHead(dir);
    }

    private void UpdateShoot()
    {
        currentRopeLength += shootSpeed * Time.deltaTime;

        Vector3 pivot = GetPivotPosition();
        hookHead.position = pivot + (Vector3)(shootDirection * currentRopeLength);

        // Keep rotation pointing in shoot direction
        RotateHookHead(shootDirection);

        if (currentRopeLength >= maxRopeLength)
        {
            StartReeling();
        }
    }

    private void UpdateReel()
    {
        float reelSpeed = reelBaseSpeed;
        if (grabbedTreasure != null)
        {
            reelSpeed = reelBaseSpeed / grabbedTreasure.Weight;
        }

        Vector3 pivot = GetPivotPosition();
        Vector3 direction = (pivot - hookHead.position).normalized;
        hookHead.position += direction * reelSpeed * Time.deltaTime;

        // Rotate hook to point back toward pivot while reeling
        RotateHookHead(-direction);

        if (grabbedTreasure != null)
        {
            grabbedTreasure.transform.position = hookHead.position;
        }

        float dist = Vector3.Distance(hookHead.position, pivot);
        if (dist < 0.3f)
        {
            if (grabbedTreasure != null)
            {
                OnTreasureCollected?.Invoke(grabbedTreasure.ScoreValue);
                Destroy(grabbedTreasure.gameObject);
                grabbedTreasure = null;
            }

            hookHead.position = pivot;
            currentState = HookState.Swinging;
        }
    }

    private void StartReeling()
    {
        currentState = HookState.Reeling;
    }

    /// Called by HookHeadTrigger when the hook head hits something
    public void OnHookHeadHitTrigger(Collider2D other)
    {
        if (currentState != HookState.Shooting) return;

        TreasureItem treasure = other.GetComponent<TreasureItem>();
        if (treasure != null && grabbedTreasure == null)
        {
            grabbedTreasure = treasure;

            Collider2D treasureCol = treasure.GetComponent<Collider2D>();
            if (treasureCol != null)
                treasureCol.enabled = false;

            StartReeling();
        }
    }

    private void RotateHookHead(Vector3 dir)
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 90f;
        hookHead.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void UpdateRopeLine()
    {
        if (ropeLine == null) return;

        ropeLine.SetPosition(0, GetPivotPosition());
        ropeLine.SetPosition(1, hookHead.position);
    }

    private Vector3 GetPivotPosition()
    {
        return pivotPoint != null ? pivotPoint.position : transform.position;
    }

    public void ResetHook()
    {
        if (grabbedTreasure != null)
        {
            Destroy(grabbedTreasure.gameObject);
            grabbedTreasure = null;
        }

        currentAngle = 0f;
        swingDirection = 1;
        currentState = HookState.Swinging;
        hookHead.position = GetPivotPosition();
    }
}
