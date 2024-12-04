using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class ShootingHandler : MonoBehaviour
{
    [Header("Weapon")]
    public int maxNumberBullets = 6;
    private int currentNumberBullets;
    public float cooldownTime = 0.1f;
    public float reloadTime = 1f;
    [SerializeField] private List<Transform> firePoints;
    public GameObject bulletPrefab;
    public MouseLook mouseLook;

    [Header("Object Pool")]
    //public static GenericGun SharedInstance;
    public List<GameObject> pooledObjects;
    public GameObject objectToPool;
    public int amountToPool;

    private bool _isReloading = false;
    private bool _isFiring = false;

    private void Awake()
    {
        //SharedInstance = this;
    }

    private void Start()
    {
        currentNumberBullets = maxNumberBullets;

        pooledObjects = new List<GameObject>();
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

    private bool CanFire()
    {
        return !_isReloading && !_isFiring;
    }

    public void Fire()
    {
        int randomPoint = Random.Range(0, firePoints.Count);
        Transform firePointTransform = firePoints[randomPoint];
        //firePointTransform lookat hitpoint del raycast la camara
        if(mouseLook.camRaycastHit.collider == null)
        {
            firePointTransform.forward = mouseLook.transform.forward;
        }
        else
        {
            firePointTransform.LookAt(mouseLook.camRaycastHit.point);
        }

        RaycastHit hitInfo;
        Physics.Raycast(firePointTransform.position, firePointTransform.forward, out hitInfo, Mathf.Infinity);
        Debug.DrawLine(firePointTransform.position, hitInfo.point, Color.red, 10f);

        //Vector3 direction = hitInfo.point - firePointTransform.position;
        //direction.Normalize();

        //Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, direction);
        GameObject bullet = Instantiate(bulletPrefab, firePointTransform.position, firePointTransform.rotation);
        Destroy(bullet, 10);

        StartCoroutine(WaitTimeBetweenBullets());

        currentNumberBullets--;

        if (currentNumberBullets <= 0)
        {
            Reload();
        }
    }

    private void Reload()
    {
        StartCoroutine(ReloadWaitTime());
    }

    IEnumerator ReloadWaitTime()
    {
        _isReloading = true;

        yield return new WaitForSeconds(reloadTime);

        _isReloading = false;

        currentNumberBullets = maxNumberBullets;
    }

    IEnumerator WaitTimeBetweenBullets()
    {
        _isFiring = true;
        yield return new WaitForSeconds(cooldownTime);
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