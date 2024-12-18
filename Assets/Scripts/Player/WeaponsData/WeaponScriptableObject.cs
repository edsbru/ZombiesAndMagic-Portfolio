using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponScriptable", menuName = "ScriptableObjects/WeaponScriptableObject", order = 1)]
public class WeaponScriptableObject : ScriptableObject
{
    public GameObject bulletPrefab;
    public float fireRate = 1f;
    public int bulletsToSpawn = 1;
    public float shootingRadius = 0f;
    public bool isAutomatic = false;
    public float camShakeDuration;
    public float camShakeMagnitude;
}
