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

    private void Awake()
    {
        GetComponent<Collider>().enabled = false;
        Invoke("TurnOn", 1f);
    }

    void TurnOn()
    {
        item = GetComponentInChildren<Gun>();
        GetComponent<Collider>().enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // check other for a PlayerShooting component
        PlayerShooting player = other.GetComponentInParent<PlayerShooting>();
        if (player != null && player.TryPickup(item))
        {
            // if success, destroy pickup
            Destroy(this.gameObject);
        }
    }
}
