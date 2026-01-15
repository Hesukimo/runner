using UnityEngine;

public class CameraScript2 : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera Limits")]
    public BoxCollider2D boundsCollider;

    [Header("Smoothing")]
    public float smoothSpeed = 8f;

    private float minX, maxX, minY, maxY;
    private float camHalfWidth, camHalfHeight;
    private Vector3 velocity;

    void Start()
    {
        Camera cam = Camera.main;

        camHalfHeight = cam.orthographicSize;
        camHalfWidth = camHalfHeight * cam.aspect;

        Bounds b = boundsCollider.bounds;

        minX = b.min.x + camHalfWidth;
        maxX = b.max.x - camHalfWidth;
        minY = b.min.y + camHalfHeight;
        maxY = b.max.y - camHalfHeight;
    }

    void FixedUpdate()
    {
        float targetX = Mathf.Clamp(target.position.x, minX, maxX);
        float targetY = Mathf.Clamp(target.position.y, minY, maxY);

        Vector3 targetPos = new Vector3(targetX, targetY, transform.position.z);

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPos,
            ref velocity,
            1f / smoothSpeed
        );
    }
}
