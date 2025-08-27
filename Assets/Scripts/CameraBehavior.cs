using UnityEngine;

public class CameraBehavior : MonoBehaviour
{
    private Vector3 _offset;

    [SerializeField] private Transform playerTransform = null;
    [Range(0, 10)] [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] bool IsEnabled = false;
    [SerializeField] Vector3 borderMinValue, borderMaxValue;
    private Vector3 _currentSpeed = Vector3.zero;

    void Awake()
    {
        if (playerTransform) _offset = transform.position - playerTransform.position;
    }

    void LateUpdate()
    {
        if (!playerTransform || !IsEnabled) return;

        Vector3 newPosition = playerTransform.position + _offset;

        Vector3 ClampPosition = new(
            Mathf.Clamp(newPosition.x, borderMinValue.x, borderMaxValue.x),
            Mathf.Clamp(newPosition.y, borderMinValue.y, borderMaxValue.y),
            Mathf.Clamp(newPosition.z, borderMinValue.z, borderMaxValue.z)
        );

        transform.position = Vector3.SmoothDamp(transform.position, ClampPosition, ref _currentSpeed, smoothSpeed);
    }
}
