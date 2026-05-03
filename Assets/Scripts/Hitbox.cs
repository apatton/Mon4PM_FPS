using UnityEngine;

// damage receiver
public class Hitbox : MonoBehaviour
{
    public float multiplier = 1f;


    public void ReceiveDamage(int incomingDamage)
    {
        // calculate total damage
        float outgoingDamage = incomingDamage * multiplier;

        // find my health script and deal damage to it
        Health health = GetComponentInParent<Health>();
        health.ApplyDamage((int)outgoingDamage);
    }

}
