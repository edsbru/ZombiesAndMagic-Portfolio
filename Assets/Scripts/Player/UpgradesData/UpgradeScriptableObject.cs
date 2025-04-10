using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeScriptableObject : ScriptableObject
{
    [TextArea(1, 10)]
    public string upgradeInfoText;         
}
