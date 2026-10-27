using UnityEngine;

public class StupidRelayScript : MonoBehaviour
{
    public void Eated()
    {
        GetComponentInParent<PhysicsEnemy>().Eated();
    }
}
