using UnityEngine;

public class DeathMarkBullet : EnemyBullet
{
    protected override void OnHitPlayer(Player player)
    {
        int previousHP = player.CurrentHP;

        base.OnHitPlayer(player);

        // ไม่ติดสถานะหากโล่หรือช่วงอมตะป้องกันดาเมจได้
        if (player.CurrentHP >= previousHP ||
            player.CurrentHP <= 0)
            return;

        DeathMarkStatus mark =
            player.GetComponent<DeathMarkStatus>();

        if (mark != null)
            mark.ApplyMark();
    }
}