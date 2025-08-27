using UnityEngine;

public class TreasureChest : CollectibleItems
{
    PlayerStats player;

    [SerializeField] Arrow arrowPrefab;
    Arrow arrowObject;

    protected override void Start()
    {
        // TODO: Spawns an arrow (on the player or on the edge of the screen) that points to itself 
        player = FindAnyObjectByType<PlayerStats>();

        arrowObject = Instantiate(arrowPrefab, transform.position, Quaternion.identity);
        arrowObject.transform.SetParent(player.transform);
        arrowObject.transform.localPosition = new Vector3(0, 2.5f, 0);
        arrowObject.SetTransform(transform);
    }

    protected override void CollectEffect()
    {
        base.CollectEffect();
        arrowObject.Remove();

        GameManager.instance.StartLevelUp(2);
    }
}
