using UnityEngine;

/// <summary>
/// A giblet is a physicsobject that can stain terrain and deletes itself after a while.
/// </summary>
public class Giblet : MonoBehaviour
{
    private float _timer;
    private float decayTime;

    public void Init(float time)
    {
        decayTime = time;
    }

    public void FixedUpdate()
    {
        _timer += Time.fixedDeltaTime;
        if(_timer > decayTime)
            Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        var splat = collision.gameObject.GetComponent<TerrainSplatTest>();
        if (splat)
        {
            splat.ApplySplat(TerrainSplatTest.SplatType.Blood, collision.GetContact(0).point, 0.5f);
        }
    }
}
