using System;
using UnityEngine;

public class ExplodingProjectile : Projectile
{
    [SerializeField] private float explosionRadius = 2;
    [SerializeField] private GameObject explosionVFX;
    public override void OnHitExtra(RaycastHit hit, PhysicsEnemy oghit)
    {
        Explode(hit.point);
    }

    public override void OnMissExtra(RaycastHit hit, TerrainSplatTest test)
    {
        Explode(hit.point);
        test.ApplySplat(TerrainSplatTest.SplatType.Explosion, hit.point, explosionRadius);
    }

    private void Explode(Vector3 pos)
    {
        Instantiate(explosionVFX, GameManager.Singleton.transform).transform.position = pos;
        var hits = Physics.OverlapSphere(pos, explosionRadius);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponentInParent<PhysicsEnemy>();
            if (enemy)
            {
                enemy.DealDamage(Damage);
                enemy.AddDots(Effects);
            }
        }
    }
}
