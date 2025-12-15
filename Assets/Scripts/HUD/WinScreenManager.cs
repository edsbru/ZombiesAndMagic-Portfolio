using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WinScreenManager : MenuBase
{
    public TextMeshProUGUI timeToBeatGameText;
    public TextMeshProUGUI inGameTimer;
    public AudioClip winSFX;

    public override void OpenMenu()
    {
        base.OpenMenu();
        SoundManager.instance.PlaySFX(winSFX, 0f);
        timeToBeatGameText.text = inGameTimer.text;
    }
}
