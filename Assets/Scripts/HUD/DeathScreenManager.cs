using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;

public class DeathScreenManager : MenuBase
{
    public TextMeshProUGUI timeTillDeathText;
    public TextMeshProUGUI inGameTimer;
    public AudioClip playerDeadSound;
    public AudioSource bgmAudioSource;
    public override void OpenMenu()
    {
        base.OpenMenu();
        timeTillDeathText.text = inGameTimer.text;
        SoundManager.instance.PlaySFX(playerDeadSound,0f);
        bgmAudioSource.Stop();
    }
}
