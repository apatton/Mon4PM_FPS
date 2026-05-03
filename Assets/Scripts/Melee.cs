using UnityEngine;
using UnityEngine.InputSystem;

public class Melee : Item
{
    public MeleeType meleeType => itemType as MeleeType;

    public GameObject hitImpactPrefab;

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

    // deal damage 
    private void OnTriggerEnter(Collider other)
    {
        // look for a health on whatever we hit
        Health health = other.GetComponentInParent<Health>();

        // if we hit a hitbox, deal damage to it
        if (health != null)
        {
            health.ApplyDamage(meleeType.damage);

            // spawn hit impact
            if (hitImpactPrefab)
            {
                Vector3 contactPoint = other.ClosestPoint(transform.position);

                // direction = p1 - p2
                Vector3 directionVector = contactPoint - other.bounds.center;

                Instantiate(hitImpactPrefab, contactPoint, Quaternion.LookRotation(directionVector));
            }
        }
    }
}
