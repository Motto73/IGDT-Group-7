using UnityEngine;

public class SimpleExploder : MonoBehaviour
{
    public float Fuse;
    public float Radius;
    public float Damage;
    public GameObject ExploVFX;

    private void FixedUpdate()
    {
        Fuse -= Time.fixedDeltaTime;
        if(Fuse < 0)
        {
            Detonate();
            Destroy(gameObject);
        }
    }

    void Detonate()
    {
        var pos = transform.position;
        Instantiate(ExploVFX, GameManager.Singleton.transform).transform.position = pos;
        var hits = Physics.OverlapSphere(pos, Radius);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponentInParent<PhysicsEnemy>();
            if (enemy)
            {
                enemy.DealDamage(Damage);
            }
        }
    }
}
