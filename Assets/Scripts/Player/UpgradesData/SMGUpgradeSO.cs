using UnityEngine;

[CreateAssetMenu(fileName = "SMGUpgradeSO", menuName = "ScriptableObjects/Upgrades/SMG Upgrade")]
public class SMGUpgradeSO : UpgradeScriptableObject
{
    public int[] baseDamageByLevel = new int[4];
    public int[] pierceCountByLevel = new int[4];
}