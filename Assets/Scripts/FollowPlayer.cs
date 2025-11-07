using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 8, -15);  // Increased height & distance
    public float smoothSpeed = 5f;                   // Smooth camera follow

    void LateUpdate()
    {
        // Desired position with offset
        Vector3 desiredPosition = player.position + offset;

        // Smooth transition for camera movement
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // Make camera look at player
        transform.LookAt(player);
    }
}
