using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Camera Settings")]
    public Vector3 offset = new Vector3(0f, 4f, -6f);
    public float followSpeed = 8f;
    public float lookHeight = 1.5f;

    void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 desiredPosition =
            player.position + player.rotation * offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );

        Vector3 lookPosition =
            player.position + Vector3.up * lookHeight;

        transform.LookAt(lookPosition);
    }
}
