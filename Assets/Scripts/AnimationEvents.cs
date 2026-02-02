using UnityEngine;

public class AnimationEvents : MonoBehaviour
{

    public void ActivateHitbox()
    {
        var coll = GetComponentInChildren<Collider>();
        coll.enabled = true;

        print("AnimationEvents::ActivateHitbox -> " + coll.gameObject.name);
    }

    public void DeactivateHitbox()
    {
        var coll = GetComponentInChildren<Collider>();
        coll.enabled = false;

        print("AnimationEvents::DeactivateHitbox -> " + coll.gameObject.name);
    }

}
