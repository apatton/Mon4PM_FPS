using UnityEngine;

[CreateAssetMenu(fileName = "MeleeType", menuName = "Scriptable Objects/MeleeType")]
public class MeleeType : ItemType
{
    public string animationTrigger = "Swing";

    public int damage = 10;
    public float attackSpeed = 1f;
    
    [Range(0,100)]
    public float critChance = 0;
    public float critMultiplier = 2f;

    public int treeDamage = 0;
    public int rockDamage = 0;

    public AudioClip attackSound;
    public AudioClip critSound;
}
