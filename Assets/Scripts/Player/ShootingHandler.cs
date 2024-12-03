using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ShootingHandler : MonoBehaviour
{
    [Header("Weapon")]
    public int clipMax = 30;
    private int clipCurrent;
    public bool automatic = true;
    [Min(1f / 60f)]
    public float fireRate = 0.1f;
    public float reloadTime = 0.5f;
    [Header("Firing")]
    public UnityEvent onFire;
    public Transform firePoint;
    public GameObject bullet;
    [Header("Animation")]
    public float positionRecover;
    public float rotationRecover;
    public Vector3 knockbackPosition;
    public Vector3 knockbackRotation;
    Vector3 originalPosition;
    Quaternion originalRotation;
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
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;

        clipCurrent = clipMax;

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
        transform.localPosition = Vector3.Lerp(transform.localPosition, originalPosition, positionRecover * Time.deltaTime);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, originalRotation, rotationRecover * Time.deltaTime);

        if (automatic)
        {
            if (Input.GetButton("Fire"))
            {
                if (CanFire())
                {
                    Fire();
                }
            }
        }
        else
        {
            if (Input.GetButtonDown("Fire"))
            {
                if (CanFire())
                {
                    Fire();
                }
            }
        }
    }

    private bool CanFire()
    {
        return !_isReloading && !_isFiring;
    }

    public void Fire()
    {
        Destroy(Instantiate(bullet, firePoint.position, firePoint.rotation), 10);
        onFire.Invoke();
        StartCoroutine(Knockback_Corutine());
        StartCoroutine(WaitTimeBetweenBullets());

        clipCurrent--;

        if (clipCurrent <= 0)
        {
            Reload();
        }
    }

    private void Reload()
    {
        _isReloading = true;
        StartCoroutine(ReloadWaitTime());
    }

    IEnumerator Knockback_Corutine()
    {
        yield return null;
        transform.localPosition -= new Vector3(Random.Range(-knockbackPosition.x, knockbackPosition.x), Random.Range(0, knockbackPosition.y), Random.Range(-knockbackPosition.z, -knockbackPosition.z * .5f));
        transform.localEulerAngles -= new Vector3(Random.Range(knockbackRotation.x * 0.5f, knockbackRotation.x), Random.Range(-knockbackRotation.y, knockbackRotation.y), Random.Range(-knockbackRotation.z, knockbackRotation.z));
    }

    IEnumerator ReloadWaitTime()
    {
        yield return new WaitForSeconds(reloadTime);

        _isReloading = false;
        clipCurrent = clipMax;
    }

    IEnumerator WaitTimeBetweenBullets()
    {
        _isFiring = true;
        yield return new WaitForSeconds(fireRate);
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
