using System.Collections.Generic;
using UnityEngine;

public class SwordWaveProjectile : Bullet
{
    [SerializeField] private float spriteAngleOffset;

    private readonly HashSet<Enemy> hitEnemies =
        new HashSet<Enemy>();

    private void Reset()
    {
        speed = 12f;
        lifeTime = 3f;
        damage = 20;
    }

    public override void SetDirection(Vector2 shootDirection)
    {
        base.SetDirection(shootDirection);

        RotateToDirection(spriteAngleOffset);
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        // ตรวจสอบโล่ป้องกันของ Victoria
        SalamanderGuardAttack guard =
            other.GetComponentInParent<SalamanderGuardAttack>();

        if (guard != null && guard.IsGuarding)
        {
            RemoveBullet();
            return;
        }

        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy == null || enemy.CurrentHP <= 0)
            return;

        // ป้องกันการสร้างดาเมจซ้ำ
        if (!hitEnemies.Add(enemy))
            return;

        enemy.TakeDamage(damage);

        // ไม่ทำลายคลื่นดาบเมื่อชนศัตรู
    }
}