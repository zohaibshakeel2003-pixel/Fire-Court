using UnityEngine;

public class GunController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 200f;

    public Transform cameraTransform; // drag Main Camera here

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // ===== Movement (GROUND ONLY) =====
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        move.y = 0f; // 🚫 no flying

        transform.position += move * moveSpeed * Time.deltaTime;

        // ===== Mouse Look (SMOOTH VIEW TOOL STYLE) =====
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Left-Right rotation (Gun / Parent)
        transform.Rotate(Vector3.up * mouseX);

        // Up-Down rotation (Camera only)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -60f, 60f); // 🔒 limit view (no full flip)

        transform.rotation = Quaternion.Euler(xRotation, transform.eulerAngles.y, 0f);

        // ===== Fire =====
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Debug.Log("Bang!");
    }
}