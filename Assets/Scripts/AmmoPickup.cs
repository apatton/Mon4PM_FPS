using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public AmmoType ammoType;
    public int amount = 40;

    void Start()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        // check other for a PlayerInventory component
        var player = other.GetComponentInParent<PlayerInventory>();

        if (player != null && player.TryPickup(this))
            Destroy(this.gameObject);// if success, destroy pickup
    }
}
