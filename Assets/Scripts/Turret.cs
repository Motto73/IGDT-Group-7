using UnityEngine;

public class Turret : MonoBehaviour
{

    public float ProjectileSpeed = 20;
    public float DirectDamage = 0;
    public float FireInterval = 1;
    public GameObject ProjectilePrefab;
    public Transform FirePosition;
    public Animator AnimatorRef;
    public AnimationClip FireClip;

    private float _timer;

    public void Update()
    {
        //If the turret fires faster than animation allows, adjust animation speed
        if (FireInterval < FireClip.length)
            AnimatorRef.speed = FireClip.length / FireInterval;
        else AnimatorRef.speed = 1;

        //Accumulate time, if over interval, fire!
        _timer += Time.deltaTime;
        if(_timer >= FireInterval)
        {
            AnimatorRef.SetTrigger("FIRE");
            _timer = 0;
            Debug.Log("Fire!");
        }
    }

    public void FireEvent()
    {
        var p = Instantiate(ProjectilePrefab);
        p.transform.position = FirePosition.position;
        p.transform.rotation = FirePosition.rotation;
        if (p.GetComponentInChildren<Rigidbody>())
            p.GetComponentInChildren<Rigidbody>().linearVelocity = FirePosition.transform.up * 10;
    }

}
