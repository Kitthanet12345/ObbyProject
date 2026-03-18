using UnityEngine;
using UnityEngine.SceneManagement; // ต้องมีบรรทัดนี้ เพื่อเรียกใช้ระบบจัดการฉาก!

public class LevelTransition : MonoBehaviour
{
    [Header("พิมพ์ชื่อฉากต่อไปที่ต้องการวาร์ปไป")]
    public string nextSceneName; 

    // ฟังก์ชันนี้จะทำงานเมื่อมีอะไรมาเดินทะลุวัตถุนี้
    void OnTriggerEnter(Collider other)
    {
        // เช็คว่าคนที่เดินเข้ามา มีป้ายชื่อ (Tag) ว่า "Player" หรือไม่
        if (other.CompareTag("Player"))
        {
            Debug.Log("กำลังวาร์ปไปฉาก: " + nextSceneName);
            // โหลดฉากใหม่ตามชื่อที่ตั้งไว้
            SceneManager.LoadScene(nextSceneName);
        }
    }
}