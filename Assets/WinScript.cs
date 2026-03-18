using UnityEngine;

public class WinScript : MonoBehaviour
{
    [Header("ลากข้อความ WinText จากหน้าต่าง Hierarchy มาใส่ช่องนี้")]
    public GameObject winTextObject; 

    void Start()
    {
        // ตอนเริ่มเกม ให้ซ่อนข้อความเอาไว้ก่อน
        if (winTextObject != null)
        {
            winTextObject.SetActive(false);
        }
    }

    // เมื่อมีคนเดินทะลุเข้ามาในแท่นนี้
    void OnTriggerEnter(Collider other)
    {
        // เช็คว่าคนนั้นมีป้ายชื่อ Player หรือไม่
        if (other.CompareTag("Player"))
        {
            // ถ้าใช่ ให้เปิดโชว์ข้อความขึ้นมา!
            if (winTextObject != null)
            {
                winTextObject.SetActive(true);
            }
            Debug.Log("ผู้เล่นชนะเกมแล้ว!");
        }
    }
}