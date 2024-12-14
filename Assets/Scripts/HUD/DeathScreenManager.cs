using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeathScreenManager : MenuBase
{
    public TextMeshProUGUI timeTillDeathText;
    public TextMeshProUGUI inGameTimer;

    public override void OpenMenu()
    {
        base.OpenMenu();

        timeTillDeathText.text = inGameTimer.text;
    }
}
