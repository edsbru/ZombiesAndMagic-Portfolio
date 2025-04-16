using UnityEngine;

public enum WeaponType { Sniper, Shotgun, SMG, Melee }

[CreateAssetMenu(fileName = "WeaponScriptable", menuName = "ScriptableObjects/WeaponScriptableObject", order = 1)]
public class WeaponScriptableObject : ScriptableObject
{
    [Header("Weapon Type")]
    public WeaponType weaponType;
    
    [Header("Firing")]
    public GameObject bulletPrefab;
    public float fireRate = 1f;
    public int bulletsToSpawn = 1;
    public float shootingRadius = 0f;
    public bool isAutomatic = false;

    [Header("Camera Shake")]
    public float camShakeDuration;
    public float camShakeMagnitude;
    
    [Header("Upgrade Reference")]
    public UpgradeScriptableObject upgradeData;
}