using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponInstance : MonoBehaviour
{
    public WeaponScriptableObject data;
    public int currentWeaponLevel = 0;

    public WeaponInstance(WeaponScriptableObject weaponData)
    {
        this.data = weaponData;
    }

    public void UpgradeWeapon()
    {
        if (currentWeaponLevel < 3) 
            currentWeaponLevel++;
        Debug.Log($"[WeaponInstance] Upgraded to level {currentWeaponLevel}");
    }

    public bool IsMaxLevel()
    {
        return currentWeaponLevel >= 3;
    }

    public int GetDamage()
    {
        if (data.upgradeData is SniperUpgradeSO sniper)
            return sniper.baseDamageByLevel[currentWeaponLevel];
        if (data.upgradeData is ShotgunUpgradeSO shotgun)
            return shotgun.baseDamageByLevel[currentWeaponLevel];
        if (data.upgradeData is SMGUpgradeSO smg)
            return smg.baseDamageByLevel[currentWeaponLevel];

        return 10;
    }

    public float GetCritMultiplier()
    {
        if (data.upgradeData is SniperUpgradeSO sniper)
            return sniper.critMultiplierByLevel[currentWeaponLevel];
        return 1.5f;
    }

    public int GetExplosionDamage()
    {
        if (data.upgradeData is ShotgunUpgradeSO shotgun)
            return shotgun.explosionDamageByLevel[currentWeaponLevel];
        return 0;
    }

    public int GetPierceCount()
    {
        if (data.upgradeData is SMGUpgradeSO smg)
            return smg.pierceCountByLevel[currentWeaponLevel];
        return 0;
    }
}