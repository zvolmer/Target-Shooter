using UnityEngine;

public class MouseLook_Legacy : MonoBehaviour
{
    public Transform playerBody;
    public float mouseSensitivity = 2f;
    float xRotation = 0f;
    public bool active = false;

    void Start()
    {
        Cursor.visible = true;
    }

    void Update()
    {
        if (!active) return;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        Transform yawTarget = playerBody ? playerBody : transform.parent;
        if (yawTarget != null) yawTarget.Rotate(Vector3.up * mouseX);
    }
}
