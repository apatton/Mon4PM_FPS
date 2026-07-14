using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerInventory : MonoBehaviour
{
    public Animator animator;

    // inventory
    InventorySlot[] inventory;  // array: fixed size
                                //List<InventorySlot> list; // list : dynamic size

    public int inventorySlots = 6;
    public int activeSlotIndex = 0;
    public Transform inventoryPanel;
    public GameObject inventorySlotPrefab;
    public GameObject emptyPickupPrefab;
    public float pickupThrowSpeed = 3f;

    // ammo
    public GameObject ammoPanel;
    public TMP_Text currentAmmoText, maxAmmoText, reserveAmmoText;
    public TMP_Text ammoName;
    public Image ammoImage;
    public bool destroyExcessAmmo = false;
    public Dictionary<AmmoType, int> reserveAmmo;
    // reserveAmmo = { LightAmmo:123, MediumAmmo:67, HeavyAmmo:11 }

    public bool isBusy { get; set; }

    // getter properties
    Item activeItem => inventory[activeSlotIndex].Item;
    //Gun activeGun => inventory[activeSlotIndex].Item as Gun; // null if not a Gun
    //Melee activeMelee => inventory[activeSlotIndex].Item as Melee; // null if not a Melee

    //                          ternary (conditional) operator "a ? b : c"
    //AmmoType activeAmmoType => activeGun ? activeGun.gunType.ammoType : null;

    void Start()
    {
        isBusy = false;

        //                           key -> value
        reserveAmmo = new Dictionary<AmmoType, int>();// reserveAmmo = { }

        // init empty inventory UI slots
        inventory = new InventorySlot[inventorySlots];
        for (int i = 0; i < inventorySlots; i++)
        {
            var go = Instantiate(inventorySlotPrefab, inventoryPanel);
            var slot = go.GetComponent<InventorySlot>();

            slot.itemNumber.text = (i + 1).ToString();  // set slot number
            inventory[i] = slot;                        // insert slot into inventory array
            slot.Active = (i == activeSlotIndex);       // set highlight (active = on)
            slot.Item = null;
        }

        // load player items into inventory 
        Item[] items = GetComponentsInChildren<Item>(true);
        for (int i = 0; i < items.Length; i++)
        {
            TryPickup(items[i]);
        }

        SetUI();
    }

    // TryPickup: ammo overload
    //     - returns true if successful
    public bool TryPickup(AmmoPickup pickup)
    {
        AmmoType ammoType = pickup.ammoType;

        // register new AmmoTypes in our dictionary
        if (!reserveAmmo.ContainsKey(ammoType))
            reserveAmmo.Add(ammoType, 0);

        // if full, don't pick it up 
        if (reserveAmmo[ammoType] == ammoType.maxAmmo)
            return false;


        // play sound effect

        // add amount to reserve
        int newAmmoCount = reserveAmmo[ammoType] + pickup.amount;

        // reserveAmmo=480  amount=50  maxAmmo=500
        // newAmmoCount = 480+50 = 530
        // excess=30
        if (newAmmoCount > ammoType.maxAmmo)// check if past maximum
        {
            reserveAmmo[ammoType] = ammoType.maxAmmo;
            SetUI(); //update UI

            if (destroyExcessAmmo)
            {
                return true;
            }
            else
            {
                pickup.amount = newAmmoCount - ammoType.maxAmmo;
                return false;
            }
        }

        reserveAmmo[ammoType] = newAmmoCount; // update dictionary
        SetUI(); //update UI

        return true;
    }

    // try to pick up a new gun
    //     - returns true if successful
    public bool TryPickup(Item item)
    {
        // if active slot is empty, put item into your hand 
        if (AddItemToSlot(item, inventory[activeSlotIndex]))
        {
            SetUI();
            return true;
        }

        // otherwise, go through slots until first empty slot
        for (int i = 0; i < inventory.Length; i++)
        {
            if (AddItemToSlot(item, inventory[i]))
                return true;
        }

        // if inventory full, do nothing
        return false;
    }

    // puts new gun into slot if empty
    //     - returns true if successful
    bool AddItemToSlot(Item item, InventorySlot slot)
    {
        if (slot.Item == null)
        {
            slot.Item = item;

            // reparent item to ourself
            item.transform.parent = animator.transform;

            // zero out item's position and rotation (rel to parent)
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;

            item.OnPickup(this);

            return true;
        }
        return false;
    }

    // active gun/ammo UI
    void SetUI()
    {
        if (activeItem != null)
        {
            activeItem.SetUI();
        }
        else // no item, turn off ui
        {
            ammoPanel.SetActive(false);
        }
    }

    //
    //  INPUT SYSTEM ACTIONS
    //
    void OnAttack(InputValue value)
    {
        if (activeItem != null)
            activeItem.OnAttack(value);
    }
    void OnReload(InputValue value)
    {
        if (activeItem != null)
            activeItem.OnReload(value);
    }

    void OnSlots(InputValue value)
    {
        // only switch if button was pressed down and not reloading
        if (value.isPressed == false || isBusy == true)
            return;

        int newSlotIndex = (int)value.Get<float>() - 1; // 0-5

        // check if valid slot
        if (newSlotIndex >= inventorySlots || newSlotIndex == activeSlotIndex)
            return;

        ChangeSlot(newSlotIndex);
    }

    // go to inventory slot [1-6]
    void ChangeSlot(int index)
    {
        // deactivate old slot
        inventory[activeSlotIndex].Active = false;

        // change slot
        activeSlotIndex = index;

        // activate new slot
        inventory[activeSlotIndex].Active = true;

        if (activeItem != null)
        {
            activeItem.OnEquip();
        }

        // update active gun UI
        SetUI();
    }

    void OnNext(InputValue value)       // go to next inventory slot 
    {
        if (isBusy == true) return;

        int nextSlotIndex = activeSlotIndex + 1;

        // check for wrap around    5 < 0 1 2 3 4 5 > 0
        // if index=6  --> go back to 0
        if (nextSlotIndex >= inventorySlots)
            nextSlotIndex = 0;

        ChangeSlot(nextSlotIndex);
    }

    void OnPrevious(InputValue value)   // go to previous inventory slot 
    {
        if (isBusy == true) return;

        int prevSlotIndex = activeSlotIndex - 1;

        // check for wrap around:    5 <-- 0 1 2 3 4 5 --> 0
        // if index<0 --> go back to 5
        if (prevSlotIndex < 0)
            prevSlotIndex = inventorySlots - 1;

        ChangeSlot(prevSlotIndex);
    }

    void OnDrop(InputValue value)       // drop active gun
    {
        if (isBusy == true || activeItem == null) // can't drop if reloading
            return;
        print("OnDrop");

        // spawn emptyPickup at firingPoint
        var pickup = Instantiate(emptyPickupPrefab, animator.transform.position, animator.transform.rotation);

        // parent activeGun to emptyPickup
        activeItem.transform.parent = pickup.transform;

        // zero out gun's position and rotation (rel to parent)
        activeItem.transform.localPosition = Vector3.zero;
        activeItem.transform.localRotation = Quaternion.identity;

        // push the pickup forward
        pickup.GetComponent<Rigidbody>().linearVelocity = transform.forward * pickupThrowSpeed;

        // activeSlot gun becomes null (empty)
        inventory[activeSlotIndex].Item = null;

        // update ammo UI
        SetUI();
    }
}
