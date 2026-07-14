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

    AudioSource attackAudio;

    void Start()
    {
        attackAudio = GetComponent<AudioSource>();
        if (attackAudio == null)    // if we don't find audio, create one
        {
            attackAudio = gameObject.AddComponent<AudioSource>();
        }
    }

    public override void OnEquip()
    {
        // TODO: still need to call from somewhere!

        // set attack speed
        animator.SetFloat("AttackSpeed", meleeType.attackSpeed);
    }

    public override void OnAttack(InputValue value)
    {
        if (value.isPressed == false) return;
        if (inv.isBusy == true) return;


        // play melee animation
        animator.SetTrigger(meleeType.animationTrigger);

        
        attackAudio.PlayOneShot(meleeType.swingSound); // play sound

        // we're busy until animation ends
        inv.isBusy = true;
    }

    // deal damage to each target once per attack
    void OnTriggerEnter(Collider other) // something entered
    {
        Health target = other.GetComponentInParent<Health>();// look for a health on whatever we hit

        if (target != null) // if we hit something, deal damage to it
        {
            if (targetsHit.Contains(target)) return; // can't hit same one twice

            // mark target as hit
            targetsHit.Add(target);

            // crit calculation
            float roll = Random.Range(0, 100f); // e.g. 8.98123572832 - crit
            if (meleeType.critChance > roll)
            {
                // deal crit damage:   15 * 1.5 = 22.5 (float) = 22 (int)
                target.ApplyDamage((int)(meleeType.damage * meleeType.critMultiplier));
                attackAudio.PlayOneShot(meleeType.critSound); // play crit sound
            }
            else
            {
                target.ApplyDamage(meleeType.damage);           // deal normal damage
                attackAudio.PlayOneShot(meleeType.hitSound);    // play hit sound
            }

            // spawn hit impact 
            Vector3 contactPoint = other.ClosestPoint(transform.position);

            // direction = p1 - p2
            Vector3 directionVector = contactPoint - other.bounds.center;

            Instantiate(hitImpactPrefab, contactPoint, Quaternion.LookRotation(directionVector));
        }
    }
}
