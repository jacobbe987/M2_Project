using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameFormulas
{
   public static bool HasElementAdvantage (ELEMENT attackElement, Hero defender)
    {
        if (attackElement == defender.GetWeaknessElement())
        {
            return true;
        }
        else
            return false;
    }

    public static bool HasElementDisadvantage(ELEMENT attackElement, Hero defender)
    {
        if (attackElement == defender.GetResistanceElement())
        {
            return true;
        }
        else
            return false;
    }
    public static float EvaluateElementalModifier(ELEMENT attackElement, Hero defender)
    {
        float modifier;
        if (HasElementAdvantage(attackElement, defender) == true)
        {
            modifier = 1.5f;
            return modifier;
        }
        else if (HasElementDisadvantage(attackElement, defender) == true)
        {
            modifier = 0.5f;
            return modifier;
        }
        else
        {
            modifier = 1f;
            return modifier;
        }
    }

    public static bool hasHit(Stats attacker, Stats defender)
    {
        int hitChance = attacker.aim - defender.eva;
        int randomHitChanceValue = Random.Range(0, 100);
        if (randomHitChanceValue > hitChance)
        {
            Debug.Log("MISS");
            Debug.Log($"random {randomHitChanceValue} , hitchance {hitChance}");
            return false;
        }
        else
            return true;
    }

    public static bool isCrit(int critValue)
    {
        int randomCritValue = Random.Range(0, 100);
        if (critValue > randomCritValue)
        {
            Debug.Log("CRIT");
            return true;
        }
        else
            return false;
    }

    public static int CalculateDamage(Hero attacker, Hero defender)
    {
        Stats attackerStats = Stats.Sum(attacker.GetBaseStats(), attacker.GetWeapon().GetBonusStats()); // <- somma delle stats dell'attacker e defender con quelle dell'arma equipaggiata
        Stats defenderStats = Stats.Sum(defender.GetBaseStats(), defender.GetWeapon().GetBonusStats());

        int attackerValue = attackerStats.atk;  // <- valore di attacco dell'attacker
        int defenderValue;

        Weapon weaponAttacker = attacker.GetWeapon();
        if (weaponAttacker.GetDmgType() == DAMAGE_TYPE.PHYSICAL)
        {
            defenderValue = defenderStats.def;
        }
        else
        {
            defenderValue = defenderStats.res;
        }

        int basedmg = attackerValue - defenderValue;

        float dmgWithElemMod = basedmg * EvaluateElementalModifier(weaponAttacker.GetElementType(), defender);
        int dmg = Mathf.RoundToInt(dmgWithElemMod);
        int finalDmg;
        if (isCrit(attackerStats.crt) == true)
        {
            finalDmg = dmg * 2;
        }
        else
        {
            finalDmg = dmg;
        }

        if (finalDmg < 0)
        {
            finalDmg = 0;
        }
        return finalDmg;
    }
}
