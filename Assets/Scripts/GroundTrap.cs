using UnityEngine;

public class GroundTrap : MonoBehaviour
{
    public float LifeTime = 10;
    public float Damage;

    private void Start()
    {
        Destroy(gameObject, LifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        var e = other.gameObject.GetComponentInParent<PhysicsEnemy>();
        if (e)
        {
            e.DealDamage(Damage);
        }
    }

}
