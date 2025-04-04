using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class ShootingHandler : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponScriptableObject currentWeaponData;
    [SerializeField] private Transform firePivotPoint;
    public MouseLook mouseLook;
    public CameraShake cameraShake;
    private bool isFiring;
    private bool isShaking;

    void Update()
    {
        if (CanFire())
        {
            if (currentWeaponData.isAutomatic)
            {
                if (Input.GetButton("Fire1"))
                {
                    Fire();

                    if (!isShaking)
                    {
                        isShaking = true;

                        StartCoroutine(cameraShake.ShakeCamera(
                            currentWeaponData.camShakeDuration,
                            currentWeaponData.camShakeMagnitude,
                            () =>
                            {
                                isShaking = false;

                                if (currentWeaponData.isAutomatic && Input.GetButton("Fire1")) 
                                {
                                    isShaking = true;
                                    StartCoroutine(cameraShake.ShakeCamera(
                                        currentWeaponData.camShakeDuration,
                                        currentWeaponData.camShakeMagnitude,
                                        () => isShaking = false)
                                    );
                                }
                            }
                        ));
                    }
                }
            }

            else
            {
                if (Input.GetButtonDown("Fire1"))
                {
                    Fire();
                    if (!isShaking)
                    {
                        isShaking = true;
                        StartCoroutine(cameraShake.ShakeCamera(
                            currentWeaponData.camShakeDuration,
                            currentWeaponData.camShakeMagnitude,
                            () => isShaking = false
                        ));
                    }
                }
            }
        }
    }

    public void SetCurrentWeaponData(WeaponScriptableObject weaponData)
    {
        currentWeaponData = weaponData;
    }

    private bool CanFire()
    {
        return !isFiring;
    }

    public void Fire()
    {
        for(int i = 0; i < currentWeaponData.bulletsToSpawn; i++)
        {
            FireOneBullet();
        }

        StartCoroutine(WaitTimeBetweenBullets());
    }

    private void FireOneBullet()
    {
        if (mouseLook.camRaycastHit.collider == null)
        {
            firePivotPoint.forward = mouseLook.transform.forward;
        }
        else
        {
            float rad = currentWeaponData.shootingRadius;
            float offsetX = Random.Range(-rad, rad);
            float offsetY = Random.Range(-rad, rad);
            Vector3 targetOffset = new Vector3(offsetX, offsetY, 0);
            firePivotPoint.LookAt(mouseLook.camRaycastHit.point + targetOffset);
        }

        GameObject bullet = Instantiate(currentWeaponData.bulletPrefab, firePivotPoint.position, firePivotPoint.rotation);
        Destroy(bullet, 10);
    }

    IEnumerator WaitTimeBetweenBullets()
    {
        isFiring = true;
        yield return new WaitForSeconds(currentWeaponData.fireRate);
        isFiring = false;
    }
}