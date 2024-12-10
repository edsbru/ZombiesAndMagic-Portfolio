using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class ShootingHandler : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponScriptableObject currentWeaponData;
    [SerializeField] private Transform firePivotPoint;
    public MouseLook mouseLook;

    [Header("Object Pool")]
    public List<GameObject> pooledObjects = new List<GameObject>();
    public GameObject objectToPool;
    public int amountToPool;

    private bool _isFiring = false;
    private void Start()
    {
        GameObject tmp;
        for (int i = 0; i < amountToPool; i++)
        {
            tmp = Instantiate(objectToPool);
            tmp.SetActive(false);
            pooledObjects.Add(tmp);
        }
    }

    void Update()
    {
        if (CanFire())
        {
            if (Input.GetButtonDown("Fire1"))
            {
                Fire();
            }

            if (Input.GetButtonDown("Fire2"))
            {
                //todo: FIRE BURST
                Fire();
            }
        }

    }

    public void SetCurrentWeaponData(WeaponScriptableObject weaponData)
    {
        this.currentWeaponData = weaponData;
    }

    private bool CanFire()
    {
        return !_isFiring;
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
        _isFiring = true;
        yield return new WaitForSeconds(currentWeaponData.fireRate);
        _isFiring = false;
    }

    public GameObject GetPooledObject()
    {
        for (int i = 0; i < amountToPool; i++)
        {
            if (!pooledObjects[i].activeInHierarchy)
            {
                return pooledObjects[i];
            }
        }
        return null;
    }
}