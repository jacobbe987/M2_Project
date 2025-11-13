using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class M2ProjectTest : MonoBehaviour
{

    [SerializeField] private Hero a;
    [SerializeField] private Hero b;

    private void Update()
    {
        if (a.isAlive() == false || b.isAlive() == false)
        {
            return;
        }

        Stats aStats = Stats.Sum(a.GetBaseStats(), a.GetWeapon().GetBonusStats());
        Stats bStats = Stats.Sum(b.GetBaseStats(), a.GetWeapon().GetBonusStats());

        int aSpeed = aStats.spd;
        int bSpeed = bStats.spd;

        if (aSpeed > bSpeed)
        {
            Fighting(a, b);
            if (b.isAlive() == true)
            {
                Fighting(b, a);
            }
        }
        else
        {
            Fighting(b, a);
            if (a.isAlive() == true)
            {
                Fighting(a, b);
            }
        }
    }

    private void Fighting(Hero att, Hero def)
    {

        Debug.Log($"Attaccante = {att.GetName()} Difensore = {def.GetName()}");
        Stats attStats = Stats.Sum(att.GetBaseStats(), att.GetWeapon().GetBonusStats());
        Stats defStats = Stats.Sum(def.GetBaseStats(), def.GetWeapon().GetBonusStats());

        if (GameFormulas.hasHit(attStats, defStats) == true)
        {
            ELEMENT elementType = att.GetWeapon().GetElementType();
            if (GameFormulas.HasElementAdvantage(elementType, def) == true)
            {
                Debug.Log("WEAKNESS");
            }
            else if (GameFormulas.HasElementDisadvantage(elementType, def) == true)
            {
                Debug.Log("RESIST");
            }
            int dmg = GameFormulas.CalculateDamage(att, def);
            Debug.Log($"il danno fatto e' di {dmg}");
            def.TakeDmg(dmg);
        }

        if (def.isAlive() == false)
        {
            Debug.Log($"{att.GetName()} ha sconfitto {def.GetName()}");
        }
    }
}
