using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public ShootingHandler shootingHandler;
    public UpgradesMenuManager upgradesMenu;
    public MouseLook mouseLookRef;

    private void Start()
    {
        shootingHandler.InitializeWeaponInstances();

        upgradesMenu.sniperWeaponInstance = shootingHandler.sniperInstance;
        upgradesMenu.shotgunWeaponInstance = shootingHandler.shotgunInstance;
        upgradesMenu.smgWeaponInstance = shootingHandler.smgInstance;

        upgradesMenu.InitWeaponButtons();

        StartCoroutine(EnableCameraMovement());
    }

    IEnumerator EnableCameraMovement()
    {
        yield return new WaitForSeconds(0.2f);
        mouseLookRef.enabled = true;
    }
}
