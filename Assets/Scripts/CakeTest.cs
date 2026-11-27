using UnityEngine;

public class CakeTest : MonoBehaviour
{
    CakeController cake;
    private float maxHP = 200;
    private float HP;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cake = GameObject.FindAnyObjectByType<CakeController>();
        HP = maxHP;
        //cake.AssignPieceHealths(maxHP);

        InvokeRepeating("EatCake", 1, 1);
    }

    private void EatCake()
    {
        Debug.Log("Eating cake for testing");
        float dmg = 5;
        HP -= dmg;
        cake.UpdateState(dmg, HP, maxHP);
    }


}
