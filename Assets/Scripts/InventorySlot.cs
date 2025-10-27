using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class InventorySlot : MonoBehaviour
{
    // variables
    public Sprite emptySprite;
    public Image itemImage;
    public Image highlightImage;
    public TMP_Text itemNumber;

    // properties (C# getters/setters)
    //  (functions that look like variables)

    private Gun gun;    // the variable backing the property
    public Gun Gun  // property 
    {
        get { return gun; }
        set
        {
            gun = value;

            if (gun != null)
            {
                itemImage.sprite = gun.gunType.gunSprite;
                gun.gameObject.SetActive(active);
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
            if (Gun != null)
                Gun.gameObject.SetActive(active);
        }
    }


}
