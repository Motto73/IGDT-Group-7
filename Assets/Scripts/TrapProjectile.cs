using UnityEngine;

public class TrapProjectile : Projectile
{
    [SerializeField] private GroundTrap Trap;

    float duration = 0;
    float _timer = 0;
    float arcHeight = 3f;

    public override void Movement()
    {
        //Update velocity
        _timer += Time.fixedDeltaTime;
        float progress = _timer / duration;
        if (progress < 1)
        {
            var start = SpawnPosition;
            var end = OriginalTargetPosition;

            //Parabolic position
            Vector3 targetPosition =
                Vector3.Lerp(start, end, progress)
                + Vector3.up * (4f * arcHeight * progress * (1f - progress));

            Velocity = (targetPosition - transform.position) / Time.fixedDeltaTime;
        }

        //First, draw a ray and see if we hit anything
        var ray = new Ray(transform.position, Velocity);
        if (Physics.Raycast(ray, out RaycastHit hit, Speed * Time.fixedDeltaTime * 2))
        {
            var enemy = hit.collider.GetComponentInParent<PhysicsEnemy>();
            //Hit enemy, deal damage and effects
            if (enemy && !pierced.Contains(enemy))
            {
                //Ignore enemy for this type of projectile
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
        {
            transform.position += Velocity * Time.fixedDeltaTime;
            transform.rotation = Quaternion.LookRotation(Velocity, Vector3.up);
        }
    }

    public override void OnSpawnExtra()
    {
        var start = SpawnPosition;
        var end = OriginalTargetPosition;
        duration = (start - end).magnitude / Speed;
    }

    public override void OnMissExtra(RaycastHit hit, TerrainSplatTest test)
    {
        var t = Instantiate(Trap);
        t.LifeTime = 60;
        t.Damage = Damage;
        t.transform.position = hit.point;
        t.transform.SetParent(GameManager.Singleton.transform);
        test.ApplySplat(TerrainSplatTest.SplatType.Poison, hit.point, 1);
    }
}
