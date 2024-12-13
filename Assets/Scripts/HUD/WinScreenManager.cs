using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WinScreenManager : MenuBase
{
    public TextMeshProUGUI timeToBeatGameText;
    public TextMeshProUGUI inGameTimer;

    public override void OpenMenu()
    {
        base.OpenMenu();

        timeToBeatGameText.text = inGameTimer.text;
    }
}
