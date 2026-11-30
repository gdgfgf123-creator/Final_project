using UnityEngine;

public class IceBullet : EnemyBullet
{
    [Header("Ice Effect")]
    [SerializeField] private float slowDuration = 3f;

    [SerializeField, Range(0.1f, 1f)]
    private float slowMultiplier = 0.5f;

    protected override void OnHitPlayer(Player player)
    {
        int previousHP = player.CurrentHP;

        base.OnHitPlayer(player);

        if (player.CurrentHP >= previousHP ||
            player.CurrentHP <= 0)
            return;

        SlowStatus slow =
            player.GetComponent<SlowStatus>();

        if (slow != null)
        {
            slow.ApplySlow(
                slowDuration,
                slowMultiplier
            );
        }
    }
}