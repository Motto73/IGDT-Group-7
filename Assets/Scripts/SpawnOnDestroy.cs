using UnityEngine;

public class SpawnOnDestroy : MonoBehaviour
{
    public PhysicsEnemy SpawnThis;
    public int Amount = 8;

    PhysicsEnemy target;
    private void Start()
    {
        target = GetComponent<PhysicsEnemy>();
    }

    private void OnDestroy()
    {
        for(int i = 0; i < Amount; i++)
        {
            GameManager.Singleton.AddEnemyLate(SpawnThis, target.Physicsbody.transform.position, target);
        }
    }
}
