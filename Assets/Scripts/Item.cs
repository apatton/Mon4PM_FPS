using UnityEngine;
using UnityEngine.InputSystem;


public class Item : MonoBehaviour
{
    public ItemType itemType;

    // protected -> inherited private variables
    protected Animator animator;
    protected PlayerInventory inv;

    /// <summary>
    /// Item was just added to Player's inventory
    /// </summary>
    public virtual void OnPickup(PlayerInventory i)
    {
        inv = i;
        animator = GetComponentInParent<Animator>();
    }

    /// <summary>
    /// Item just became the active item
    /// </summary>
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