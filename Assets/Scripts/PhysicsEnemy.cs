using UnityEngine;
using UnityEngine.LowLevelPhysics2D;

public class PhysicsEnemy : MonoBehaviour
{
    public float MoveSpeed = 1;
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
        //Update the visual body
        Visual.position = Physicsbody.position;

        //Currently, do nothing if we reach the end
        if (currentNode >= nodes.Length - 1) return;

        //Figure out some math
        var dist = Vector3.Distance(Target.position, nodes[currentNode + 1]);
        var move = MoveSpeed * Time.deltaTime;

        //If we would pass the next node, increase currentnode
        if (dist < move)
        {
            move -= dist;
            currentNode++;
        }

        //Finally, move towards the next node
        if (currentNode < nodes.Length - 1)
        {
            var vec = nodes[currentNode + 1] - Target.position;
            vec.Normalize();
            Target.position += vec * move;
            Visual.rotation = Quaternion.RotateTowards(Visual.rotation, Quaternion.LookRotation(vec, Vector3.up), 90 * Time.deltaTime);
        }
        else Finish();
    }

    void Finish()
    {
        Finished = true;
        Debug.Log($"Enemy {name} reached end!");
    }
}
