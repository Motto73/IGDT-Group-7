using UnityEngine;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class GunSword : Gun
{
    public float Range = 1f;
    Animator animator;
    [SerializeField] AudioClip swingAudio;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    public override void Fire()
    {
        if (animator != null && swingAudio != null)
        {
            animator.SetTrigger("Swing");
            SoundManager.PlayEffect(swingAudio, transform.position, 0.5f, priority: 50, spatBlend: 0.2f);
        }
        
        
    }

    public void SwordDamage()
    {
        var pos = Camera.main.transform.position + Camera.main.transform.forward * Range;
        var hits = Physics.OverlapSphere(pos, Range);
        foreach (var hh in hits)
        {
            var enemy = hh.GetComponentInParent<PhysicsEnemy>();
            if (enemy)
            {
                enemy.DealDamage(Damage);
            }
        }
    }

    public override void OnUpdate(float dt)
    {
        //recoil *= 1f - dt * 20;
        recoil = 0;
        //recoil -= dt;
        //if (recoil < 0) recoil = 0;
        //transform.rotation = transform.parent.rotation;
        //transform.Rotate(recoil, 0, 0, Space.Self);
    }
}
