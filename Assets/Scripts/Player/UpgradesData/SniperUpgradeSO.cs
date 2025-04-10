using UnityEngine;

[CreateAssetMenu(fileName = "SniperUpgradeSO", menuName = "ScriptableObjects/Upgrades/Sniper Upgrade")]
public class SniperUpgradeSO : UpgradeScriptableObject
{
    public int[] baseDamageByLevel = new int[3];         // [30, 40, 50]
    public float[] critMultiplierByLevel = new float[3]; // [1.6, 1.75, 2.0]
}