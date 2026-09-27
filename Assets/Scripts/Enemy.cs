using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float MoveSpeed = 1;
    public float RotateSpeed = 90;
    public float MaxHealth = 100;
    public float CurrentHealth = 100;
    public PathnodesVisualizer Nodes;
    public bool Finished = false;
    private Vector3[] nodes;
    private int currentNode = 0;
    void Start()
    {
        //If Nodes is not set, return
        if (Nodes == null) return;
        nodes = Nodes.GetNodes();

        //Set position to first node, and look at second node
        transform.position = nodes[0];
        transform.LookAt(nodes[1]);
    }


    void Update()
    {
        //Currently, do nothing if we reach the end
        if(currentNode >= nodes.Length -1) return;

        //Figure out some math
        var dist = Vector3.Distance(transform.position, nodes[currentNode + 1]);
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
            var vec = nodes[currentNode + 1] - transform.position;
            vec.Normalize();
            transform.position += vec * move;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(vec, Vector3.up), 90 * Time.deltaTime);
        }
        else Finish();
    }

    void Finish()
    {
        Finished = true;
        Debug.Log($"Enemy {name} reached end!");
    }
}
