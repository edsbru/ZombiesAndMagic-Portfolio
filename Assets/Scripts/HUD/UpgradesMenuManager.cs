using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UpgradesMenuManager : MenuBase
{
    [SerializeField] private Button closeUpgradesMenuButton;
    [SerializeField] TextMeshProUGUI upgradeInfoText;
    public string spell1Info = "Increases overall damage and increases the damage multiplier when hitting a weak point \n" +
        "WEAPON DMG     Level 1: 30DMG | Level 2: 40DMG | Level 3: 50DMG\n" +
        "MULTIPLIER     Level 1: x1.60 | Level 2: x1.75 | Level 3: x2";
    public string spell2Info = "Increases overall damage and gain the ability to generate secondary damaging explosions where the projectiles impact\n" +
        "";
    public string spell3Info;
    private void Start()
    {
        closeUpgradesMenuButton.onClick.AddListener(CloseMenu);
    }
}
