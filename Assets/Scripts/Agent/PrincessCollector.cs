using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class PrincessCollector : MonoBehaviour
{
    public float pullSpeed;
    PlayerStats player;
    PrincessAgent princess;
    SphereCollider CollectorDetector;

    private void Start()
    {
        princess = GetComponentInParent<PrincessAgent>();
        player = princess.player;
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
