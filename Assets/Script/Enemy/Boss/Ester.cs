using UnityEngine;

public class Ester : Boss
{
    private Player player;

    protected override void Awake()
    {
        base.Awake();

        player = FindFirstObjectByType<Player>();
    }

    protected override Vector2 GetShootDirection()
    {
        if (player == null)
            return Vector2.down;

        return (
            player.transform.position -
            transform.position
        ).normalized;
    }
}