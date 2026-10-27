using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    private PhysicsEnemy physicsEnemyScript;
    private string objectType;
    
    private Turret turretScript;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (TryGetComponent<PhysicsEnemy>(out physicsEnemyScript))
        {
            Debug.Log($"Enemy has {physicsEnemyScript.CurrentHealth} health");
            objectType = "Enemy";
        }
        else if (TryGetComponent<Turret>(out turretScript))
        {
            objectType = "Turret";
        }
        //else if (tag == "Shop")
        //{

        //}
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }
    
}
