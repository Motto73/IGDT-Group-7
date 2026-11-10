using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider))]
public class Interactable : MonoBehaviour
{
    private PhysicsEnemy physicsEnemyScript;
    private string objectType;
    
    private Turret turretScript;

    private BoxCollider box;
    

    private void Awake()
    {
        box = GetComponent<BoxCollider>();
        box.isTrigger = true;
        
    }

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
