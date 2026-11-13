using UnityEngine;

[ExecuteAlways]
public class RollingBall : MonoBehaviour
{
    Vector3 lastPos;
    public float radius = 1;

    private void Awake()
    {
        lastPos = transform.position;
    }

    private void Update()
    {
        Vector3 currentPos = transform.position;
        Vector3 movement = currentPos - lastPos;
        float distance = movement.magnitude;

        if (distance > 0.0001f)
        {
            Vector3 direction = movement.normalized;
            Vector3 axis = Vector3.Cross(direction, Vector3.up).normalized;
            float angle = distance / radius * Mathf.Rad2Deg;
            transform.Rotate(axis, -angle, Space.World);
        }

        lastPos = currentPos;
    }

    private void OnTriggerEnter(Collider other)
    {
        var e = other.gameObject.GetComponentInParent<PhysicsEnemy>();
        if (e)
        {
            e.Kill();
        }
    }
}
