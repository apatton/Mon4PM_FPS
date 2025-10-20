using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    // which item?
    private Gun item;
    public Gun Item  // property 
    {
        get { return item; }
        set
        {
            item = value;
        }
    }

    void Start()
    {
        item = GetComponentInChildren<Gun>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // check other for a PlayerShooting component
        PlayerShooting player = other.GetComponentInParent<PlayerShooting>();
        if (player != null)
        {
            // call the TryPickup function
            if (player.TryPickup(item))
            {
                // destroy pickup
                Destroy(this.gameObject);
            }
        }
    }
}
