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
        var player = other.GetComponentInParent<PlayerShooting>();
        if (player != null && player.TryPickup(item))
            Destroy(this.gameObject);// if success, destroy pickup
    }
}
