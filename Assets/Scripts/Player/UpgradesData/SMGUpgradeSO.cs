using UnityEngine;

[CreateAssetMenu(fileName = "SMGUpgradeSO", menuName = "ScriptableObjects/Upgrades/SMG Upgrade")]
public class SMGUpgradeSO : UpgradeScriptableObject
{
    public int[] baseDamageByLevel = new int[3];         // [13, 16, 20]
    public int[] pierceCountByLevel = new int[3];        // [2, 3, 5]
}