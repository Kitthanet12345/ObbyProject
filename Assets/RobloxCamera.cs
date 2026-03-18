using UnityEngine;

public class RobloxCamera : MonoBehaviour
{
    public Transform player; // ลาก Player มาใส่ช่องนี้
    public float mouseSensitivity = 200f;

    private float xRotation = 0f;
    private float yRotation = 0f;
    private bool isShiftLocked = false; 

    void LateUpdate()
    {
        // 1. ตามติดตัวละคร
        transform.position = player.position + new Vector3(0, 1.5f, 0);

        // 2. ระบบ Shift-Lock
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            isShiftLocked = !isShiftLocked;
            if (isShiftLocked)
            {
                Cursor.lockState = CursorLockMode.Locked; 
                yRotation = player.eulerAngles.y; 
            }
            else Cursor.lockState = CursorLockMode.None; 
        }

        // 3. หมุนกล้อง
        if (isShiftLocked || Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            yRotation += mouseX; 
            xRotation -= mouseY; 
            xRotation = Mathf.Clamp(xRotation, -90f, 90f); 
        }

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);

        // 4. หันหน้าตัวละครตามกล้อง (ตอนล็อคจอ)
        if (isShiftLocked) player.rotation = Quaternion.Euler(0f, yRotation, 0f);
    }
}