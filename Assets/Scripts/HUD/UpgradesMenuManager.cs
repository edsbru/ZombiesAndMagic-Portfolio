using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradesMenuManager : MenuBase
{
    [SerializeField] private Button closeUpgradesMenuButton;
    [SerializeField] private Button buyButton;
    [SerializeField] private TextMeshProUGUI upgradeInfoText;
    [SerializeField] private TextMeshProUGUI currentPointsText;
    [SerializeField] private List<UpgradeScriptableObject> upgradeInfoList;
    [SerializeField] private AudioClip buyUpgradeClip;

    [Header("Weapon Instances")]
    public WeaponInstance sniperWeaponInstance;
    public WeaponInstance shotgunWeaponInstance;
    public WeaponInstance smgWeaponInstance;

    [Header("Upgrade Buttons")]
    [SerializeField] private List<Button> upgradeButtonsList;

    [Header("Upgrade Prices Text")]
    [SerializeField] private List<TextMeshProUGUI> upgradePricesList;

    [Header("Upgrade Costs")]
    [SerializeField] private List<int> upgradeCostsList;
    
    private List<int> currentUpgradeCostsList = new();

    private int selectedUpgradeIndex = -1;
    private void Awake()
    {
        currentUpgradeCostsList = new List<int>(upgradeCostsList);
    }
    private void Start()
    {
        closeUpgradesMenuButton.onClick.AddListener(CloseMenu);

        for (int i = 0; i < upgradeButtonsList.Count; i++) 
        {
            int index = i;
        }

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => TryPurchaseUpgrade(selectedUpgradeIndex));
        buyButton.interactable = false;
    }

    public void TriggerBuySound()
    {
        SoundManager.instance.PlaySFX(buyUpgradeClip);
    }

    public override void OpenMenu()
    {
        base.OpenMenu();
        StartCoroutine(DelayedUIUpdate());
    }

    private void UpdateUpgradeUI()
    {
        int currentPoints = ScoreManager.Instance.score;
        currentPointsText.text = currentPoints.ToString();

        for (int i = 0; i < upgradeButtonsList.Count; i++)
        {
            int currentLevel = GetWeaponLevel(i);
            if (IsWeaponMaxed(i))
            {
                upgradeButtonsList[i].interactable = false;
                upgradePricesList[i].color = Color.grey;
                upgradePricesList[i].text = "MAX";
            }
            else
            {
                int cost = currentUpgradeCostsList[i];
                bool canBuy = currentPoints >= currentUpgradeCostsList[i];
                
                upgradeButtonsList[i].interactable = canBuy;
                upgradePricesList[i].color = canBuy ? Color.black : Color.red;
                upgradePricesList[i].text = $"{currentUpgradeCostsList[i]}pts";
            }
        }
    }

    private void TryPurchaseUpgrade(int upgradeIndex)
    {
        //Chack upgrade selected
        if (upgradeIndex == -1)
        {
            Debug.Log("No upgrade selected.");
            return;
        }

        //Is already maxed?
        if (IsWeaponMaxed(upgradeIndex))
        {
            Debug.Log("Weapon already maxed.");
            return;
        }

        int cost = currentUpgradeCostsList[upgradeIndex];

        //Reject purchase
        if (ScoreManager.Instance.score < cost)
        {
            Debug.Log("Not enough PTS!");
            return;
        }

        //Remove points
        ScoreManager.Instance.RemoveScore(cost);

        //Apply upgrade
        switch (upgradeIndex)
        {
            case 0:
                sniperWeaponInstance.UpgradeWeapon();
                break;
            case 1:
                shotgunWeaponInstance.UpgradeWeapon();
                break;
            case 2:
                smgWeaponInstance.UpgradeWeapon();
                break;
            default:
                Debug.LogWarning("Invalid upgrade index.");
                break;
        }

        //Increase cost for next level
        IncreaseUpgradePrice(upgradeIndex);

        // Refresh UI and reset selection
        UpdateUpgradeUI();
        upgradeInfoText.text = "Click a button to view the upgrade details:";
        selectedUpgradeIndex = -1;
        buyButton.interactable = false;
    }

    private void IncreaseUpgradePrice(int index)
    {
        currentUpgradeCostsList[index] += 1000;
    }

    public void InitWeaponButtons()
    {
        currentUpgradeCostsList = new List<int>(upgradeCostsList);

        for (int i = 0; i < upgradeButtonsList.Count; i++)
        {
            int index = i;
            upgradeButtonsList[i].onClick.RemoveAllListeners();
            upgradeButtonsList[i].onClick.AddListener(() => SelectUpgrade(index));
        }

        UpdateUpgradeUI();
    }

    private void SelectUpgrade(int index)
    {
        selectedUpgradeIndex = index;

        if (index >= 0 && index < upgradeInfoList.Count)
        {
            upgradeInfoText.text = upgradeInfoList[index].upgradeInfoText;
        }

        bool isMaxed = IsWeaponMaxed(index);
        buyButton.interactable = !isMaxed;
    }
    private int GetWeaponLevel(int index)
    {
        return index switch
        {
            0 => sniperWeaponInstance.currentWeaponLevel,
            1 => shotgunWeaponInstance.currentWeaponLevel,
            2 => smgWeaponInstance.currentWeaponLevel,
            _ => -1
        };
    }

    private bool IsWeaponMaxed(int index)
    {
        return index switch
        {
            0 => sniperWeaponInstance.IsMaxLevel(),
            1 => shotgunWeaponInstance.IsMaxLevel(),
            2 => smgWeaponInstance.IsMaxLevel(),
            _ => true
        };
    }
    private IEnumerator DelayedUIUpdate()
    {
        yield return null;
        UpdateUpgradeUI();
    }
}