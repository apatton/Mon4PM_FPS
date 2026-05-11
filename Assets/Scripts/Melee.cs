using UnityEngine;
using UnityEngine.InputSystem;

public class Melee : Item
{
    public MeleeType meleeType => itemType as MeleeType;

    public GameObject hitImpactPrefab;

    public bool hasHitEnemy { get; set; }
    //List<Health> enemiesHit;

    public override void OnEquip(PlayerInventory i)
    {
        base.OnEquip(i);

        // set attack speed
        animator.SetFloat("AttackSpeed", meleeType.attackSpeed);
    }

    public override void OnAttack(InputValue value)
    {
        if (value.isPressed == false)
            return;

        // if    [busy]    OR             [not ready]
        if (inv.isBusy == true)// || nextSwingTime > Time.time)
            return;     // can't shoot yet

        // we're busy until animation ends

        animator.SetTrigger(meleeType.animationTrigger);
    }


    // deal damage to each enemy once per attack
    void OnTriggerEnter(Collider other) // something entered
    {
        if (hasHitEnemy == true) return; // can't hit enemy twice

        Health health = other.GetComponentInParent<Health>();// look for a health on whatever we hit
        if (health != null) // if we hit a hitbox, deal damage to it
        {
            health.ApplyDamage(meleeType.damage);

            hasHitEnemy = true;

            // spawn hit impact 
            Vector3 contactPoint = other.ClosestPoint(transform.position);

            // direction = p1 - p2
            Vector3 directionVector = contactPoint - other.bounds.center;

            Instantiate(hitImpactPrefab, contactPoint, Quaternion.LookRotation(directionVector));
        }
    }
}
