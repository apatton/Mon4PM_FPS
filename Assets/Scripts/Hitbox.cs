using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public float multiplier = 1f;



    public void ReceiveDamage(int incomingDamage)
    {
        Health health = GetComponentInParent<Health>();

        float outgoingDamage = incomingDamage * multiplier;
        
        health.ApplyDamage((int)outgoingDamage);
    }

}
