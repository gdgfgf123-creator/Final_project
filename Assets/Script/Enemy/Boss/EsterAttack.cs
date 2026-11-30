using System.Collections;
using UnityEngine;

public class EsterAttack : BossAttack
{
    public enum AttackType
    {
        FireMagic,
        IceMagic,
        LightningMagic,
        WindMagic,
        Blink,
        IceWall,
        ThunderStrike,
        WindDash
    }
    
    [Header("Attack Settings")]
    [SerializeField] private AttackType attackType;
    [SerializeField] private EnemyBullet projectilePrefab;
    [SerializeField] private Transform firePoint;

    [SerializeField, Min(1)] private int bulletCount = 7;
    [SerializeField, Min(1)] private int repeatCount = 3;
    [SerializeField] private float attackInterval = 0.3f;
    [SerializeField] private float spreadAngle = 90f;

    [Header("Fire Ring")]
    [SerializeField] private EsterFireRing fireRingPrefab;

    [Header("Fire Magic")]
    [SerializeField] private float rotationStep = 25f;

    [Header("Ice Wall")]
    [SerializeField] private GameObject iceWallPrefab;
    [SerializeField] private float wallDuration = 4f;
    [SerializeField] private float wallDistance = 1.5f;

    [Header("Lightning Magic")]
    [SerializeField] private float chargeTime = 0.8f;

    [Header("Thunder Strike")]
    [SerializeField] private GameObject warningPrefab;
    [SerializeField] private GameObject thunderPrefab;
    [SerializeField] private float warningDuration = 1f;
    [SerializeField] private float thunderRadius = 0.8f;
    [SerializeField] private float thunderLifeTime = 0.4f;
    [SerializeField] private int thunderDamage = 1;

    [Header("Wind Dash")]
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private GameObject windDashEffectPrefab;
    [SerializeField] private float dashEffectLifeTime = 0.3f;
    [Header("Blink")]
    [SerializeField] private Transform[] blinkPoints;
    [SerializeField] private float blinkDelay = 0.5f;

    private Boss currentBoss;
    private Player player;

    private Vector3 FirePosition =>
        firePoint != null
            ? firePoint.position
            : currentBoss.transform.position;

    public override IEnumerator Execute(Boss boss)
    {
        if (boss == null)
            yield break;

        currentBoss = boss;
        player = FindFirstObjectByType<Player>();

        switch (attackType)
        {
            case AttackType.FireMagic:
                yield return FireMagic();
                break;

            case AttackType.IceMagic:
                yield return ShootFanAttack();
                break;

            case AttackType.LightningMagic:
                yield return LightningMagic();
                break;

            case AttackType.WindMagic:
                yield return ShootFanAttack();
                break;

            case AttackType.Blink:
                yield return Blink();
                break;

            case AttackType.IceWall:
                yield return IceWall();
                break;

            case AttackType.ThunderStrike:
                yield return ThunderStrike();
                break;

            case AttackType.WindDash:
                yield return WindDash();
                break;
        }
    }

    private Vector2 GetPlayerDirection()
    {
        if (player == null)
            return Vector2.down;

        Vector2 direction =
            player.transform.position - FirePosition;

        return direction.sqrMagnitude > 0.001f
            ? direction.normalized
            : Vector2.down;
    }

    // Skill 1: «ß·À«π‰ø°√–®“¬ÕÕ°®“°µ—«∫Õ 

    private IEnumerator FireMagic()
    {
        if (fireRingPrefab == null)
            yield break;

        for (int i = 0; i < repeatCount; i++)
        {
            if (currentBoss == null)
                yield break;

            Instantiate(
                fireRingPrefab,
                currentBoss.transform.position,
                Quaternion.identity
            );

            yield return new WaitForSeconds(
                attackInterval
            );
        }
    }

    // Skill 2 ·≈– Skill 4: „∫¡’¥πÈ”·¢Áß·≈–„∫¡’¥≈¡

    private IEnumerator ShootFanAttack()
    {
        if (projectilePrefab == null)
            yield break;

        for (int wave = 0; wave < repeatCount; wave++)
        {
            if (currentBoss == null)
                yield break;

            ShootElementFan(
                GetPlayerDirection(),
                bulletCount,
                spreadAngle
            );

            yield return new WaitForSeconds(
                attackInterval
            );
        }
    }

    // Skill 3: §≈◊Ëπ “¬øÈ“

    private IEnumerator LightningMagic()
    {
        if (projectilePrefab == null)
            yield break;

        for (int wave = 0; wave < repeatCount; wave++)
        {
            yield return new WaitForSeconds(chargeTime);

            if (currentBoss == null)
                yield break;

            ShootElementFan(
                GetPlayerDirection(),
                bulletCount,
                spreadAngle
            );

            yield return new WaitForSeconds(
                attackInterval
            );
        }
    }

    // Skill 5: «“√Ïª

    private IEnumerator Blink()
    {
        if (currentBoss == null ||
            blinkPoints == null ||
            blinkPoints.Length == 0)
            yield break;

        BelleBlinkEffect blinkEffect =
            currentBoss.GetComponent<BelleBlinkEffect>();

        if (blinkEffect == null)
            yield break;

        int previousIndex = -1;

        for (int i = 0; i < repeatCount; i++)
        {
            if (currentBoss == null)
                yield break;

            int index = GetPositionIndex(previousIndex);

            Transform point = blinkPoints[index];

            if (point == null)
                continue;

            yield return blinkEffect.PlayBlink(point.position);

            previousIndex = index;

            yield return new WaitForSeconds(blinkDelay);
        }
    }

