using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct DamageData
{
    public int baseDamage;
    public float criticalMultiplier;
    public bool isCriticalHit;
    public GameObject damageSource;

    //Abilities
    public int zombiesToPierceCount;
    public int explosionDamage;
    public float explosionRadius;

    public DamageData(int baseDamage, GameObject source)
    {
        this.baseDamage = baseDamage;
        this.criticalMultiplier = 1f;
        this.isCriticalHit = false;
        this.damageSource = source;

        //Abilities
        this.zombiesToPierceCount = 0;
        this.explosionDamage = 0;
        this.explosionRadius = 0;
    }

    public int CalculateFinalDamage()
    {
        return Mathf.RoundToInt(baseDamage * (isCriticalHit ? criticalMultiplier : 1f));
    }
}
