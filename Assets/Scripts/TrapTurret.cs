using System.Collections.Generic;
using UnityEngine;
using static Unity.VisualScripting.Member;
using static UnityEngine.GraphicsBuffer;

public class TrapTurret : Turret
{
    private Vector3 targetPos;
    public override void FixedUpdate()
    {
        if (!IsActiveAndRealAndStuff) return;
        if (GameManager.Singleton != null)
        {
            _timer += Time.fixedDeltaTime;

            //If the turret fires faster than animation allows, adjust animation speed
            var FireInterval = 1f / FireRate.GetValue();
            if (FireInterval < FireClip.length)
                AnimatorRef.speed = FireClip.length / FireInterval;
            else AnimatorRef.speed = 1;


            //Accumulate time, if over interval, fire!
            if (_timer >= FireInterval)
            {
                var pos = GetRandomTrapPosition(GameManager.Singleton.GetNodes(), FirePosition.position, EngageRange.GetValue());
                targetPos = pos;
                pos.y = transform.position.y;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(pos - transform.position, Vector3.up), 5);

                AnimatorRef.SetTrigger("FIRE");
                _timer = 0;
                ascource.PlayFireAudio();
            }


            //Update all projectiles
            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                var p = _projectiles[i];
                //Remove projectiles that are too far or hit something
                if (Vector3.Distance(FirePosition.position, p.transform.position) > EngageRange.GetValue() || p.Finished)
                {
                    Destroy(p.gameObject);
                    _projectiles.RemoveAt(i);
                }
            }
        }
    }


    Vector3 GetRandomTrapPosition(Vector3[] nodes, Vector3 turretPosition, float range)
    {
        List<(Vector3 start, Vector3 end, float length)> validSegments = new();
        float totalLength = 0f;

        // Find the parts of the path inside the turret's range.
        for (int i = 0; i < nodes.Length - 1; i++)
        {
            Vector3 a = nodes[i];
            Vector3 b = nodes[i + 1];

            // Assuming traps are placed on the ground: ignore height.
            Vector3 center = new Vector3(turretPosition.x, 0f, turretPosition.z);
            a.y = 0f;
            b.y = 0f;

            Vector3 ab = b - a;
            float lengthSquared = ab.sqrMagnitude;

            if (lengthSquared < 0.0001f)
                continue;

            // Find the portion of the segment inside a circle.
            Vector3 ac = a - center;
            float projection = Vector3.Dot(ac, ab) / lengthSquared;
            Vector3 closest = a + ab * Mathf.Clamp01(projection);

            float closestDistance = Vector3.Distance(closest, center);

            if (closestDistance > range)
                continue;

            float segmentLength = Mathf.Sqrt(lengthSquared);
            float along = Vector3.Dot(center - a, ab) / lengthSquared;
            float offset = Mathf.Sqrt(range * range - closestDistance * closestDistance)
                         / segmentLength;

            float tMin = Mathf.Max(0f, along - offset);
            float tMax = Mathf.Min(1f, along + offset);

            if (tMin >= tMax)
                continue;

            Vector3 start = Vector3.Lerp(nodes[i], nodes[i + 1], tMin);
            Vector3 end = Vector3.Lerp(nodes[i], nodes[i + 1], tMax);
            float validLength = Vector3.Distance(start, end);

            validSegments.Add((start, end, validLength));
            totalLength += validLength;
        }

        if (totalLength <= 0f)
            return turretPosition; // No path within range.

        // Choose a random point weighted by valid path length.
        float distance = Random.Range(0f, totalLength);

        foreach (var segment in validSegments)
        {
            if (distance <= segment.length)
                return Vector3.Lerp(
                    segment.start,
                    segment.end,
                    distance / segment.length
                );

            distance -= segment.length;
        }

        return validSegments[^1].end;
    }

    public override void FireEvent()
    {
        if (!fired)
        {
            Debug.Log($"{gameObject.name} fired for the first time!");
            fired = true;
        }
        var p = Instantiate(ProjectileTemplate);
        p.transform.position = FirePosition.position;
        p.transform.LookAt(p.transform.position + new Vector3(0, 1, 0));
        p.transform.parent = GameManager.Singleton.transform;
        p.SetStats(ProjectileSpeed, DirectDamage.GetValue(), (int)PierceCount.GetValue(), Effects, null, this, targetPos);
        p.SetDirection(targetPos - FirePosition.position + new Vector3(0,10,0));
        _projectiles.Add(p);
    }
}
