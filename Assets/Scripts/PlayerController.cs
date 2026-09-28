using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;                               // create variable
    [SerializeField] private InputAction moveAction;
    [SerializeField] private float speed = 5f;          // SerializedField = shows private in UI without enabling other scripts to overwrite
    [SerializeField] private float jumpForce = 500f;     
    [SerializeField] private InputAction jumpAction;


    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();                             // fetch component when starts
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();           // reads keyboard
        Debug.Log(input);                                         // shows input in UI

        rb.linearVelocity = new Vector3(input.x * speed, rb.linearVelocity.y, input.y * speed);     // 

        if (jumpAction.WasPressedThisFrame())
        {
            Debug.Log("Hyppy!");
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    }


