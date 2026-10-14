using UnityEngine;
using System.Collections.Generic;

public class Projectile : MonoBehaviour
{
    private float Speed;
    private Vector3 Velocity;
    private float Damage;
    private int Pierce;
    private PhysicsEnemy.DotInstance[] Effects;
    public bool Finished;
    private List<PhysicsEnemy> pierced = new List<PhysicsEnemy>();

    public void Update()
    {
        transform.position += Velocity * Time.deltaTime;
    }

    private void FixedUpdate()
    {
        var ray = new Ray(transform.position, transform.forward);
        if(Physics.Raycast(ray, out RaycastHit hit, Speed * Time.fixedDeltaTime))
        {
            var enemy = hit.collider.GetComponentInParent<PhysicsEnemy>();
            if (enemy && !pierced.Contains(enemy))
            {
                pierced.Add(enemy);
                enemy.DealDamage(Damage, hit.point, hit.normal);
                enemy.AddDots(Effects);

                if (Pierce >= 0)
                {
                    Pierce--;
                    if (Pierce < 0)
                        Finished = true;
                }
            }
            if (!enemy)
            {
                var splat = hit.collider.GetComponent<TerrainSplatTest>();
                if (splat)
                {
                    splat.ApplySplat(TerrainSplatTest.SplatType.Bullet, hit.point, 0.1f);
                    Finished = true;

                }
            }
        }
    }

    public void SetDirection(Vector3 direction)
    {
        Velocity = direction.normalized * Speed;
    }

    public void SetStats(float speed, float damage, int pierce, PhysicsEnemy.DotInstance[] effects)
    {
        Speed = speed;
        Damage = damage;
        Effects = effects;
        Finished = false;
        Pierce = pierce;
    }
}
