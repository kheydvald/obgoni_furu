using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 6f, -10f);
    public float smoothTime = 0.3f;
    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.SmoothDamp(
            transform.position, 
            desiredPosition, 
            ref velocity, 
            smoothTime
        );
        transform.position = smoothedPosition;

        transform.LookAt(target.position + target.forward * 5f);
    }

    public void ResetCamera()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
            transform.LookAt(target.position + target.forward * 5f);
        }
    }
}
