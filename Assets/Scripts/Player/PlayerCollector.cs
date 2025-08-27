using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class PlayerCollector : MonoBehaviour
{
    public float pullSpeed;
    PlayerStats player;
    SphereCollider CollectorDetector;

    private void Start()
    {
        player = GetComponentInParent<PlayerStats>();
    }

    public void UpdateDetectorRadius(float radius)
    {
        if (!CollectorDetector) CollectorDetector = GetComponent<SphereCollider>();
        CollectorDetector.radius = radius;
    }

    void OnTriggerEnter(Collider collidedObj)
    {
        if (collidedObj.gameObject.TryGetComponent(out CollectibleItems items))
        {
            // Attracts the item to the player
            items.SetTarget(transform, player, pullSpeed);
        }
    }
}
