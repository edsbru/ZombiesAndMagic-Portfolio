using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "UpgradeScriptableObject", menuName = "ScriptableObjects/UpgradeScriptableObject", order = 2)]
public class UpgradeScriptableObject : ScriptableObject
{
    [TextArea(1, 10)]
    public string upgradeInfoText;
}
