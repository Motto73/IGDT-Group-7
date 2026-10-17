using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Debug cam, not to be used in the actual game
/// </summary>
public class SimpleDebugFly : MonoBehaviour
{
    [SerializeField] private float Sens = 1.0f;
    [SerializeField] private float Accelerate = 1.0f;
    [SerializeField] private float MoveSpeed = 1.0f;
    [SerializeField] private float Shift = 2.5f;
    [SerializeField] private InputAction lookAction;
    [SerializeField] private InputAction moveAction;
    [SerializeField] private InputAction upDownAction;
    [SerializeField] private InputAction oldInputWasEasierToUse;

    public float MinSize = 3;
    public float MaxSize = 6;
    public float Duration = 1;

    private Transform userCam;

    private void Start()
    {
        userCam = GetComponentInChildren<Camera>().transform;
        Cursor.lockState = CursorLockMode.Locked;

        lookAction.Enable();
        moveAction.Enable();
        upDownAction.Enable();
    }

    Vector3 _vel = Vector3.zero;
    void Update()
    {
        Vector2 mouseDelta = lookAction.ReadValue<Vector2>();
        transform.Rotate(Vector3.up, mouseDelta.x * Sens);
        userCam.localEulerAngles += Vector3.right * -mouseDelta.y * Sens;

        //Movement
        var move = Vector3.zero;

        Vector2 input = moveAction.ReadValue<Vector2>();
        move = transform.forward * input.y + transform.right * input.x;
        move += transform.up * upDownAction.ReadValue<float>();

        var shift = false;

        //No input, decelerate
        if (move.magnitude < 0.01f)
        {
            _vel += -_vel.normalized * Time.deltaTime * Accelerate;
            if (_vel.magnitude < 0.01f)
                _vel = Vector2.zero;
        }
        //Accelerate
        else
        {
            var counter = 1.5f - Vector3.Dot(_vel.normalized, move.normalized);
            _vel += (shift ? 1f : Shift) * Time.deltaTime * move * Accelerate * counter;
        }

        //Cap
        if (_vel.magnitude > (shift ? MoveSpeed * Shift : MoveSpeed))
            _vel = _vel.normalized * MoveSpeed;

        transform.position += _vel;

        //Toggle cursor
        if (oldInputWasEasierToUse.ReadValue<bool>())
            Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;

        //Fire cus why not
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            var ray = new Ray(userCam.transform.position, userCam.transform.forward);
            if(Physics.Raycast(ray, out RaycastHit hit, 100))
            {
                if (hit.collider.gameObject.GetComponent<TerrainSplatTest>())
                {
                    //hit.collider.gameObject.GetComponent<TerrainSplatTest>().ApplySplat(hit.point, 5);
                    hit.collider.gameObject.GetComponent<TerrainSplatTest>().AddBleeder(hit.point, MinSize, MaxSize, Duration);
                }
            }
        }
        //Bom
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            var ray = new Ray(userCam.transform.position, userCam.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, 100))
            {
                if (hit.collider.gameObject.GetComponent<TerrainSplatTest>())
                {
                    hit.collider.gameObject.GetComponent<TerrainSplatTest>().ApplySplat(TerrainSplatTest.SplatType.Explosion, hit.point, 5); 
                }
            }
        }
    }
}
