using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UpgradesMenuManager : MenuBase
{
    [SerializeField] private Button closeUpgradesMenuButton;

    private void Start()
    {
        closeUpgradesMenuButton.onClick.AddListener(CloseMenu);
    }
}
