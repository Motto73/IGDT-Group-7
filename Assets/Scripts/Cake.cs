using System;
using UnityEngine;

/// <summary>
/// HEavily WIP cake
/// </summary>
public class Cake : MonoBehaviour
{
    [SerializeField] public float HP = 1000;
    private float maxHP;
    private Vector3 scale;

    void Start()
    {
        maxHP = HP;
        scale = transform.localScale;
    }

    public void DealDamage(float damage)
    {
        HP -= damage;
        transform.localScale *= 0.9f;
        transform.localScale = Mathf.InverseLerp(0, maxHP, HP) * scale;
    }

    [ContextMenu("Deal 10 damage!")]
    void Deal10()
    {
        DealDamage(10);
    }
}
