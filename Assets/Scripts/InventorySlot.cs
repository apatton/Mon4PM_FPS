using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class InventorySlot : MonoBehaviour
{
    // variables
    public Sprite emptySprite;
    public Image itemImage;
    public Image highlightImage;
    public TMP_Text itemNumber;

    // properties (C# getters/setters)
    //  (functions that look like variables)

    private Item item;    // the variable backing the property
    public Item Item  // property 
    {
        get { return item; }
        set
        {
            item = value;

            if (item != null)
            {
                itemImage.sprite = item.itemType.uiSprite;
                item.gameObject.SetActive(active);
            }
            else
            {
                itemImage.sprite = emptySprite;
            }
        }
    }

    private bool active = false;
    public bool Active
    {
        get { return active; }
        set
        {
            active = value;

            // set highlight
            highlightImage.enabled = active;

            // hide old gun
            if (Item != null)
                Item.gameObject.SetActive(active);
        }
    }


}
