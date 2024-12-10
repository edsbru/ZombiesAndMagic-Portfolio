using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponsPicker : MonoBehaviour
{
    [SerializeField] private string weapon1inputKey = "Weapon1";
    [SerializeField] private string weapon2inputKey = "Weapon2";
    [SerializeField] private string weapon3inputKey = "Weapon3";

    [SerializeField] private WeaponScriptableObject weapon1Data;
    [SerializeField] private WeaponScriptableObject weapon2Data;
    [SerializeField] private WeaponScriptableObject weapon3Data;


    private ShootingHandler shootingHandler;

    private void Awake()
    {
        shootingHandler = GetComponent<ShootingHandler>();
    }

    void Update()
    {
        if(Input.GetButtonDown(weapon1inputKey))
        {
            shootingHandler.SetCurrentWeaponData(weapon1Data);
        }
        else if (Input.GetButtonDown(weapon2inputKey))
        {
            shootingHandler.SetCurrentWeaponData(weapon2Data);
        }
        else if (Input.GetButtonDown(weapon3inputKey))
        {
            shootingHandler.SetCurrentWeaponData(weapon3Data);
        }
    }
}
