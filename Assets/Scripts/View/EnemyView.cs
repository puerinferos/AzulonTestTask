using Runtime;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class EnemyView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private SpriteRenderer enemySpriteRenderer;

    [Header("World Health Bar")]
    [SerializeField] private Transform healthBarRoot;
    [SerializeField] private SpriteRenderer healthBarBackground;
    [SerializeField] private SpriteRenderer healthBarFill;
    [SerializeField] private Vector3 healthBarOffset = new(0f, 1.1f, 0f);
    [SerializeField] private Vector2 healthBarSize = new(1.2f, 0.12f);
    [SerializeField] private Color backgroundColor = new(0.15f, 0.05f, 0.05f, 1f);
    [SerializeField] private Color fillColor = new(0.85f, 0.1f, 0.1f, 1f);

    private static Sprite sharedBarSprite;

    public event Action Clicked;

    private void Awake()
    {
        if (enemySpriteRenderer == null)
            enemySpriteRenderer = GetComponent<SpriteRenderer>();

        EnsureCollider();
        EnsurePhysicsRaycaster();
        EnsureHealthBar();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Clicked?.Invoke();
    }

    public void Show(EnemyModel enemy)
    {
        if (enemy == null)
            return;

        Sprite icon = enemy.Definition.Icon;

        if (enemySpriteRenderer != null)
            enemySpriteRenderer.sprite = icon;

        RefreshCollider();
        RefreshHealth(enemy);
    }

    public void RefreshHealth(EnemyModel enemy)
    {
        if (enemy == null)
            return;

        EnsureHealthBar();

        if (healthBarFill == null)
            return;

        float normalizedHealth = Mathf.Clamp01(enemy.CurrentHealth / (float)enemy.MaxHealth);
        healthBarFill.transform.localScale = new Vector3(
            healthBarSize.x * normalizedHealth,
            healthBarSize.y,
            1f);
    }

    private void EnsureHealthBar()
    {
        if (sharedBarSprite == null)
            sharedBarSprite = CreateBarSprite();

        if (healthBarRoot == null)
        {
            GameObject root = new GameObject("HealthBar");
            root.transform.SetParent(transform, false);
            root.transform.localPosition = healthBarOffset;
            healthBarRoot = root.transform;
        }

        if (healthBarBackground == null)
        {
            healthBarBackground = CreateHealthBarRenderer(
                "Background",
                backgroundColor,
                0);
        }

        if (healthBarFill == null)
        {
            healthBarFill = CreateHealthBarRenderer(
                "Fill",
                fillColor,
                1);
        }

        Vector3 leftAlignedPosition = new Vector3(
            -healthBarSize.x * 0.5f,
            0f,
            0f);

        healthBarBackground.transform.localPosition = leftAlignedPosition;
        healthBarBackground.transform.localScale = new Vector3(
            healthBarSize.x,
            healthBarSize.y,
            1f);

        healthBarFill.transform.localPosition = new Vector3(
            leftAlignedPosition.x,
            leftAlignedPosition.y,
            -0.01f);

        healthBarFill.transform.localScale = new Vector3(
            healthBarSize.x,
            healthBarSize.y,
            1f);
    }

    private SpriteRenderer CreateHealthBarRenderer(
        string objectName,
        Color color,
        int sortingOrderOffset)
    {
        GameObject bar = new GameObject(objectName);
        bar.transform.SetParent(healthBarRoot, false);

        SpriteRenderer renderer = bar.AddComponent<SpriteRenderer>();
        renderer.sprite = sharedBarSprite;
        renderer.color = color;

        if (enemySpriteRenderer != null)
        {
            renderer.sortingLayerID = enemySpriteRenderer.sortingLayerID;
            renderer.sortingOrder = enemySpriteRenderer.sortingOrder + sortingOrderOffset + 1;
        }

        return renderer;
    }

    private void EnsureCollider()
    {
        if (GetComponent<Collider2D>() != null)
            return;

        gameObject.AddComponent<BoxCollider2D>();
        RefreshCollider();
    }

    private void RefreshCollider()
    {
        BoxCollider2D collider = GetComponent<BoxCollider2D>();

        if (collider == null)
            return;

        if (enemySpriteRenderer == null || enemySpriteRenderer.sprite == null)
            return;

        collider.size = enemySpriteRenderer.sprite.bounds.size;
        collider.offset = enemySpriteRenderer.sprite.bounds.center;
    }

    private void EnsurePhysicsRaycaster()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        if (mainCamera.GetComponent<Physics2DRaycaster>() == null)
            mainCamera.gameObject.AddComponent<Physics2DRaycaster>();
    }

    private static Sprite CreateBarSprite()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0f, 0f, 1f, 1f),
            new Vector2(0f, 0.5f),
            1f);
    }
}
