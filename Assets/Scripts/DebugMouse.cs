using UnityEngine;
using UnityEngine.InputSystem;

public class DebugMouse : MonoBehaviour
{
    void Update()
    {
        bool printed = false;
        if (Mouse.current != null)
        {
            Vector2 d = Mouse.current.delta.ReadValue();
            if (d.sqrMagnitude > 0f) Debug.Log("InputSystem delta: " + d);
            printed = true;
        }
        try
        {
            Vector2 legacy = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            if (legacy.sqrMagnitude > 0f) Debug.Log("Legacy Input delta: " + legacy);
            printed = true;
        }
        catch { }
        if (!printed) Debug.Log("No mouse input method available");
    }
}
