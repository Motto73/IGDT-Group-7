using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// The base class for physics-controlled enemies. Can be inherited and overridden for custom behavior.
/// </summary>
public class PhysicsEnemy : MonoBehaviour
{
    [Header("Physics settings")]
    [SerializeField] private float MoveSpeed = 1;
    [SerializeField] private float AnimMultiplierSpeed = 1;
    [SerializeField] private float CurrentSpeed;
    [SerializeField] private float RotateSpeed = 90;
    [SerializeField] private float PullStrength = 10;
    [Header("Stats settings")]
    public float MaxHealth = 100;
    public float CurrentHealth = 100;
    [SerializeField] private int DropsCash = 10;
    [Header("References & public stuff")]
    public PathnodesVisualizer Nodes;
    public bool Finished = false;
    public bool IsDead;
    private Vector3[] nodes;
    public int currentNode = 0;

    [SerializeField] private Transform Target;
    public Rigidbody Physicsbody;
    [SerializeField] private Transform Visual;
    [SerializeField] private SphereCollider Ball;
    [SerializeField] private Gib GibPrefab;
    [SerializeField] private GameObject OnHitPrefab;

    private float stuckTimer;
    private float stuckMaxTime = 3;
    private int stuckFails = 0;

    [SerializeField] private List<DotInstance> DotEffects = new List<DotInstance>();
    List<Material> mats = new List<Material>();
    private float dmgFlash = 0;
    private float dmgPoison = 0;
    private float dmgBleed = 0;

    private Animator animator;
    private HpBarGUI hpBar;


    void Start()
    {
        //If Nodes is not set, return
        if (Nodes == null) return;
        nodes = Nodes.GetNodes();

        //Look at second node
        Visual.LookAt(nodes[1]);

        animator = GetComponentInChildren<Animator>();
        hpBar = GetComponentInChildren<HpBarGUI>();
        if (hpBar) hpBar.gameObject.SetActive(false);

        foreach(var rend in GetComponentsInChildren<Renderer>())
        {
            mats.Add(rend.material);
        }
    }

    private void FixedUpdate()
    {
        //Every physics tick, add force to the ball to move towards target
        if(Target != null && Physicsbody != null)
        {
            Physicsbody.AddForce((Target.position - Physicsbody.position).normalized * PullStrength);
        }
    }

    void Update()
    {
        if (Finished || IsDead) return;
        if(nodes == null)
        {
            var n = GameManager.Singleton.GetNodes();
            if(n != null)
            {
                nodes = n;
                currentNode = GetClosestNode();
            }
        }

        //Update damage flash and debuff overlays
        ApplyVisuals();

        //Update the visual body
        Visual.position = Physicsbody.position;

        //Currently, do nothing if we reach the end
        if (currentNode >= nodes.Length - 1) return;

        //Update effects
        CurrentSpeed = MoveSpeed;
        for(int i = DotEffects.Count - 1; i >= 0; i--)
        {
            DotEffects[i].Update(Time.deltaTime, this);
            if (DotEffects[i].GetCompleted())
                DotEffects.RemoveAt(i);
        }

        //Figure out some math
        var dist = Vector3.Distance(Target.position, nodes[currentNode + 1]);
        var move = CurrentSpeed * Time.deltaTime;

        //If we would pass the next node, increase currentnode
        if (dist < move)
        {
            move -= dist;
            currentNode++;
            //Also clear stuck fails
            stuckFails = 0;
        }

        //Finally, move towards the next node
        if (currentNode < nodes.Length - 1)
        {
            if (Vector3.Distance(Physicsbody.position, Target.position) < 2)
            {
                var vec = nodes[currentNode + 1] - Target.position;
                vec.Normalize();
                Target.position += vec * move;
                Visual.rotation = Quaternion.RotateTowards(Visual.rotation, Quaternion.LookRotation(vec, Vector3.up), RotateSpeed * Time.deltaTime);
                stuckTimer = 0;
            }
            //Target too far from physicsbody! Stall until body reaches
            else
            {
                stuckTimer += Time.deltaTime;
                if(stuckTimer > stuckMaxTime)
                {
                    //TODO - find closest node instead of going back
                    currentNode--;
                    currentNode = Mathf.Clamp(currentNode, 0, nodes.Length - 1);

                    Target.position = Physicsbody.position;
                    stuckTimer = 0;
                    Debug.Log("Detached from target! Rerouting...");
                    stuckFails++;
                    if(stuckFails > 3)
                    {
                        //Failed to get on track 3 times. Teleport to closest node.
                        Physicsbody.position = nodes[currentNode];
                        Target.position = Physicsbody.position;
                    }
                }
            }

            //Also, animation
            if (animator)
            {
                animator.SetFloat("WalkSpeed", Physicsbody.linearVelocity.magnitude * AnimMultiplierSpeed);
            }
        }
        else Finish();
    }

    [ContextMenu("Test Finish")]
    void Finish()
    {
        Finished = true;
        Debug.Log($"Enemy {name} reached end!");
        GameManager.Singleton.ReachedEnd(this);
        //TODO Diabetus
        //Kill();
        animator.SetTrigger("Eat");
    }

    int GetClosestNode()
    {
        float dist = 1000;
        int node = 0;
        for(int i = 0; i < nodes.Length; i++)
        {
            var d = Vector3.Distance(Physicsbody.transform.position, nodes[i]);
            if (d < dist)
            {
                node = i;
                dist = d;
            }
        }
        return node;
    }

