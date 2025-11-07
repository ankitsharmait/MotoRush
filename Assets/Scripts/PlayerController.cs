using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 20f;
    public float turnSpeed = 5f;

    void Update()
    {
        // Move forward automatically
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        // Steer left/right (for now, use keyboard arrows)
        float moveX = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * moveX * turnSpeed * Time.deltaTime);
    }
}
//  using UnityEngine;

// public class PlayerController : MonoBehaviour
// {
//     public float moveSpeed = 15f;
//     public float turnSpeed = 80f;
//     public float smoothTurn = 3f;
//     private float currentSpeed;

//     private Rigidbody rb;

//     void Start()
//     {
//         rb = GetComponent<Rigidbody>();
//         rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ; // Prevent flipping
//     }

//     void Update()
//     {
//         // Forward motion
//         currentSpeed = Mathf.Lerp(currentSpeed, moveSpeed, Time.deltaTime * 2f);
//         rb.MovePosition(transform.position + transform.forward * currentSpeed * Time.deltaTime);

//         // Smooth left-right control
//         float horizontal = Input.GetAxis("Horizontal"); // works for Android tilt or arrow keys
//         Quaternion turn = Quaternion.Euler(0f, horizontal * turnSpeed * Time.deltaTime, 0f);
//         transform.rotation = Quaternion.Slerp(transform.rotation, transform.rotation * turn, Time.deltaTime * smoothTurn);
//     }
// }
