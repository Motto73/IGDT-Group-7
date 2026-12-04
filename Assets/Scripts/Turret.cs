using UnityEngine;
using System.Collections.Generic;
using System.Linq;


/// <summary>
/// Base class for turrets. Contains settings for projectiles, tracking, upgrades
/// </summary>
///
[RequireComponent(typeof(PlayAudio))]
public class Turret : MonoBehaviour
{
    [Header("Settings")]

    public bool IsActiveAndRealAndStuff = true;

    public string TurretName = "Default";
    public string Explanation = "Empty turret explanation";
    public int BaseValue = 300;
    public Sprite TurretSprite;
    [SerializeField] public UpgradeableStat EngageRange = new UpgradeableStat(25, 5, 3, 200, 100);
    [SerializeField] public float ProjectileSpeed = 20;
    [SerializeField] public UpgradeableStat DirectDamage = new UpgradeableStat(10, 10, 3, 200, 100);
    [SerializeField] public UpgradeableStat FireRate = new UpgradeableStat(1, .5f, 3, 200, 100);
    [SerializeField, Tooltip("-1 for infinite pierce!")] public UpgradeableStat PierceCount = new UpgradeableStat(0, 1, 2, 200, 100);
    [SerializeField] internal PhysicsEnemy.DotInstance[] Effects;
    [SerializeField] internal Projectile ProjectileTemplate;
    [SerializeField] private TurretTargetingType Targeting;
    [Header("References")]
    [SerializeField] internal Transform FirePosition;
    [SerializeField] internal Animator AnimatorRef;
    [SerializeField] internal AnimationClip FireClip;

    [HideInInspector] internal float _timer;
    private PhysicsEnemy _target;
    [HideInInspector] internal List<Projectile> _projectiles = new List<Projectile>();
    [HideInInspector] internal PlayAudio ascource;

    private void Awake()
    {
        ascource = GetComponent<PlayAudio>();
    }

