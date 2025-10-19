using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHp = 100;
    public int maxArmor = 100;

    public int hp = 100;
    public int armor = 50;

    public float armorAbsorbRatio = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ApplyDamage(int damage)
    {
        if (armor > 0)  // apply armor
        {
            // calculate how much damage is prevented by armor
            int damageAbsorbed = (int)(damage * armorAbsorbRatio);
            // armor:50%        15 dmg -> 7 absorbed
            // truncation: 7.5 (float) -> 7 (int)

            // can't absorb more damage than we have armor
            if (damageAbsorbed > armor)
            {
                // armor: 3 --> damageAbsorbed: 7 --> 3
                damageAbsorbed = armor;
            }

            // reduce the armor by the amount absorbed
            armor = armor - damageAbsorbed;
            // case1: armor --> 3-3 = 0     case2: armor --> 100-7 = 93

            // reduce damage by the amount absorbed
            //      case1: damage --> 15-3 = 12 remaining        case2: damage --> 15-7 = 8 remaining
            damage = damage - damageAbsorbed;
            print(gameObject.name + "took armor damage: " + damageAbsorbed);
        }

        // remaining damage is applied to hp
        print(gameObject.name + " took damage: " + damage);
        hp = hp - damage;

        if (hp <= 0)
        {
            print("I'm dead!");

            //TODO: dying
            Destroy(gameObject);
        }
    }

}
