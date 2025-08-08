using JetBrains.Annotations;
using UnityEngine;

public class Mouselook : MonoBehaviour
{
    public float MouseSensitivity = 150f;
    public Transform playerBody;
    float xRotation = 0f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        // Locks cursor when rotating camera
    }
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * MouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * MouseSensitivity * Time.deltaTime;
        // Time.deltaTime ensures same rotation speed regardless of framerate

        xRotation -= mouseY;
        // Prevents rotating camera past 180 degrees
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        // Quaternion is responsible for rotation in unity
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