    public virtual void FixedUpdate()
    {
        if (!IsActiveAndRealAndStuff) return;
        if (GameManager.Singleton != null && !GameManager.Singleton.HasGameEnded)
        {
            _timer += Time.fixedDeltaTime;
            PhysicsEnemy target = GetTarget();
            //Tracking and firing
            if(target != null)
            {
                var pos = target.Physicsbody.position;
                pos.y = transform.position.y;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(pos - transform.position, Vector3.up), 5);

                //If the turret fires faster than animation allows, adjust animation speed
                var FireInterval = 1f / FireRate.GetValue();
                if (FireInterval < FireClip.length)
                    AnimatorRef.speed = FireClip.length / FireInterval;
                else AnimatorRef.speed = 1;


                //Accumulate time, if over interval, fire!
                if (_timer >= FireInterval)
                {
                    AnimatorRef.SetTrigger("FIRE");
                    _timer = 0;
                    _target = target;
                    ascource.PlayFireAudio();
                }
            }

            //Update all projectiles
            for(int i = _projectiles.Count -1; i >= 0; i--)
            {
                var p = _projectiles[i];
                //Remove projectiles that are too far or hit something
                if(Vector3.Distance(FirePosition.position, p.transform.position) > EngageRange.GetValue() || p.Finished)
                {
                    Destroy(p.gameObject);
                    _projectiles.RemoveAt(i);
                }
            }
        }
    }

    [HideInInspector] public bool fired = false;
    //Actual event to fire is triggered from the animation
    public virtual void FireEvent()
    {
        if (!fired)
        {
            Debug.Log($"{gameObject.name} fired for the first time!");
            fired = true;
        }
        if (_target == null && _target.Physicsbody == null) return;
        var p = Instantiate(ProjectileTemplate);
        p.transform.position = FirePosition.position;
        //Take velocity into account (TODO maybe use path progress instead of current velocity, cus it can change?)
        var distance = Vector3.Distance(_target.Physicsbody.transform.position, FirePosition.position);
        var finalpos = _target.Physicsbody.transform.position + _target.Physicsbody.linearVelocity * (distance / ProjectileSpeed);
        p.transform.LookAt(finalpos);
        p.transform.parent = GameManager.Singleton.transform;
        p.SetStats(ProjectileSpeed, DirectDamage.GetValue(), (int)PierceCount.GetValue(), Effects, _target, this, finalpos);
        p.SetDirection(finalpos - FirePosition.position);
        _projectiles.Add(p);
    }

    public void AddProjectile(Projectile p)
    {
        _projectiles.Add(p);
    }

    public void ClearProjectiles()
    {
        foreach(var p in _projectiles)
        {
            Destroy(p.gameObject);
        }
        _projectiles.Clear();
    }

    public void Shuffle(GambaScene.Rarity rar)
    {
        ShuffleUpgradeable(PierceCount, rar);
        ShuffleUpgradeable(EngageRange, rar);
        ShuffleUpgradeable(DirectDamage, rar);
        ShuffleUpgradeable(FireRate, rar);
    }

    void ShuffleUpgradeable(UpgradeableStat stat, GambaScene.Rarity rar)
    {

        if (stat.MaxUpgrades > 0)
        {
            float[] chances = { 100, 0, 0, 0, 0 };

            if (rar == GambaScene.Rarity.Uncommon) chances = new float[] { 80, 20, 10, 5, 1 };
            if (rar == GambaScene.Rarity.Rare) chances = new float[] { 0, 80, 20, 10, 5 };
            if (rar == GambaScene.Rarity.Epic) chances = new float[] { 0, 0, 80, 20, 10 };
            if (rar == GambaScene.Rarity.Legendary) chances = new float[] { 0, 0, 0, 80, 20 };

            var total = 0f;
            foreach (var chance in chances) total += chance;
            var decider = Random.Range(0, total);

            int stars = 0;
            float sum = 0;
            for (int i = 0; i < chances.Length; i++)
            {
                sum += chances[i];

                if (sum > decider)
                {
                    stars = i;
                    break;
                }
            }

            stat.Stars += stars;
        }
    }

    private PhysicsEnemy GetTarget()
    {
        var enemies = GameManager.Singleton.GetEnemies();
        PhysicsEnemy target = null;
        var dist0 = EngageRange.GetValue();
        switch (Targeting)
        {
            case TurretTargetingType.Closest:
                dist0 = EngageRange.GetValue();
                foreach (var enemy in enemies)
                {
                    var d1 = Vector3.Distance(enemy.Physicsbody.position, FirePosition.position);
                    if (d1 < dist0)
                    {
                        if (HasLineOfSight(enemy))
                        {
                            target = enemy;
                            dist0 = d1;
                        }
                    }
                }
                break;
            case TurretTargetingType.Furthest:
                dist0 = 0f;
                foreach (var enemy in enemies)
                {
                    var d1 = Vector3.Distance(enemy.Physicsbody.position, FirePosition.position);
                    if (d1 > dist0 && d1 < EngageRange.GetValue())
                    {
                        if (HasLineOfSight(enemy))
                        {
                            target = enemy;
                            dist0 = d1;
                        }
                    }
                }
                break;
            case TurretTargetingType.Weakest:
                float hp0 = 10000f;
                foreach (var enemy in enemies)
                {
                    var d1 = Vector3.Distance(enemy.Physicsbody.position, FirePosition.position);
                    if (d1 < EngageRange.GetValue())
                    {
                        if (enemy.CurrentHealth < hp0 && HasLineOfSight(enemy))
                        {
                            target = enemy;
                            hp0 = enemy.CurrentHealth;
                        }
                    }
                }
                break;
            case TurretTargetingType.Strongest:
                float hp1 = 0;
                foreach (var enemy in enemies)
                {
                    var d1 = Vector3.Distance(enemy.Physicsbody.position, FirePosition.position);
                    if (d1 < EngageRange.GetValue())
                    {
                        if (enemy.CurrentHealth > hp1 && HasLineOfSight(enemy))
                        {
                            target = enemy;
                            hp0 = enemy.CurrentHealth;
                        }
                    }
                }
                break;
            case TurretTargetingType.First:
                float p0 = 0;
                foreach (var enemy in enemies)
                {
                    var d1 = Vector3.Distance(enemy.Physicsbody.position, FirePosition.position);
                    if (d1 < EngageRange.GetValue())
                    {
                        var progress = enemy.GetProgress();
                        if (progress > p0 && HasLineOfSight(enemy))
                        {
                            target = enemy;
                            p0 = progress;
                        }
                    }
                }
                break;
            case TurretTargetingType.Last:
                float p1 = 10000;
                foreach (var enemy in enemies)
                {
                    var d1 = Vector3.Distance(enemy.Physicsbody.position, FirePosition.position);
                    if (d1 < EngageRange.GetValue())
                    {
                        var progress = enemy.GetProgress();
                        if (progress < p1 && HasLineOfSight(enemy))
                        {
                            target = enemy;
                            p1 = progress;
                        }
                    }
                }
                break;
            case TurretTargetingType.Custom:
                target = GetCustomEnemy();
                break;
        }
        return target;
    }

    public float GetSellValue()
    {
        float value = 100;
        value += EngageRange.GetSellValue();
        value += DirectDamage.GetSellValue();
        value += PierceCount.GetSellValue();
        value += FireRate.GetSellValue();
        return value;
    }

    public int GetBuyValue()
    {
        return BaseValue;
    }

    public void Sell()
    {
        GameManager.Singleton.AddCash((int)GetSellValue());
        Destroy(gameObject);
    }

    public virtual PhysicsEnemy GetCustomEnemy()
    {
        Debug.LogError("Base turret has no custom targeting. Inherit and override custom targeting method");
        return null;
    }

    //bool HasLineOfSight(PhysicsEnemy enemy)
    //{
    //    var dir = enemy.Physicsbody.transform.position - FirePosition.transform.position;
    //    if(Physics.Raycast(FirePosition.position, dir, out RaycastHit hit,  dir.magnitude + 1))
    //    {
    //        var pe = hit.collider.gameObject.GetComponentInParent<PhysicsEnemy>();
    //        if (pe && pe == enemy)
    //            return true;
    //    }
    //    return false;
    //}

    bool HasLineOfSight(PhysicsEnemy enemy)
    {
        var dir = enemy.Physicsbody.transform.position - FirePosition.transform.position;
        var hits = Physics.RaycastAll(FirePosition.position, dir, dir.magnitude + 1);
        foreach(var hit in hits.OrderBy(h => h.distance))
        {
            //If we hit an enemy, and it is this enemy, return true
            var pe = hit.collider.gameObject.GetComponentInParent<PhysicsEnemy>();
            if (pe)
            {
                if (pe == enemy)
                    return true;
                //Not this specific enemy, return false
                else return false;
            }
            //Ignore triggers if they aren't enemies
            else if (hit.collider.isTrigger)
            {
                continue;
            }
            //Hit something solid, no line of sight!
            else return false;
        }
        return false;
    }

    public int GetTotalStars()
    {
        return EngageRange.Stars + DirectDamage.Stars + FireRate.Stars + PierceCount.Stars;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(FirePosition.position, EngageRange.GetValue());
    }


    enum TurretTargetingType
    {
        Closest,
        Furthest,
        Weakest,
        Strongest,
        First,
        Last,
        Custom
    }
}
