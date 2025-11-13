using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class Weapon
{

    [SerializeField] private string name;
    [SerializeField] private DAMAGE_TYPE dmgType;
    [SerializeField] private ELEMENT elem;
    [SerializeField] private Stats bonusStats;


    public Weapon(string name, DAMAGE_TYPE dmgType, ELEMENT elem, Stats bonusStats)
    {
        SetName(name);
        SetDmgType(dmgType);
        SetElementType(elem);
        SetBonusStats(bonusStats);


    }

    public string GetName()
    {
        return name;
    }

    public void SetName(string name)
    {
        this.name = name;
    }

    public DAMAGE_TYPE GetDmgType()
    {
        return dmgType;
    }

    public void SetDmgType(DAMAGE_TYPE dmgType)
    {
        this.dmgType = dmgType;
    }
    public ELEMENT GetElementType()
    {
        return elem;
    }

    public void SetElementType(ELEMENT elemType)
    {
        this.elem = elemType;
    }

    public Stats GetBonusStats()
    {
        return bonusStats;
    }

    public void SetBonusStats(Stats weaponStats)
    {
        bonusStats = weaponStats;
    }
}
