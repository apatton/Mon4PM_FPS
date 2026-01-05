using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerShooting : MonoBehaviour
{
    // firing
    public Transform firingPoint;
    public GameObject hitImpactPrefab, terrainImpactPrefab;
    public float firingDistance = 100f;
    public Animator animator;
    public LayerMask shootingLayerMask;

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

    Dictionary<AmmoType, int> reserveAmmo;
    // reserveAmmo = { LightAmmo:123, MediumAmmo:67, HeavyAmmo: 11 }


    // privates
    bool isReloading = false;
    float nextShootTime;
    bool isAttackHeld;

    // properties
    Gun activeGun { get { return inventory[activeSlotIndex].Gun; } }
    AmmoType activeAmmoType { get { return activeGun.gunType.ammoType; } }

    void Start()
    {
        //                           key -> value
        reserveAmmo = new Dictionary<AmmoType, int>();// reserveAmmo = { }

        // init inventory UI slots
        inventory = new InventorySlot[inventorySlots];
        for (int i = 0; i < inventorySlots; i++)
        {
            var go = Instantiate(inventorySlotPrefab, inventoryPanel);
            var slot = go.GetComponent<InventorySlot>();

            slot.itemNumber.text = (i + 1).ToString();  // set slot number
            inventory[i] = slot;                        // insert slot into inventory array
            slot.Active = (i == activeSlotIndex);       // set highlight (active = on)
            slot.Gun = null;
        }

        // load player items into inventory 
        Gun[] items = GetComponentsInChildren<Gun>(true);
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
            reserveAmmoText.text = reserveAmmo[activeAmmoType].ToString(); //update UI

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
        reserveAmmoText.text = reserveAmmo[activeAmmoType].ToString(); //update UI

        return true;
    }

    // try to pick up a new gun
    //     - returns true if successful
    public bool TryPickup(Gun item)
    {
        // if active slot is empty, put item into your hand 
        if (EquipSlot(item, inventory[activeSlotIndex]))
        {
            SetUI();
            return true;
        }

        // otherwise, go through slots until first empty slot
        for (int i = 0; i < inventory.Length; i++)
        {
            if (EquipSlot(item, inventory[i]))
                return true;
        }

        // if inventory full, do nothing
        return false;
    }

    // puts new gun into slot if empty
    //     - returns true if successful
    bool EquipSlot(Gun item, InventorySlot slot)
    {
        if (slot.Gun == null)
        {
            slot.Gun = item;

            // register new AmmoTypes in our dictionary
            if (!reserveAmmo.ContainsKey(item.gunType.ammoType))
                reserveAmmo.Add(item.gunType.ammoType, 0);

            // reparent item to ourself
            item.transform.parent = animator.transform;

            // zero out item's position and rotation (rel to parent)
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;

            return true;
        }
        return false;
    }

    // active gun/ammo UI
    void SetUI()
    {
        if (activeGun == null)  // if nothing equipped
        {
            ammoPanel.SetActive(false); //turn off ammo UI
        }
        else
        {
            ammoPanel.SetActive(true); //turn on ammo UI

            ammoName.text = activeAmmoType.ammoName;
            ammoImage.sprite = activeAmmoType.ammoSprite;

            currentAmmoText.text = activeGun.currentAmmo.ToString();
            maxAmmoText.text = activeGun.gunType.maxAmmo.ToString();
            reserveAmmoText.text = reserveAmmo[activeAmmoType].ToString();
        }
    }

    void Update()
    {
        if (activeGun != null && activeGun.gunType.isAutomatic == true && isAttackHeld == true)
        {
            Fire(); // automatic firing
        }
    }

    void Fire()
    {
        // if    [reloading]    OR     [no ammo]    OR        [not ready]
        if (isReloading == true || activeGun.currentAmmo <= 0 || nextShootTime > Time.time)
            return;     // can't shoot yet

        RaycastHit hit;
        if (Physics.Raycast(firingPoint.position, firingPoint.forward, out hit, firingDistance, shootingLayerMask))
        {
            // look for a hitbox on whatever we hit
            Hitbox hitbox = hit.collider.GetComponent<Hitbox>();

            // if we hit a hitbox, deal damage to it
            if (hitbox != null)
            {
                hitbox.ReceiveDamage(activeGun.gunType.damage);

                // spawn hit impact
                Instantiate(hitImpactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            }
            else
            {
                // spawn terrain impact
                Instantiate(terrainImpactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }

        activeGun.currentAmmo = activeGun.currentAmmo - 1;
        currentAmmoText.text = activeGun.currentAmmo.ToString();

        animator.SetTrigger("Fire");
        nextShootTime = Time.time + 1f / activeGun.gunType.fireRate;

        // fireRate=1
        // Update Frame -10: Time=3.6 Fire()->Yes
        // nextShootTime = 4.6s

        // Update Frame 0: Time=4.35s Fire()->No
        // Update Frame 1: Time=4.56s Fire()->No
        // Update Frame 2: Time=4.79s Fire()->Yes

        // (wrong) nextShootTime = 4.79 + 1 = 5.79s
        // (right) nextShootTime = 4.6 + 1 = 5.6s

        // TODO: improve automatic timing (marginally)
    }
    void TryReload()
    {
        if (isReloading == false && activeGun.currentAmmo < activeGun.gunType.maxAmmo && reserveAmmo[activeAmmoType] > 0)
        {
            // play reload animation
            animator.SetTrigger("Reload");

            Invoke("ReloadFinished", activeGun.gunType.reloadTime);

            isReloading = true;
        }
    }
    void ReloadFinished()
    {
        // subtract from reserve ammo
        int reloadAmount = activeGun.gunType.maxAmmo - activeGun.currentAmmo;
        if (reloadAmount > reserveAmmo[activeAmmoType])
        {
            reloadAmount = reserveAmmo[activeAmmoType];
        }
        reserveAmmo[activeAmmoType] = reserveAmmo[activeAmmoType] - reloadAmount;
        reserveAmmoText.text = reserveAmmo[activeAmmoType].ToString();

        // refill clip
        activeGun.currentAmmo = activeGun.currentAmmo + reloadAmount;
        currentAmmoText.text = activeGun.currentAmmo.ToString();

        isReloading = false;
    }

    //input system functions
    void OnAttack(InputValue value)
    {
        if (activeGun == null)  // if no gun, stop here
            return;

        if (activeGun.currentAmmo <= 0)     //reload automatically
        {
            TryReload();
        }

        if (activeGun.gunType.isAutomatic)  // AUTOMATIC
        {
            isAttackHeld = value.isPressed;
        }
        else if (value.isPressed == true)   // SEMI-AUTO
        {
            Fire();
        }
    }
    void OnReload(InputValue value)
    {
        if (activeGun != null)
            TryReload();
    }

    // go to inventory slot [1-6]
    void OnSlots(InputValue value)
    {
        // only switch if button was pressed down and not reloading
        if (value.isPressed == false || isReloading == true)
            return;

        int newSlotIndex = (int)value.Get<float>() - 1; // 0-5

        // check if valid slot
        if (newSlotIndex >= inventorySlots || newSlotIndex == activeSlotIndex)
            return;

        ChangeSlot(newSlotIndex);
    }

    void ChangeSlot(int index)
    {
        // deactivate old slot
        inventory[activeSlotIndex].Active = false;

        // change slot
        activeSlotIndex = index;

        // activate new slot
        inventory[activeSlotIndex].Active = true;

        // update active gun UI
        SetUI();
    }

    void OnNext(InputValue value)       // go to next inventory slot 
    {
        if (isReloading == true)
            return;

        int nextSlotIndex = activeSlotIndex + 1;

        // check for wrap around    5 < 0 1 2 3 4 5 > 0
        // if index=6  --> go back to 0
        if (nextSlotIndex >= inventorySlots)
            nextSlotIndex = 0;

        ChangeSlot(nextSlotIndex);
    }

    void OnPrevious(InputValue value)   // go to previous inventory slot 
    {
        if (isReloading == true)
            return;

        int prevSlotIndex = activeSlotIndex - 1;

        // check for wrap around:    5 <-- 0 1 2 3 4 5 --> 0
        // if index<0 --> go back to 5
        if (prevSlotIndex < 0)
            prevSlotIndex = inventorySlots - 1;

        ChangeSlot(prevSlotIndex);
    }

    void OnDrop(InputValue value)       // drop active gun
    {
        if (isReloading == true || activeGun == null) // can't drop if reloading
            return;
        print("OnDrop");

        // spawn emptyPickup at firingPoint
        var pickup = Instantiate(emptyPickupPrefab, firingPoint.position, firingPoint.rotation);

        // parent activeGun to emptyPickup
        activeGun.transform.parent = pickup.transform;

        // zero out gun's position and rotation (rel to parent)
        activeGun.transform.localPosition = Vector3.zero;
        activeGun.transform.localRotation = Quaternion.identity;

        // push the pickup forward
        pickup.GetComponent<Rigidbody>().linearVelocity = transform.forward * pickupThrowSpeed;

        // activeSlot gun becomes null (empty)
        inventory[activeSlotIndex].Gun = null;

        // update ammo UI
        SetUI();
    }
}
