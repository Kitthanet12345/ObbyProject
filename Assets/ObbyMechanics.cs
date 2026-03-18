using UnityEngine;

public class ObbyMechanics : MonoBehaviour
{
    private Vector3 respawnPoint; 
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        respawnPoint = transform.position; // จุดเกิดตอนเริ่มเกม
    }

    // เมื่อชนก้อนแข็งๆ (เช่น ลาวา)
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Danger"))
        {
            transform.position = respawnPoint; // วาร์ปกลับจุดเซฟ
            rb.velocity = Vector3.zero; // รีเซ็ตความเร็ว
        }
    }

    // เมื่อเดินทะลุจุดเซฟ
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            // ดึงตำแหน่งจุดกึ่งกลางของแท่น แล้วบวกแกน Y (ความสูง) เพิ่มไปอีก 2 เมตร!
            respawnPoint = other.transform.position + new Vector3(0, 2f, 0); 
            Debug.Log("Save Checkpoint!");
        }
    }
    }