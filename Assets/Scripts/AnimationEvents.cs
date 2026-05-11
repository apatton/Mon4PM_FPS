using UnityEngine;

public class AnimationEvents : MonoBehaviour
{

    public void ActivateHitbox()
    {
        var coll = GetComponentInChildren<Collider>();  // melee collider
        coll.enabled = true;

        print("AnimationEvents::ActivateHitbox -> " + coll.gameObject.name);

        // reset hitEnemy bool
        var melee = GetComponentInChildren<Melee>();
        melee.hasHitEnemy = false;
    }

    public void DeactivateHitbox()
    {
        var coll = GetComponentInChildren<Collider>();
        coll.enabled = false;

        print("AnimationEvents::DeactivateHitbox -> " + coll.gameObject.name);
    }

}
