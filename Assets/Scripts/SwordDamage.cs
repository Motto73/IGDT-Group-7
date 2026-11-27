using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    GunSword gunSword;

    private void Start()
    {
        gunSword = GetComponentInParent<GunSword>();
    }

    public void OnSwordHit()
    {
        gunSword.SwordDamage();
    }

}
