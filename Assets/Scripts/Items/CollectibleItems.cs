using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CollectibleItems : MonoBehaviour
{
    public float lifespan = 0.5f;
    protected PlayerStats target;
    protected Transform targetTransform;
    
    protected float attractSpeed;

    public int expValue = 0;
    public int healthAmount = 0;
    public int rewardValue = 1;
    public AudioClip CollectSFX;
    public float CollectSFXVolume;

    protected virtual void Start()
    {
        if (Finder.instance) Finder.instance.AddValue(expValue);
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        // Self rotate
        transform.Rotate(0f, 100 * Time.deltaTime, 0f, Space.Self);

        // Attracts the item to the target
        if (targetTransform)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetTransform.position, attractSpeed * Time.deltaTime);
        }
    }

    public virtual bool SetTarget(Transform targetTransform, PlayerStats target, float attractSpeed, float lifespan = 0f)
    {
        if (!this.targetTransform)
        {
            this.targetTransform = targetTransform;
            this.target = target;
            this.attractSpeed = attractSpeed;
            if (lifespan > 0f) this.lifespan = lifespan;
            //Destroy(gameObject, Mathf.Max(0.0f, this.lifespan));
            return true;
        }
        else { return false; }
    }

    public void Collect()
    {
        PlaySFX();
        CollectEffect();

        Destroy(gameObject);
    }

    protected virtual void CollectEffect()
    {
        if (!gameObject.scene.isLoaded) return;
        if (!target || !gameObject) return;

        target.GainExp(expValue);
        target.Heal(healthAmount);
    }

    protected virtual void PlaySFX()
    {
        if (CollectSFX)
        {
            AudioSource.PlayClipAtPoint(CollectSFX, transform.position, CollectSFXVolume);
        }
    }
}
