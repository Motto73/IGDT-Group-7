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
        var center = target.Physicsbody.transform.position;
        for (int i = 0; i < Amount; i++)
        {
            var radius = 1f + 0.1f * Amount;
            var angle = (float)i / Amount * Mathf.PI * 2;
            var add = radius * new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            var pos = center + add;
            GameManager.Singleton.AddEnemyLate(SpawnThis, pos, target);
        }
    }
}
