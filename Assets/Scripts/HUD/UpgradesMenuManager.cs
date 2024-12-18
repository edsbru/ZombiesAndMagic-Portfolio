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
    private void Start()
    {
        closeUpgradesMenuButton.onClick.AddListener(CloseMenu);
    }
}
