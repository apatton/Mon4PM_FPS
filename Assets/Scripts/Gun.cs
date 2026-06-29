using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

// Gun is an Item
// Gun inherits everything Item has

//         child : parent
// derived class : base class
public class Gun : Item
{
    public GunType gunType => itemType as GunType;
    AmmoType ammoType => gunType.ammoType;

    public Transform firingPoint;
    public GameObject hitImpactPrefab, terrainImpactPrefab;
    public float firingDistance = 100f;
    public LayerMask shootingLayerMask;
    public int currentAmmo = 30;

    bool isAttackHeld = false;
    float nextShootTime;
    AudioSource firingAudio;

    void Start()
    {
        currentAmmo = gunType.maxAmmo;
        
        firingAudio = firingPoint.GetComponent<AudioSource>();
        if (firingAudio == null)    // if we don't find audio, create one
            firingAudio = firingPoint.gameObject.AddComponent<AudioSource>();
    }

    public override void OnPickup(PlayerInventory i)
    {
        base.OnPickup(i);

        // register new AmmoTypes in our dictionary
        if (!i.reserveAmmo.ContainsKey(ammoType))
            i.reserveAmmo.Add(ammoType, 0);
    }

    public override void SetUI()
    {
        inv.ammoPanel.SetActive(true);

        inv.ammoName.text = ammoType.ammoName;
        inv.ammoImage.sprite = ammoType.ammoSprite;

        inv.currentAmmoText.text = currentAmmo.ToString();
        inv.maxAmmoText.text = gunType.maxAmmo.ToString();
        inv.reserveAmmoText.text = inv.reserveAmmo[ammoType].ToString();
    }

    void Update()
    {
        if (gunType.isAutomatic == true && isAttackHeld == true)
        {
            Fire(); // automatic firing
        }
    }

    void Fire()
    {
        // if    [reloading]    OR     [no ammo]    OR        [not ready]
        if (inv.isBusy == true || currentAmmo <= 0 || nextShootTime > Time.time)
            return;     // can't shoot yet

        RaycastHit hit;
        if (Physics.Raycast(firingPoint.position, firingPoint.forward, out hit, firingDistance, shootingLayerMask))
        {
            // look for a hitbox on whatever we hit
            Hitbox hitbox = hit.collider.GetComponent<Hitbox>();

            // if we hit a hitbox, deal damage to it
            if (hitbox != null)
            {
                hitbox.ReceiveDamage(gunType.damage);

                // spawn hit impact
                Instantiate(hitImpactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            }
            else
            {
                // spawn terrain impact
                Instantiate(terrainImpactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }

        currentAmmo = currentAmmo - 1;
        inv.currentAmmoText.text = currentAmmo.ToString();

        animator.SetTrigger("Fire");

        // play sound
        firingAudio.PlayOneShot(gunType.fireSound);

        nextShootTime = Time.time + 1f / gunType.fireRate;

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
        if (inv.isBusy == false && currentAmmo < gunType.maxAmmo && inv.reserveAmmo[ammoType] > 0)
        {
            // play reload animation
            animator.SetTrigger("Reload");

            // we're busy until animation ends
            inv.isBusy = true;

            Invoke("ReloadFinished", gunType.reloadTime);
        }
    }

    void ReloadFinished()
    {
        // subtract from reserve ammo
        int reloadAmount = gunType.maxAmmo - currentAmmo;
        if (reloadAmount > inv.reserveAmmo[ammoType])
        {
            reloadAmount = inv.reserveAmmo[ammoType];
        }
        inv.reserveAmmo[ammoType] -= reloadAmount;

        // refill clip
        currentAmmo = currentAmmo + reloadAmount;

        SetUI(); //update UI

        inv.isBusy = false;
    }

    // INPUT HANDLERS
    public override void OnAttack(InputValue value)
    {
        if (currentAmmo <= 0)     //reload automatically
        {
            TryReload();
        }
        if (gunType.isAutomatic)  // AUTOMATIC
        {
            isAttackHeld = value.isPressed;
        }
        else if (value.isPressed == true)   // SEMI-AUTO
        {
            Fire();
        }
    }
    public override void OnReload(InputValue value)
    {
        TryReload();
    }

}
