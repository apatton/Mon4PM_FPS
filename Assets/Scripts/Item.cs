using UnityEngine;
using UnityEngine.InputSystem;


public class Item : MonoBehaviour
{
    public ItemType itemType;

    // protected -> inherited private variables
    protected Animator animator;
    protected PlayerInventory inv;

    public virtual void OnPickup(PlayerInventory i)
    {
        inv = i;
        animator = GetComponentInParent<Animator>();
    }

    public virtual void OnEquip()
    {
    }

    public virtual void SetUI()
    {
        inv.ammoPanel.SetActive(false);
    }

    //
    //  INPUT SYSTEM ACTIONS
    //
    public virtual void OnAttack(InputValue value) { }
    public virtual void OnReload(InputValue value) { }
}