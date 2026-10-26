using System;
using UnityEngine;

/// <summary>
/// Custom projectile used for summoning drone type stuff
/// </summary>
public class ChickenProjectile : Projectile
{
    [SerializeField] private float FlyHeight = 10;
    [SerializeField] private float FlyRadius = 1;
    [SerializeField] private float LifeTime = 6;
    [SerializeField] private float SecondaryFireInterval = 2;
    [SerializeField] private Projectile SecondaryProjectile;
    private float _timer;
    private float _timer2;
    private Vector3 target;


    public override void Movement()
    {
        //Find a target spot over the enemy target
        _timer += Time.fixedDeltaTime;
        _timer2 += Time.fixedDeltaTime;
        if (OriginalTarget != null && OriginalTarget.Physicsbody != null)
            target = OriginalTarget.Physicsbody.position;
        var targetpos = target;
        //Add offset and circle
        targetpos += new Vector3((float)Math.Sin(_timer * Speed * 0.5f) * FlyRadius, FlyHeight, (float)Math.Cos(_timer * Speed * 0.5f) * FlyRadius);

        //Move over it
        var towards = targetpos - transform.position;
        transform.position += towards.normalized * Math.Min(towards.magnitude, Speed * Time.fixedDeltaTime);
        transform.rotation = Quaternion.LookRotation(Velocity.normalized, Vector3.up);

        if (_timer > LifeTime)
            Finished = true;

        if(_timer2 > SecondaryFireInterval)
        {
            _timer2 = 0;
            FireProjectile();
        }
    }

    private void FireProjectile()
    {
        var p = Instantiate(SecondaryProjectile);
        p.transform.position = transform.position;
        p.transform.parent = GameManager.Singleton.transform;
        p.SetStats(Speed, Damage, Pierce, Effects, OriginalTarget, Owner, Vector3.zero);
        p.SetDirection(Vector3.down);
        Owner.AddProjectile(p);
    }
}
