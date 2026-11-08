using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// A base class for all turret projectiles. For custom projectiles, inherit this and override Movement
/// </summary>
public class Projectile : MonoBehaviour
{
    [HideInInspector] public float Speed;
    [HideInInspector] public Vector3 Velocity;
    [HideInInspector] public float Damage;
    [HideInInspector] public int Pierce;
    [HideInInspector] public PhysicsEnemy.DotInstance[] Effects;
    [HideInInspector] public bool Finished;
    [HideInInspector] public List<PhysicsEnemy> pierced = new List<PhysicsEnemy>();
    [HideInInspector] public PhysicsEnemy OriginalTarget;
    [HideInInspector] public Vector3 OriginalTargetPosition;
    [HideInInspector] public Vector3 SpawnPosition;
    [HideInInspector] public Turret Owner;


    private void FixedUpdate()
    {
        if (!GameManager.Singleton.HasGameEnded)
            Movement();
        else gameObject.SetActive(false);
    }

    public virtual void Movement()
    {
        //First, draw a ray and see if we hit anything
        var ray = new Ray(transform.position, Velocity);
        if (Physics.Raycast(ray, out RaycastHit hit, Speed * Time.fixedDeltaTime))
        {
            var enemy = hit.collider.GetComponentInParent<PhysicsEnemy>();
            //Hit enemy, deal damage and effects
            if (enemy && !pierced.Contains(enemy))
            {
                pierced.Add(enemy);
                enemy.DealDamage(Damage, hit.point, hit.normal);
                enemy.AddDots(Effects);
                OnHitExtra(hit, enemy);

                if (Pierce >= 0)
                {
                    Pierce--;
                    if (Pierce < 0)
                        Finished = true;
                }
            }
            //Hit terrain, draw a bullet splat
            if (!enemy)
            {
                var splat = hit.collider.GetComponent<TerrainSplatTest>();
                if (splat)
                {
                    OnMissExtra(hit, splat);
                    splat.ApplySplat(TerrainSplatTest.SplatType.Bullet, hit.point, 0.1f);
                    Finished = true;

                }
            }
        }

        //Move the projectile
        if (!Finished)
            transform.position += Velocity * Time.fixedDeltaTime;
    }

    public virtual void OnHitExtra(RaycastHit hit, PhysicsEnemy oghit)
    {

    }
    public virtual void OnMissExtra(RaycastHit hit, TerrainSplatTest test)
    {

    }
    public virtual void OnSpawnExtra()
    {

    }

    public void SetDirection(Vector3 direction)
    {
        Velocity = direction.normalized * Speed;
    }

    public void SetStats(float speed, float damage, int pierce, PhysicsEnemy.DotInstance[] effects, PhysicsEnemy enemy, Turret owner, Vector3 ogPos)
    {
        Speed = speed;
        Damage = damage;
        Effects = effects;
        Finished = false;
        Pierce = pierce;
        OriginalTarget = enemy;
        Owner = owner;
        OriginalTargetPosition = ogPos;
        SpawnPosition = transform.position;
        OnSpawnExtra();
    }
}
