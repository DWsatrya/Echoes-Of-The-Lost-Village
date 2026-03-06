using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Player
    public Vector2 offset;
    public float smoothSpeed = 0.125f;

    [Header("Camera Limits")]
    public float minX = -10;
    public float maxX = 50;
    public float minY = -3;
    public float maxY = 8;

    private void LateUpdate()
    {
        if (target == null) return;

        // posisi yang diinginkan
        Vector2 desiredPosition = (Vector2)target.position + offset;

        // batasi kamera
        float clampX = Mathf.Clamp(desiredPosition.x, minX, maxX);
        float clampY = Mathf.Clamp(desiredPosition.y, minY, maxY);

        Vector2 clampedPosition = new Vector2(clampX, clampY);

        // smoothing kamera
        Vector2 smoothPosition = Vector2.Lerp(transform.position, clampedPosition, smoothSpeed);

        transform.position = new Vector3(
            smoothPosition.x,
            smoothPosition.y,
            transform.position.z
        );
    }
}
