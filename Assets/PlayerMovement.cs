using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 7f; 
    public float jumpForce = 7f; 
    public Transform cameraPivot; // ลาก CameraPivot มาใส่ช่องนี้
    
    private Rigidbody rb;
    private bool isGrounded; 

    void Start() { rb = GetComponent<Rigidbody>(); }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // เดินตามทิศทางกล้อง
        Vector3 camForward = cameraPivot.forward;
        Vector3 camRight = cameraPivot.right;
        camForward.y = 0f; camRight.y = 0f;
        camForward.Normalize(); camRight.Normalize();

        Vector3 moveDir = (camForward * z + camRight * x).normalized;
        rb.velocity = new Vector3(moveDir.x * moveSpeed, rb.velocity.y, moveDir.z * moveSpeed);

        // กระโดด
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false; 
        }

        // หันหน้าตอนเดินปกติ
        if (moveDir != Vector3.zero && Cursor.lockState != CursorLockMode.Locked) 
            transform.forward = Vector3.Lerp(transform.forward, moveDir, Time.deltaTime * 15f);
    }

    void OnCollisionStay(Collision collision) { isGrounded = true; }
}