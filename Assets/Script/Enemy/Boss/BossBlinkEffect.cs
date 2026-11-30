using System.Collections;
using UnityEngine;

public class BelleBlinkEffect : MonoBehaviour
{
    [Header("Blink Visual")]
    [SerializeField] private SpriteRenderer bossSprite;
    [SerializeField] private GameObject blinkEffectPrefab;

    [Header("Timing")]
    [SerializeField] private float disappearDelay = 0.1f;
    [SerializeField] private float disappearDuration = 0.25f;
    [SerializeField] private float effectLifeTime = 0.4f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (bossSprite == null)
            bossSprite = GetComponentInChildren<SpriteRenderer>();
    }

    public IEnumerator PlayBlink(Vector2 destination)
    {
        SpawnEffect(transform.position);

        yield return new WaitForSeconds(disappearDelay);

        if (bossSprite != null)
            bossSprite.enabled = false;

        yield return new WaitForSeconds(disappearDuration);

        Vector3 newPosition = new Vector3(
            destination.x,
            destination.y,
            transform.position.z
        );

        if (rb != null)
            rb.position = destination;
        else
            transform.position = newPosition;

        SpawnEffect(newPosition);

        if (bossSprite != null)
            bossSprite.enabled = true;
    }

    private void SpawnEffect(Vector3 position)
    {
        if (blinkEffectPrefab == null)
            return;

        GameObject effect = Instantiate(
            blinkEffectPrefab,
            position,
            Quaternion.identity
        );

        Destroy(effect, effectLifeTime);
    }

    private void OnDisable()
    {
        if (bossSprite != null)
            bossSprite.enabled = true;
    }
}