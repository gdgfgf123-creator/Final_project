using System.Collections;
using UnityEngine;

public class BelleAttack : BossAttack
{
    public enum AttackType
    {
        DeathSkull,
        MagicSpear,
        FallingBlades,
        DarkVortex,
        ReaperSlash,
        Blink,
        MagicBeam
    }

    [Header("Attack Settings")]
    [SerializeField] private AttackType attackType;
    [SerializeField] private EnemyBullet projectilePrefab;
    [SerializeField] private Transform firePoint;

    [SerializeField, Min(1)] private int bulletCount = 12;
    [SerializeField, Min(1)] private int repeatCount = 3;
    [SerializeField] private float attackInterval = 0.3f;
    [SerializeField] private float spreadAngle = 90f;

    [Header("Falling Blades")]
    [SerializeField] private float rainWidth = 4f;
    [SerializeField] private float rainHeight = 6f;

    [Header("Dark Vortex")]
    [SerializeField] private float spiralAngle = 25f;

    [Header("Blink")]
    [SerializeField] private Transform[] blinkPoints;
    [SerializeField] private float blinkDelay = 0.5f;

    [Header("Magic Beam")]
    [SerializeField] private float beamChargeTime = 0.8f;

    private Player player;
    private Boss currentBoss;

    public override IEnumerator Execute(Boss boss)
    {
        if (boss == null)
            yield break;

        if (attackType != AttackType.Blink &&
            projectilePrefab == null)
            yield break;

        currentBoss = boss;
        player = FindFirstObjectByType<Player>();

        switch (attackType)
        {
            case AttackType.DeathSkull:
                yield return ShootRing(10f);
                break;

            case AttackType.MagicSpear:
                yield return ShootFanAttack();
                break;

            case AttackType.FallingBlades:
                yield return FallingBlades();
                break;

            case AttackType.DarkVortex:
                yield return ShootRing(spiralAngle);
                break;

            case AttackType.ReaperSlash:
                yield return ShootFanAttack();
                break;

            case AttackType.Blink:
                yield return Blink();
                break;

            case AttackType.MagicBeam:
                yield return MagicBeam();
                break;
        }
    }

    private Vector3 FirePosition =>
        firePoint != null
            ? firePoint.position
            : currentBoss.transform.position;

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

    private IEnumerator ShootRing(float rotationStep)
    {
        for (int wave = 0; wave < repeatCount; wave++)
        {
            float rotation = wave * rotationStep;

            for (int i = 0; i < bulletCount; i++)
            {
                float angle =
                    360f / bulletCount * i + rotation;

                Vector2 direction =
                    Quaternion.Euler(0f, 0f, angle) *
                    Vector2.up;

                SpawnBullet(FirePosition, direction);
            }

            yield return new WaitForSeconds(attackInterval);
        }
    }

    private IEnumerator ShootFanAttack()
    {
        for (int wave = 0; wave < repeatCount; wave++)
        {
            ShootBelleFan(
                GetPlayerDirection(),
                bulletCount,
                spreadAngle
            );

            yield return new WaitForSeconds(attackInterval);
        }
    }

    private IEnumerator FallingBlades()
    {
        for (int wave = 0; wave < repeatCount; wave++)
        {
            if (player == null)
                yield break;

            Vector3 center = player.transform.position;

            for (int i = 0; i < bulletCount; i++)
            {
                float x = Random.Range(
                    -rainWidth / 2f,
                    rainWidth / 2f
                );

                Vector3 spawnPosition = new Vector3(
                    center.x + x,
                    center.y + rainHeight,
                    FirePosition.z
                );

                SpawnBullet(
                    spawnPosition,
                    Vector2.down
                );
            }

            yield return new WaitForSeconds(attackInterval);
        }
    }

    private IEnumerator Blink()
    {
        if (currentBoss == null ||
            blinkPoints == null ||
            blinkPoints.Length == 0)
            yield break;

        BelleBlinkEffect blinkEffect =
            currentBoss.GetComponent<BelleBlinkEffect>();

        if (blinkEffect == null)
        {
            Debug.LogWarning("Belle Blink Effect is missing.");
            yield break;
        }

        int previousIndex = -1;

        for (int i = 0; i < repeatCount; i++)
        {
            if (currentBoss == null)
                yield break;

            int index = Random.Range(0, blinkPoints.Length);

            // ป้องกันวาร์ปไปจุดเดิมติดกัน
            if (blinkPoints.Length > 1 &&
                index == previousIndex)
            {
                index = (index + 1) % blinkPoints.Length;
            }

            Transform point = blinkPoints[index];

            if (point == null)
                continue;

            // หายตัวและปรากฏตัวพร้อม Effect
            yield return blinkEffect.PlayBlink(point.position);

            previousIndex = index;

            yield return new WaitForSeconds(blinkDelay);
        }
    }

    private IEnumerator MagicBeam()
    {
        for (int wave = 0; wave < repeatCount; wave++)
        {
            yield return new WaitForSeconds(beamChargeTime);

            ShootBelleFan(
                GetPlayerDirection(),
                bulletCount,
                spreadAngle
            );

            yield return new WaitForSeconds(attackInterval);
        }
    }

    private void ShootBelleFan(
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
        EnemyBullet bullet = Instantiate(
            projectilePrefab,
            position,
            Quaternion.identity
        );

        bullet.SetDirection(direction.normalized);
    }
}