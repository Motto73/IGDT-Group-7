using System.Collections.Generic;
using UnityEngine;

public class Lightning : Projectile
{
    [SerializeField] float lifetime = 0.5f;
    [SerializeField] private GameObject HitVFX;
    [SerializeField] private GameObject BeamVFX;
    List<PhysicsEnemy> hit = new List<PhysicsEnemy>();
    List<Transform> shrink = new List<Transform>();

    private int objectcount = 0;

    public override void Movement()
    {
        lifetime -= Time.fixedDeltaTime;
        if(lifetime <= 0)
        {
            Finished = true;
        }
        foreach(var s in shrink)
        {
            if(s != null)
            {
                var og = s.localScale;
                var scaler = 0.9f;
                s.localScale = new Vector3(og.x * scaler, og.y * scaler, og.z);
            }
        }
    }

    public override void OnSpawnExtra()
    {
        var start = SpawnPosition;
        var end = OriginalTargetPosition;
        var bounces = Pierce;

        var enemies = GameManager.Singleton.GetEnemies();

        Instantiate(HitVFX, GameManager.Singleton.transform).transform.position = start;
        Instantiate(HitVFX, GameManager.Singleton.transform).transform.position = end;

        //First, deal damage to the closest enemy near end
        var enemy0 = closestEnemy(enemies, end, 10);
        addVFX(start, enemy0.Physicsbody.transform.position);
        enemy0.DealDamage(Damage);
        enemy0.AddDots(Effects);
        hit.Add(enemy0);

        //Then, up to bounces times, hit nearby enemies
        for (int i = 0; i < bounces; i++)
        {
            var e = closestEnemy(enemies, end, 6);
            if (e)
            {
                e.DealDamage(Damage);
                e.AddDots(Effects);
                addVFX(end, e.Physicsbody.transform.position);
                end = e.Physicsbody.transform.position;
                hit.Add(e);
                Instantiate(HitVFX, GameManager.Singleton.transform).transform.position = end;
            }
            else break;
        }
    }

    //Returns closest enemy to pos, up to max distance and if enemy is not hit before
    PhysicsEnemy closestEnemy(PhysicsEnemy[] enemies, Vector3 pos, float max)
    {
        var dist = max;
        PhysicsEnemy e = null;
        foreach(var enemy  in enemies)
        {
            if (hit.Contains(enemy)) continue;
            var d = Vector3.Distance(enemy.Physicsbody.transform.position, pos);
            if (d < dist && d < max)
            {
                dist = d;
                e = enemy;
            }
        }
        return e;
    }


    void addVFX(Vector3 from, Vector3 to)
    {
        float segmentsLenght = 0.5f;
        var fromto = to - from;
        float segments = Mathf.Floor(fromto.magnitude / segmentsLenght);
        var start = from + (fromto / segments);
        for (int i = 0; i < segments; i++)
        {
            var end = from + (fromto / segments) * (i + 1);
            end += new Vector3(Random.Range(-segmentsLenght, segmentsLenght), Random.Range(-segmentsLenght, segmentsLenght), Random.Range(-segmentsLenght, segmentsLenght));
            var bc = BoxFromTo(BeamVFX, start, end, 0.1f - objectcount * 0.004f);
            shrink.Add(bc.transform);
            Destroy(bc, lifetime + objectcount * 0.01f);
            start = end;
            objectcount++;
        }
    }

    GameObject BoxFromTo(GameObject box, Vector3 from, Vector3 to, float thickness)
    {
        var bc = Instantiate(BeamVFX, GameManager.Singleton.transform);
        bc.transform.position = from + (to - from) * 0.5f;
        bc.transform.LookAt(to);
        bc.transform.localScale = new Vector3(thickness, thickness, (to - from).magnitude);
        return bc;
    }
}
