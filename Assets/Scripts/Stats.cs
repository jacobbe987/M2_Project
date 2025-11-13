using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public struct Stats
{
    public int atk;
    public int def;
    public int res;
    public int spd;
    public int crt;
    public int aim;
    public int eva;


    // costruttore per assegnare tutti i valori
    public Stats(int atk, int def, int res, int spd, int crt, int aim, int eva)
    {
        this.atk = atk;
        this.def = def;
        this.res = res;
        this.spd = spd;
        this.crt = crt;
        this.aim = aim;
        this.eva = eva;
    }


    // funzione che somma le statistiche di due stats
    public static Stats Sum(Stats stat1, Stats stat2)
    {
        Stats result = new Stats
        {
            atk = stat1.atk + stat2.atk,
            def = stat1.def + stat2.def,
            res = stat1.res + stat2.res,
            spd = stat1.spd + stat2.spd,
            crt = stat1.crt + stat2.crt,
            aim = stat1.aim + stat2.aim,
            eva = stat1.eva + stat2.eva,
        };
        return result;
    }
}