    // Skill 6: °”·æßπÈ”·¢Áß

    private IEnumerator IceWall()
    {
        if (iceWallPrefab == null || player == null)
            yield break;

        Vector3 center = player.transform.position;

        Vector3 left = center +
            Vector3.left * wallDistance;

        Vector3 right = center +
            Vector3.right * wallDistance;

        GameObject leftWall = Instantiate(
            iceWallPrefab,
            left,
            Quaternion.identity
        );

        GameObject rightWall = Instantiate(
            iceWallPrefab,
            right,
            Quaternion.identity
        );

        Destroy(leftWall, wallDuration);
        Destroy(rightWall, wallDuration);

        yield return new WaitForSeconds(attackInterval);
    }

    // Skill 7:  “¬øÈ“ºË“®“°∑ÈÕßøÈ“

    private IEnumerator ThunderStrike()
    {
        for (int wave = 0; wave < repeatCount; wave++)
        {
            if (player == null || currentBoss == null)
                yield break;

            Vector3 strikePosition =
                player.transform.position;

            if (warningPrefab != null)
            {
                GameObject warning = Instantiate(
                    warningPrefab,
                    strikePosition,
                    Quaternion.identity
                );

                Destroy(warning, warningDuration);
            }

            yield return new WaitForSeconds(
                warningDuration
            );

            if (currentBoss == null)
                yield break;

            if (thunderPrefab != null)
            {
                GameObject thunder = Instantiate(
                    thunderPrefab,
                    strikePosition,
                    Quaternion.identity
                );

                Destroy(thunder, thunderLifeTime);
            }

            if (player != null &&
                player.gameObject.activeInHierarchy)
            {
                float distance = Vector2.Distance(
                    player.transform.position,
                    strikePosition
                );

                if (distance <= thunderRadius)
                    player.TakeDamage(thunderDamage);
            }

            yield return new WaitForSeconds(
                attackInterval
            );
        }
    }

    // Skill 8: ‡§≈◊ËÕπ∑’Ë¥È«¬‡«∑¡πµ√Ï≈¡

    private IEnumerator WindDash()
    {
        if (currentBoss == null ||
            blinkPoints == null ||
            blinkPoints.Length == 0)
            yield break;

        int previousIndex = -1;

        for (int i = 0; i < repeatCount; i++)
        {
            if (currentBoss == null)
                yield break;

            int index = GetPositionIndex(previousIndex);

            Transform point = blinkPoints[index];

            if (point == null)
                continue;

            Vector2 start = currentBoss.transform.position;
            Vector2 target = point.position;

            SpawnDashEffect(start, target);

            float elapsed = 0f;

            while (elapsed < dashDuration)
            {
                if (currentBoss == null)
                    yield break;

                elapsed += Time.fixedDeltaTime;

                float progress = Mathf.Clamp01(
                    elapsed / dashDuration
                );

                Vector2 position = Vector2.Lerp(
                    start,
                    target,
                    progress
                );

                MoveBoss(position);

                yield return new WaitForFixedUpdate();
            }

            MoveBoss(target);

            previousIndex = index;

            yield return new WaitForSeconds(attackInterval);
        }
    }
    private void SpawnDashEffect(Vector2 start, Vector2 target)
    {
        if (windDashEffectPrefab == null || currentBoss == null)
            return;

        Vector2 direction = target - start;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        GameObject effect = Instantiate(
            windDashEffectPrefab,
            currentBoss.transform.position,
            Quaternion.Euler(0f, 0f, angle)
        );

        Destroy(effect, dashEffectLifeTime);
    }

    private int GetPositionIndex(int previousIndex)
    {
        int index = Random.Range(0, blinkPoints.Length);

        if (blinkPoints.Length > 1 &&
            index == previousIndex)
        {
            index = (index + 1) % blinkPoints.Length;
        }

        return index;
    }

    private void MoveBoss(Vector2 position)
    {
        if (currentBoss == null)
            return;

        Rigidbody2D rb =
            currentBoss.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.position = position;
        }
        else
        {
            currentBoss.transform.position =
                new Vector3(
                    position.x,
                    position.y,
                    currentBoss.transform.position.z
                );
        }
    }

    private void ShootElementFan(
        Vector2 center,
        int count,
        float spread)
    {
        count = Mathf.Max(1, count);

        for (int i = 0; i < count; i++)
        {
            float angle = count > 1
                ? Mathf.Lerp(
                    -spread / 2f,
                    spread / 2f,
                    (float)i / (count - 1)
                )
                : 0f;

            Vector2 direction =
                Quaternion.Euler(0f, 0f, angle) *
                center;

            SpawnBullet(FirePosition, direction);
        }
    }

    private void SpawnBullet(
        Vector3 position,
        Vector2 direction)
    {
        if (projectilePrefab == null)
            return;

        EnemyBullet bullet = Instantiate(
            projectilePrefab,
            position,
            Quaternion.identity
        );

        bullet.SetDirection(direction.normalized);
    }
}