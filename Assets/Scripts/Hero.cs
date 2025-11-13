using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class Hero
{
    [SerializeField] private string name;
    [SerializeField] private int hp;
    [SerializeField] private Stats baseStats;
    [SerializeField] private ELEMENT resistance;
    [SerializeField] private ELEMENT weakness;
    [SerializeField] private Weapon weapon;



    // constructor per l'hero
    public Hero (string name, int hp, Stats baseStats, ELEMENT resistance, ELEMENT weakness, Weapon weapon)
    {
        SetName(name);
        SetHp(hp);
        SetBaseStats(baseStats);
        SetResistanceElement(resistance);
        SetWeaknessElement(weakness);
        SetWeapon(weapon);
    }

    // getter e setter per tutte le variabili
    public string GetName()
    {
        return name;
    }

    public void SetName (string name)
    {
        this.name = name;
    }

    public int GetHp()
    {
        return hp;
    }

    public void SetHp(int hp)
    {
        this.hp = hp;
    }

    public Stats GetBaseStats()
    {
        return baseStats;
    }

    public void SetBaseStats(Stats baseStats)
    {
        this.baseStats = baseStats;
    }

    public ELEMENT GetResistanceElement()
    {
        return resistance;
    }

    public void SetResistanceElement(ELEMENT resistanceElement)
    {
        resistance = resistanceElement;
    }

    public ELEMENT GetWeaknessElement()
    {
        return weakness;
    }

    public void SetWeaknessElement(ELEMENT weaknessElement)
    {
        resistance = weaknessElement;
    }

    public Weapon GetWeapon()
    {
        return weapon;
    }

    public void SetWeapon(Weapon weapon)
    {
        this.weapon = weapon;
    }

    // funzioni che gestiscono gli hp dell'hero

    public void AddHp (int amount)  // <- quando gli vengono aggiunti degli hp
    {
        int hpVariation = hp + amount;
        SetHp(hpVariation);
    }

    public void TakeDmg(int dmg)    // <- quando prende danno
    {
        AddHp(-dmg);
    }


    // controllo per vedere se l'hero e' ancora in vita
    public bool isAlive()
    {
        if (hp > 0)
        {
            return true;
        }
        else
            return false;
    }
}
