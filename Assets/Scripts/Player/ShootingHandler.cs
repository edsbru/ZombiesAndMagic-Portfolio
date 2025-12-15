using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class ShootingHandler : MonoBehaviour
{
    [Header("Weapon ScriptableObjects")]
    [SerializeField] private WeaponScriptableObject sniperData;
    [SerializeField] private WeaponScriptableObject shotgunData;
    [SerializeField] private WeaponScriptableObject smgData;
    [SerializeField] private WeaponScriptableObject devData;

    [Header("References")]
    [SerializeField] private Transform firePivotPoint;
    public MouseLook mouseLook;
    public CameraShake cameraShake;

    public WeaponInstance sniperInstance;
    public WeaponInstance shotgunInstance;
    public WeaponInstance smgInstance;
    public WeaponInstance devInstance;

    private WeaponInstance currentWeapon;
    private bool isFiring;

    public void InitializeWeaponInstances()
    {
        sniperInstance = new WeaponInstance(sniperData);
        shotgunInstance = new WeaponInstance(shotgunData);
        smgInstance = new WeaponInstance(smgData);
        devInstance = new WeaponInstance(devData);

        SetCurrentWeaponData(sniperData);
    }

    private void Update()
    {
        if (Time.deltaTime <= 0f)
        {
            return;
        }
        if (!CanFire()) return;

        if (currentWeapon.data.isAutomatic)
        {
            if (Input.GetButton("Fire1"))
                Fire();
        }
        else
        {
            if (Input.GetButtonDown("Fire1"))
                Fire();
        }
    }

    public void SetCurrentWeaponData(WeaponScriptableObject weaponData)
    {
        if (weaponData == sniperData)
            currentWeapon = sniperInstance;
        else if (weaponData == shotgunData)
            currentWeapon = shotgunInstance;
        else if (weaponData == smgData)
            currentWeapon = smgInstance;
        else if (weaponData == devData)
            currentWeapon = devInstance;
    }

    private bool CanFire() => !isFiring;

    public void Fire()
    {
        for (int i = 0; i < currentWeapon.data.bulletsToSpawn; i++)
            FireOneBullet();

        cameraShake.StartShake(currentWeapon.data.camShakeDuration, currentWeapon.data.camShakeMagnitude);
        StartCoroutine(WaitTimeBetweenBullets());
    }

    private void FireOneBullet()
    {
        if (mouseLook.camRaycastHit.collider == null)
            firePivotPoint.forward = mouseLook.transform.forward;
        else
        {
            float rad = currentWeapon.data.shootingRadius;
            float offsetX = Random.Range(-rad, rad);
            float offsetY = Random.Range(-rad, rad);
            Vector3 targetOffset = new Vector3(offsetX, offsetY, 0);
            firePivotPoint.LookAt(mouseLook.camRaycastHit.point + targetOffset);
        }

        GameObject bullet = Instantiate(currentWeapon.data.bulletPrefab, firePivotPoint.position, firePivotPoint.rotation);
        BulletHandler handler = bullet.GetComponent<BulletHandler>();
        handler.weaponData = currentWeapon.data;
        handler.upgradeLevel = currentWeapon.currentWeaponLevel;

        Destroy(bullet, 10f);
    }

    private IEnumerator WaitTimeBetweenBullets()
    {
        isFiring = true;
        yield return new WaitForSeconds(currentWeapon.data.fireRate);
        isFiring = false;
    }
}