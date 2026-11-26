using UnityEngine;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class GunSword : Gun
{
    public float Range = 1f;

    public override void Fire()
    {
        SoundManager.soundName = "gun";
        SoundManager.playSound = true;

        var pos = Camera.main.transform.position + Camera.main.transform.forward * Range;
        var hits = Physics.OverlapSphere(pos, Range);
        foreach (var hh in hits)
        {
            var enemy = hh.GetComponentInParent<PhysicsEnemy>();
            if (enemy)
            {
                enemy.DealDamage(Damage);
            }
        }
    }

    public override void OnUpdate(float dt)
    {
        recoil *= 1f - dt * 20;
        recoil -= dt;
        if (recoil < 0) recoil = 0;
        transform.rotation = transform.parent.rotation;
        transform.Rotate(recoil, 0, 0, Space.Self);
    }
}
