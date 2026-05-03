using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    // which item?
    private Item item;
    public Item Item  // property 
    {
        get { return item; }
        set
        {
            item = value;
        }
    }

    void Start()
    {
        GetComponent<Collider>().enabled = false;
        Invoke("TurnOn", 1f);
    }

    void TurnOn()
    {
        item = GetComponentInChildren<Item>();
        GetComponent<Collider>().enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // check other for a PlayerShooting component
        var player = other.GetComponentInParent<PlayerInventory>();

        if (player != null && player.TryPickup(item))
            Destroy(this.gameObject);// if success, destroy pickup
    }
}
