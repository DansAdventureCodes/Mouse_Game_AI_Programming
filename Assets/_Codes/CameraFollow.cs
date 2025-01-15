using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;  // The player or object the camera will follow
    public Vector3 offset;    // Offset position relative to the target
    public float duration;    // This will be assigned in Unity Inspector

    void LateUpdate()
    {
        // Calculate the desired position with the offset
        Vector3 desiredPosition = target.position + offset;

        // Smoothly move the camera towards the desired position using the 'duration' variable
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, duration);

        // Update the camera's position
        transform.position = smoothedPosition;
    }
}
