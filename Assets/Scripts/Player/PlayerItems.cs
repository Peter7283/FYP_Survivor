using UnityEngine;

public abstract class PlayerItems : MonoBehaviour
{
    protected PlayerStats owner;

    public PlayerStats Owner { get { return owner; } }

    [System.Serializable]
    public class GeneralData
    {

        public string name;
        [TextArea(10, 20)]
        public string description;
        public Color defaultColor = Color.gray;
    }
    public virtual void Initialize(PlayerItemData data)
    {
         owner = FindAnyObjectByType<PlayerStats>();
    }

    public virtual void OnObtain() {}

    public virtual void OnUnobtain() {}
}
