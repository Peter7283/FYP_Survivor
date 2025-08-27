using UnityEngine;

public class Arrow : MonoBehaviour
{
    Vector3 target;

    public void SetTransform(Transform targetTransform)
    {
        target = new(targetTransform.position.x, transform.position.y, targetTransform.position.z); ;
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(target);
    }

    public void Remove()
    {
        Destroy(gameObject);
    }
}
