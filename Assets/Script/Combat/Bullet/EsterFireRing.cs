using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EsterFireRing : MonoBehaviour
{
    [Header("Fire Ring")]
    [SerializeField] private float startRadius = 0.5f;
    [SerializeField] private float endRadius = 6f;
    [SerializeField] private float expandDuration = 2f;
    [SerializeField] private float ringThickness = 0.3f;

    [SerializeField] private int damage = 1;

    private float elapsed;
    private float currentRadius;

    private bool hasHit;

    private Player player;
    private SpriteRenderer spriteRenderer;

    private float spriteRadius;

    private void Awake()
    {
        player = FindFirstObjectByType<Player>();

        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRadius = Mathf.Max(
            0.01f,
            spriteRenderer.sprite.bounds.extents.y
        );

        currentRadius = startRadius;

        UpdateRingSize();
    }

    private void Update()
    {
        float previousRadius = currentRadius;

        elapsed += Time.deltaTime;

        float progress = Mathf.Clamp01(
            elapsed / Mathf.Max(0.01f, expandDuration)
        );

        currentRadius = Mathf.Lerp(
            startRadius,
            endRadius,
            progress
        );

        UpdateRingSize();
        CheckPlayer(previousRadius);

        if (progress >= 1f)
            Destroy(gameObject);
    }

    private void UpdateRingSize()
    {
        float scale = currentRadius / spriteRadius;

        transform.localScale = new Vector3(
            scale,
            scale,
            1f
        );
    }

    private void CheckPlayer(float previousRadius)
    {
        if (player == null || hasHit)
            return;

        float distance = Vector2.Distance(
            player.transform.position,
            transform.position
        );

        float innerRadius =
            Mathf.Min(previousRadius, currentRadius)
            * (1f - ringThickness);

        float outerRadius =
            Mathf.Max(previousRadius, currentRadius);

        if (distance >= innerRadius &&
            distance <= outerRadius)
        {
            hasHit = true;

            player.TakeDamage(damage);
        }
    }
}