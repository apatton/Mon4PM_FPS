using UnityEngine;

[CreateAssetMenu(fileName = "AmmoType", menuName = "Scriptable Objects/AmmoType")]
public class AmmoType : ScriptableObject
{

    public string ammoName = "Light";
    public Sprite ammoSprite;
    public int maxAmmo = 500;

}
