using UnityEngine;

[CreateAssetMenu(fileName = "ShotgunUpgradeSO", menuName = "ScriptableObjects/Upgrades/Shotgun Upgrade")]
public class ShotgunUpgradeSO : UpgradeScriptableObject
{
    public int[] baseDamageByLevel = new int[3];          // [22, 28, 35]
    public int[] explosionDamageByLevel = new int[3];     // [6, 10, 13]
}