    public void Eated()
    {
        Kill();
    }

    void ApplyVisuals()
    {
        bool hasPoison = false, hasBleed = false;
        foreach (var dot in DotEffects)
        {
            if (dot.Effect == DOTEffect.Poison)
                hasPoison = true;
            if (dot.Effect == DOTEffect.Bleed)
                hasBleed = true;
        }
        dmgFlash = Mathf.Clamp01(dmgFlash - Time.deltaTime * 3);
        dmgPoison = Mathf.Clamp01(dmgPoison + Time.deltaTime * 3 * (hasPoison ? 1 : -1));
        dmgBleed = Mathf.Clamp01(dmgBleed + Time.deltaTime * 3 * (hasBleed ? 1 : -1));
        foreach (var mat in mats)
        {
            mat?.SetFloat("_DamageFlash", dmgFlash);
            mat?.SetFloat("_Poison", dmgPoison);
            mat?.SetFloat("_Bleed", dmgBleed);
        }
    }

    void Bleed(bool large = false)
    {
        var ray = new Ray(Physicsbody.position + Vector3.up * 0.1f, Vector3.down);
        if(Physics.Raycast(ray, out RaycastHit hit, 1))
        {
            var terrain = hit.collider.gameObject.GetComponent<TerrainSplatTest>();
            if (terrain != null)
            {
                if (!large)
                    terrain.ApplySplat(TerrainSplatTest.SplatType.Blood, hit.point, 1);
                else
                    terrain.AddBleeder(hit.point, .2f, 2, 1);
            }
        }
    }

    public void AddDots(DotInstance[] dots)
    {
        foreach(var dot in dots)
        {
            bool exists = false;
            foreach(var dot2 in DotEffects)
            {
                if(dot.Effect == dot2.Effect)
                {
                    dot2.Refresh(dot.Duration);
                    exists = true;
                }
            }
            if (!exists)
            {
                dot.IDK();
                DotEffects.Add(dot);
            }
        }
    }

    public void Scale(int wave)
    {
        MaxHealth *= Mathf.Pow(GameManager.Singleton.GlobalWaveScaler, wave);
        CurrentHealth = MaxHealth;
        Debug.Log($"Scaled to {Mathf.Pow(GameManager.Singleton.GlobalWaveScaler, wave)}, at wave {wave}");
    }

    public void Kill()
    {
        if (!IsDead)
        {
            Bleed(true);
            Instantiate(GibPrefab, GameManager.Singleton.transform).transform.position = Physicsbody.transform.position;
            IsDead = true;
            Destroy(gameObject);
            GameManager.Singleton.AddCash(DropsCash);
        }
    }


    public void DealDamage(float damage, Vector3 pos, Vector3 normal)
    {
        if (OnHitPrefab)
        {
            var oh = Instantiate(OnHitPrefab);
            oh.transform.position = pos;
            oh.transform.rotation = Quaternion.LookRotation(normal, Vector3.up);
        }
        DealDamage(damage);
    }

    public void DealDamage(float damage)
    {
        dmgFlash = 0.8f;
        CurrentHealth -= damage;
        if (hpBar)
        {
            hpBar.gameObject.SetActive(true);
            hpBar.SetHpRatio(1f - CurrentHealth / MaxHealth);
        }
        if(CurrentHealth <= 0)
        {
            Kill();
        }
    }

    public float GetProgress()
    {
        int min = Mathf.Clamp(currentNode - 1, 0, nodes.Length - 1);
        if (currentNode > 0)
            return currentNode;
        return currentNode + (Vector3.Distance(Physicsbody.position, nodes[min]) / Vector3.Distance(nodes[currentNode], nodes[min]));
    }

    [System.Serializable]
    public class DotInstance
    {
        public DOTEffect Effect;
        public float Duration;
        public float Strength;
        private float _timer;
        private bool IsCompleted;
        private float _effectTimer;

        public DotInstance(DOTEffect effect, float duration, float strength)
        {
            Effect = effect;
            Duration = duration;
            Strength = strength;
            _timer = 0;
            IsCompleted = false;
        }

        public void Refresh(float newDuration = -1)
        {
            if(newDuration > 0 && newDuration > Duration - _timer)
                Duration = newDuration;
            _timer = 0;
            IsCompleted = false;
        }

        public void IDK()
        {
            IsCompleted = false;
            _timer = 0;
        }

        public void Update(float dt, PhysicsEnemy enemy)
        {
            if (IsCompleted) return;
            _timer += dt;
            if(_timer >= Duration)
                IsCompleted = true;
            switch (Effect)
            {
                case DOTEffect.Poison:
                    enemy.CurrentHealth -= dt * Strength;
                    break;
                case DOTEffect.Bleed:
                    enemy.CurrentHealth -= dt * Strength * Mathf.Pow(GameManager.Singleton.GlobalWaveScaler, GameManager.Singleton.WaveCounter) * 0.5f;
                    _effectTimer += dt;
                    if (_effectTimer > 0.25)
                    {
                        enemy.Bleed();
                        _effectTimer = 0;
                    }
                    break;
                case DOTEffect.Slow:
                    enemy.CurrentSpeed -= Strength;
                    break;
            }
        }

        public bool GetCompleted()
        {
            return IsCompleted;
        }
    }

    public enum DOTEffect
    {
        Poison,
        Slow,
        Bleed
    }
}
