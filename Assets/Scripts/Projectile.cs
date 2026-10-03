using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float Speed;
    private Vector3 Velocity;
    private float Damage;
    private PhysicsEnemy.DotInstance[] Effects;
    public bool Finished;

    public void Update()
    {
        transform.position += Velocity * Time.deltaTime;
    }

    private void FixedUpdate()
    {
        var ray = new Ray(transform.position, transform.forward);
        if(Physics.Raycast(ray, out RaycastHit hit, Speed * Time.fixedDeltaTime))
        {
            var enemy = hit.collider.GetComponentInParent<PhysicsEnemy>();
            if (enemy)
            {
                enemy.CurrentHealth -= Damage;
                enemy.AddDots(Effects);
                if (enemy.CurrentHealth <= 0)
                    enemy.Kill();
                Finished = true;
            }
        }
    }

    public void SetDirection(Vector3 direction)
    {
        Velocity = direction.normalized * Speed;
    }

    public void SetStats(float speed, float damage, PhysicsEnemy.DotInstance[] effects)
    {
        Speed = speed;
        Damage = damage;
        Effects = effects;
        Finished = false;
    }
}
