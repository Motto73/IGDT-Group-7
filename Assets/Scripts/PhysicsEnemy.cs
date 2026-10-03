using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor;

public class PhysicsEnemy : MonoBehaviour
{
    public float MoveSpeed = 1;
    public float CurrentSpeed;
    public float RotateSpeed = 90;
    public float PullStrength = 10;
    public float MaxHealth = 100;
    public float CurrentHealth = 100;
    public PathnodesVisualizer Nodes;
    public bool Finished = false;
    public bool IsDead;
    private Vector3[] nodes;
    private int currentNode = 0;

    public Transform Target;
    public Rigidbody Physicsbody;
    public Transform Visual;
    public SphereCollider Ball;
    public Gib GibPrefab;

    private float stuckTimer;
    private float stuckMaxTime = 3;
    private int stuckFails = 0;

    [SerializeField] private List<DotInstance> DotEffects = new List<DotInstance>();


    void Start()
    {
        //If Nodes is not set, return
        if (Nodes == null) return;
        nodes = Nodes.GetNodes();

        //Look at second node
        Visual.LookAt(nodes[1]);
    }

    private void FixedUpdate()
    {
        if(Target != null && Physicsbody != null)
        {
            Physicsbody.AddForce((Target.position - Physicsbody.position).normalized * PullStrength);
        }
    }

    void Update()
    {
        if (Finished || IsDead) return;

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
                Visual.rotation = Quaternion.RotateTowards(Visual.rotation, Quaternion.LookRotation(vec, Vector3.up), 90 * Time.deltaTime);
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
        }
        else Finish();
    }

    void Finish()
    {
        Finished = true;
        Debug.Log($"Enemy {name} reached end!");
        Kill();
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

    public void Kill()
    {
        if (!IsDead)
        {
            Bleed(true);
            Instantiate(GibPrefab).transform.position = Physicsbody.transform.position;
            IsDead = true;
            Destroy(gameObject);
        }
    }

    public float GetProgress()
    {
        return currentNode + (Vector3.Distance(Physicsbody.position, nodes[currentNode - 1]) / Vector3.Distance(nodes[currentNode], nodes[currentNode - 1]));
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
                    enemy.CurrentHealth -= dt * Strength;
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
