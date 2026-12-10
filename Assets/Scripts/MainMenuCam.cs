using UnityEngine;

public class MainMenuCam : MonoBehaviour
{
    public Transform cameraCenter;
    public float radius = 60f;
    public float height = 75f;
    public float rotationSpeed = 2f;
    public float startAngle = 180f;
    private float angle;
    void Start()
    {
        angle = startAngle;
    }

    void Update()
    {
        angle += rotationSpeed * Time.deltaTime;
        float x = Mathf.Sin(angle * Mathf.Deg2Rad) * radius;
        float z = Mathf.Cos(angle * Mathf.Deg2Rad) * radius;
        transform.position = cameraCenter.position + new Vector3(x, height, z);
        transform.LookAt(cameraCenter.position);
    }
}