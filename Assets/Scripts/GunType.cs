using UnityEngine;

[CreateAssetMenu(fileName = "GunType", menuName = "Scriptable Objects/GunType")]
public class GunType : ScriptableObject
{
    // gun type properties - ScriptableObject
    public string displayName = "New Gun";


    public bool isAutomatic = false;
    public float fireRate = 10f;
    public int damage = 10;
    public int maxAmmo = 30;
    public float reloadTime = 1.5f;

    public Sprite gunSprite;
    public AmmoType ammoType;
}
