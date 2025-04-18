using UnityEngine;

public class GameManager : MonoBehaviour
{
    public ShootingHandler shootingHandler;
    public UpgradesMenuManager upgradesMenu;

    private void Start()
    {
        shootingHandler.InitializeWeaponInstances();

        upgradesMenu.sniperWeaponInstance = shootingHandler.sniperInstance;
        upgradesMenu.shotgunWeaponInstance = shootingHandler.shotgunInstance;
        upgradesMenu.smgWeaponInstance = shootingHandler.smgInstance;

        upgradesMenu.InitWeaponButtons();
    }
}
