using UnityEngine;
using static UnityEditor.PlayerSettings;

public class DynamiteProjectile : Projectile
{
    [SerializeField] private SimpleExploder SecondaryProjectile;
    [SerializeField] private GameObject explosionVFX;
    [SerializeField] private GameObject FuseVFX;
    [SerializeField] private float FuseTime = 1.0f;
    [SerializeField] private float ArcHeight = 3f;
    [SerializeField] private float ExplosionRadius = 4f;

    private bool isLit = false;
    private float fuse = 0;
    private float expire = 5;

    public override void Movement()
    {
        //Handle via physics
        if (isLit)
        {
            fuse += Time.fixedDeltaTime;
            if(fuse > FuseTime)
            {
                Detonate();
                Finished = true;
            }
        }
        expire -= Time.fixedDeltaTime;
        if (expire <= 0)
        {
            Detonate();
            Finished = true;
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (isLit) return;
        //Light the fuse
        if (!collision.collider.isTrigger)
        {
            isLit = true;
            if (FuseVFX != null)
                FuseVFX.SetActive(true);
        }
    }

    public override void OnSpawnExtra()
    {
        var start = SpawnPosition;
        var end = OriginalTargetPosition;
        var rb = GetComponent<Rigidbody>();
        var arcHeight = ArcHeight;

        var gravity = Physics.gravity.magnitude;

        var displacement = end - start;
        var horizontal = new Vector3(displacement.x, 0, displacement.z);

        var height = Mathf.Max(start.y, end.y) + arcHeight - start.y;

        var verticalVelocity = Mathf.Sqrt(2f * gravity * height);

        var timeToApex = verticalVelocity / gravity;

        var totalHeight = end.y - start.y;
        var timeToDescend = Mathf.Sqrt(2f * Mathf.Max(0, arcHeight - totalHeight) / gravity);

        var totalTime = timeToApex + timeToDescend;

        var horizontalVelocity = horizontal / totalTime;

        rb.linearVelocity = horizontalVelocity + Vector3.up * verticalVelocity;
        rb.angularVelocity = new Vector3(Random.Range(-10, 10), Random.Range(-10, 10), Random.Range(-10, 10));
    }

    void Detonate()
    {
        //Explode and toss 4 sticks of dynamite randomly
        var pos = transform.position;
        Instantiate(explosionVFX, GameManager.Singleton.transform).transform.position = pos;
        var hits = Physics.OverlapSphere(pos, ExplosionRadius);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponentInParent<PhysicsEnemy>();
            if (enemy)
            {
                enemy.DealDamage(Damage);
                enemy.AddDots(Effects);
            }
        }

        var addrot = Random.value * Mathf.PI * 2;
        for(int i = 0; i < 4; i++)
        {
            var e = Instantiate(SecondaryProjectile, GameManager.Singleton.transform);
            e.transform.position = pos;
            var rb = e.GetComponent<Rigidbody>();
            var totalrot = addrot * Mathf.PI * 0.5f * i;
            var xyz = new Vector3(Mathf.Sin(totalrot), .33f, Mathf.Cos(totalrot));
            rb.linearVelocity = xyz * 10;

            e.Damage = Damage * 0.25f;
            e.Radius = ExplosionRadius * 0.5f;
            e.Fuse = FuseTime * 0.5f;
            e.ExploVFX = explosionVFX;
        }
    }
}
