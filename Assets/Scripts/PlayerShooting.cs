using System.Collections;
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
    InventorySlot[] inventory;
    Gun activeGun;
    public int inventorySlots = 6;
    public int activeSlotIndex = 0;
    public Transform inventoryPanel;
    public GameObject inventorySlotPrefab;
    public GameObject emptyPickupPrefab;
    public float pickupThrowSpeed = 3f;

    // ammo display
    public GameObject ammoPanel;
    public TMP_Text currentAmmoText, maxAmmoText, reserveAmmoText;
    public TMP_Text ammoName;
    public Image ammoImage;
    public int reserveAmmo = 150;

    // privates
    bool isReloading = false;
    float nextShootTime;
    bool isAttackHeld;

    void Start()
    {
        // init inventory array
        inventory = new InventorySlot[inventorySlots];

        // load inventory icons
        for (int i = 0; i < inventorySlots; i++)
        {
            var go = Instantiate(inventorySlotPrefab, inventoryPanel);
            var slot = go.GetComponent<InventorySlot>();

            // set slot number
            slot.itemNumber.text = (i + 1).ToString();

            // insert slot into inventory array
            inventory[i] = slot;

            // set highlight (active = on)
            slot.Active = (i == activeSlotIndex);
        }

        // load current player items into inventory slots 
        Gun[] items = GetComponentsInChildren<Gun>(true);
        // items.Length = 4
        // indices: [0,1,2,3]

        // for (initialize; test condition; update)
        // inventory.Length = 6
        // i: [0,1,2,3,4,5] 
        for (int i = 0; i < inventory.Length; i++)
        {
            // Gun setter function
            if (i < items.Length)
            {
                inventory[i].Gun = items[i];    // array[index]
            }
            else
            {
                inventory[i].Gun = null;
            }
        }

        // equip active slot
        activeGun = inventory[activeSlotIndex].Gun;

        SetUI();
    }

    // returns true if successful
    public bool TryPickup(Gun item)
    {
        // if active slot is empty, put item into it 
        if (EquipSlot(item, inventory[activeSlotIndex]))
            return true;

        // otherwise, go through slots until first empty slot
        for (int i = 0; i < inventory.Length; i++)
        {
            if (EquipSlot(item, inventory[i]))
                return true;
        }

        // if inventory full, do nothing
        return false;
    }

    // returns true if successful
    bool EquipSlot(Gun item, InventorySlot slot)
    {
        if (slot.Gun == null)
        {
            slot.Gun = item;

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

            ammoName.text = activeGun.gunType.ammoType.ammoName;
            ammoImage.sprite = activeGun.gunType.ammoType.ammoSprite;

            currentAmmoText.text = activeGun.currentAmmo.ToString();
            maxAmmoText.text = activeGun.gunType.maxAmmo.ToString();
            reserveAmmoText.text = reserveAmmo.ToString();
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
        if (isReloading == false && activeGun.currentAmmo < activeGun.gunType.maxAmmo && reserveAmmo > 0)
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
        if (reloadAmount > reserveAmmo)
        {
            reloadAmount = reserveAmmo;
        }
        reserveAmmo = reserveAmmo - reloadAmount;
        reserveAmmoText.text = reserveAmmo.ToString();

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

        // get new gun
        activeGun = inventory[activeSlotIndex].Gun;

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
        activeGun = null;

        // update ammo UI
        SetUI();
    }
}
