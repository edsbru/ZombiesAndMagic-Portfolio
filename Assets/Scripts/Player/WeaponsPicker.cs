using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponsPicker : MonoBehaviour
{
    [SerializeField] private string weapon1inputKey = "Weapon1";
    [SerializeField] private string weapon2inputKey = "Weapon2";
    [SerializeField] private string weapon3inputKey = "Weapon3";
    [SerializeField] private string devWeaponinputKey = "DevWeapon";

    [SerializeField] private WeaponScriptableObject weapon1Data;
    [SerializeField] private WeaponScriptableObject weapon2Data;
    [SerializeField] private WeaponScriptableObject weapon3Data;
    [SerializeField] private WeaponScriptableObject devWeaponData;

    [SerializeField] private Sprite reticleSprite1;
    [SerializeField] private Sprite reticleSprite2;
    [SerializeField] private Sprite reticleSprite3;

    [SerializeField] private GameObject reticleGameObject;
    [SerializeField] private GameObject sniperGameObject;
    [SerializeField] private GameObject shotgunGameObject;
    [SerializeField] private GameObject smgGameObject;
    [SerializeField] private GameObject devWeaponGameObject;

    private ShootingHandler shootingHandler;

    private int weaponIndex = 0;

    private void Awake()
    {
        shootingHandler = GetComponent<ShootingHandler>();
    }

    void Update()
    {
        if(Time.deltaTime <=0f)
        {
            return;
        }

        if(Input.mouseScrollDelta.magnitude != 0f)
        {
            weaponIndex += (int)Input.mouseScrollDelta.y;
            if (weaponIndex < 0)
            {
                weaponIndex = 2;
            }
            else if (weaponIndex > 2)
            {
                weaponIndex = 0;
            }
        }
        if (Input.GetButtonDown(devWeaponinputKey))
        {
            weaponIndex = -1;
            shootingHandler.SetCurrentWeaponData(devWeaponData);
            reticleGameObject.GetComponent<Image>().sprite = reticleSprite1;
            sniperGameObject.SetActive(false);
            shotgunGameObject.SetActive(false);
            smgGameObject.SetActive(false);
            devWeaponGameObject.SetActive(true);
        }
        else if (weaponIndex == 0)
        {
            shootingHandler.SetCurrentWeaponData(weapon1Data);
            reticleGameObject.GetComponent<Image>().sprite = reticleSprite1;
            sniperGameObject.SetActive(true);
            shotgunGameObject.SetActive(false);
            smgGameObject.SetActive(false);
            devWeaponGameObject.SetActive(false);
        }
        else if (weaponIndex == 1)
        {
            shootingHandler.SetCurrentWeaponData(weapon2Data);
            reticleGameObject.GetComponent<Image>().sprite = reticleSprite2;
            sniperGameObject.SetActive(false);
            shotgunGameObject.SetActive(true);
            smgGameObject.SetActive(false);
            devWeaponGameObject.SetActive(false);
        }
        else if (weaponIndex == 2)
        {
            shootingHandler.SetCurrentWeaponData(weapon3Data);
            reticleGameObject.GetComponent<Image>().sprite = reticleSprite3;
            sniperGameObject.SetActive(false);
            shotgunGameObject.SetActive(false);
            smgGameObject.SetActive(true);
            devWeaponGameObject.SetActive(false);
        }
       
    }
}