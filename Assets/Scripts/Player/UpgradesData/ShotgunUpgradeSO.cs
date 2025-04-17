using UnityEngine;

[CreateAssetMenu(fileName = "ShotgunUpgradeSO", menuName = "ScriptableObjects/Upgrades/Shotgun Upgrade")]
public class ShotgunUpgradeSO : UpgradeScriptableObject
{
    public int[] baseDamageByLevel = new int[4];
    public int[] explosionDamageByLevel = new int[4];
}