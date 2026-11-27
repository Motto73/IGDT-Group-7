using UnityEngine;

public class GunRPG : Gun
{
    public GameObject ExploVFX;
    public float ExploRadius;
    public GameObject DisableThis;

    public override void Fire()
    {
        var m = Instantiate(mzlFlash);
        m.transform.SetParent(GameManager.Singleton.transform);
        m.transform.position = muzzle.transform.position;
        m.transform.rotation = Camera.main.transform.rotation;

        SoundManager.soundName = "gun";
        SoundManager.playSound = true;

        var hp = Camera.main.transform.position + Camera.main.transform.forward * 1000;

        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hit, 1000))
        {
            hp = hit.point;

            var splat = hit.collider.GetComponent<TerrainSplatTest>();
            //Hit terrain, draw a bullet splat
            if (splat)
                splat.ApplySplat(TerrainSplatTest.SplatType.Explosion, hit.point, ExploRadius);
            var h = Instantiate(ExploVFX);
            h.transform.SetParent(GameManager.Singleton.transform);
            h.transform.position = hit.point;
            h.transform.LookAt(h.transform.position + hit.normal);

            var pos = hp;
            Instantiate(ExploVFX, GameManager.Singleton.transform).transform.position = pos;
            var hits = Physics.OverlapSphere(pos, ExploRadius);
            foreach (var hh in hits)
            {
                var enemy = hh.GetComponentInParent<PhysicsEnemy>();
                if (enemy)
                {
                    enemy.DealDamage(Damage);
                }
                else
                {
                    var p = hh.GetComponentInParent<PlayerController>();
                    if (p) p.AddImpact((hh.transform.position - hp).normalized / Mathf.Clamp(Vector3.Distance(hh.transform.position, hp), 0.2f, 10f) * 1000);

                }
                
            }

        }
        var bc = Instantiate(bulletCube, GameManager.Singleton.transform);
        bc.transform.position = muzzle.transform.position + (hp - muzzle.transform.position) * 0.5f;
        bc.transform.LookAt(hp);
        bc.transform.localScale = new Vector3(BulletThickness, BulletThickness, (hp - muzzle.transform.position).magnitude);
        Destroy(bc, 1f / 30f);
    }

    public override void OnRecoil()
    {
        base.OnRecoil();
        DisableThis.SetActive(false);
    }

    public override void OnFireReady()
    {
        base.OnFireReady();
        DisableThis.SetActive(true);
    }
}
