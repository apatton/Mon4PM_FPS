
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Melee : Item
{
    public MeleeType meleeType => itemType as MeleeType;
    public GameObject hitImpactPrefab;

    public HashSet<Health> TargetsHit => targetsHit; // public getter property
    private HashSet<Health> targetsHit = new HashSet<Health>();
    // dictionary = { [k1,v1], [k2,v2], [k3,v3] }
    // dictionary[k1] = v1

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

    // deal damage to each target once per attack
    void OnTriggerEnter(Collider other) // something entered
    {
        Health target = other.GetComponentInParent<Health>();// look for a health on whatever we hit

        if (target != null) // if we hit something, deal damage to it
        {
            if (targetsHit.Contains(target))  return; // can't hit same one twice

            targetsHit.Add(target); // mark target as hit
            target.ApplyDamage(meleeType.damage); // deal damage

            // spawn hit impact 
            Vector3 contactPoint = other.ClosestPoint(transform.position);

            // direction = p1 - p2
            Vector3 directionVector = contactPoint - other.bounds.center;

            Instantiate(hitImpactPrefab, contactPoint, Quaternion.LookRotation(directionVector));
        }
    }
}
