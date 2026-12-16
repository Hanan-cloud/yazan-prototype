using UnityEngine;

public class DynamicSpriteRope : MonoBehaviour
{

    [Header("Connection Points")]
    public Transform pointA; // Anchor point (matches your sprite's pivot)
    public Transform pointB; // Target point on the other object

    [Header("Sprite Settings")]
    [Tooltip("Check this if SpriteRenderer Draw Mode is set to Tiled")]
    public bool useTiledScaling = false;

    private SpriteRenderer spriteRenderer;
    private float initialSpriteHeight;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            // Measure the unscaled vertical height of the sprite
            initialSpriteHeight = spriteRenderer.sprite.bounds.size.y;
        }
    }

    void LateUpdate()
    {
        if (pointA == null || pointB == null) return;

        // 1. Pin the rope's pivot to Point A
        transform.position = pointA.position;

        // 2. Calculate direction and adjust the Z-angle automatically
        Vector2 direction = pointB.position - pointA.position;
        transform.up = -direction.normalized; // Use -direction.normalized if pivot is Top Center

        // 3. Stretch or shorten vertically (Y-axis) to bridge the exact gap
        float distance = direction.magnitude;

        if (useTiledScaling && spriteRenderer != null)
        {
            spriteRenderer.size = new Vector2(spriteRenderer.size.x, distance);
        }
        else if (initialSpriteHeight > 0)
        {
            Vector3 newScale = transform.localScale;
            newScale.y = distance / initialSpriteHeight;
            transform.localScale = newScale;
        }
    }
}
