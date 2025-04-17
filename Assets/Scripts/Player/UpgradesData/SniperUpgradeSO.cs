using UnityEngine;

[CreateAssetMenu(fileName = "SniperUpgradeSO", menuName = "ScriptableObjects/Upgrades/Sniper Upgrade")]
public class SniperUpgradeSO : UpgradeScriptableObject
{
    public int[] baseDamageByLevel = new int[4];
    public float[] critMultiplierByLevel = new float[4];
}