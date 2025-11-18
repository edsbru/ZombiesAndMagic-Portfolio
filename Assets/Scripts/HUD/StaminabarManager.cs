using UnityEngine;
using UnityEngine.UI;

public class StaminabarManager : MonoBehaviour
{
    public Slider slider;
    public PlayerMovement playerMovement;

    void Start()
    {
        SetUIStaminabarMax(playerMovement.GetCurrentStamina());
    }

    void Update()
    {
        SetUIStaminabar(playerMovement.GetCurrentStamina());
    }


    public void SetUIStaminabar(float currentStamina)
    {
        slider.value = currentStamina;
    }

    public void SetUIStaminabarMax(float maxStamina)
    {
        slider.maxValue = maxStamina;
        SetUIStaminabar(maxStamina);
    }
}
