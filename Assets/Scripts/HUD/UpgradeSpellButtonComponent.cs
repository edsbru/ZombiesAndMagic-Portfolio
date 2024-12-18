using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UpgradeSpellButtonComponent : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI upgradesInfoText;

    [SerializeField] private UpgradeScriptableObject spellData;

    public void DisplaySpellInfo()
    {
        upgradesInfoText.text = spellData.upgradeInfoText;
    }
}
