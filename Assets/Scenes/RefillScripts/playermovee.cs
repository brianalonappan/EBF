
using UnityEngine;

public class playermovee : MonoBehaviour
{
    public float speed = 4f;
    public Transform playerCamera;

    CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Get camera directions
        Vector3 forward = playerCamera.forward;
        Vector3 right = playerCamera.right;

        // Prevent vertical movement
        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        // Move relative to camera direction
        Vector3 move = right * x + forward * z;

        controller.SimpleMove(move * speed);
    }
}
