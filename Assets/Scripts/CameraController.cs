

using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] float mouseSpeed = 10f;
    [SerializeField]Transform playerBody;
    float xRotation = 0f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        float x = Input.GetAxis("Mouse X") * mouseSpeed ;
        float y = Input.GetAxis("Mouse Y") * mouseSpeed ;
        xRotation -= y;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        playerBody.Rotate(Vector3.up * x);
    }
}
