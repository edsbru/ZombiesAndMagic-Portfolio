using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class BulletHandler : MonoBehaviour
{
    public WeaponScriptableObject weaponData;
    public int upgradeLevel = 0;

    public LayerMask hitLayerMask;
    public float collisionForceMultiplier = 2f;
    public float radius = .1f;
    [SerializeField] private GameObject bulletHolePrefab;
    [SerializeField] private GameObject normalHitPrefab;
    [SerializeField] private GameObject criticalHitPrefab;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask weakPointLayer;
    [SerializeField] private float bulletSpeed = 10f;

    [Header("Audio")]
    [SerializeField] private AudioClip shootWeaponClip;
    [SerializeField] private AudioClip criticalHitClip;
    [SerializeField] private AudioClip bodyHitClip;

    private DamageManager damageManager;
    private Vector3 lastFramePosition;

    private void Awake()
    {
        damageManager = GetComponent<DamageManager>();
    }

    void Start()
    {
        lastFramePosition = transform.position;
        transform.parent = null;

        SoundManager.instance.PlaySFX(shootWeaponClip, 0.2f);

        SetBulletDamageFromUpgradeData();
    }

    private void FixedUpdate()
    {
        transform.position += transform.forward * bulletSpeed * Time.fixedDeltaTime;

        Vector3 bulletDirection = transform.position - lastFramePosition;
        if (Physics.SphereCast(lastFramePosition, radius, bulletDirection, out RaycastHit hit, bulletDirection.magnitude, hitLayerMask))
        {
            OnBulletHit(hit);
        }

        lastFramePosition = transform.position;
    }

    void OnBulletHit(RaycastHit hit)
    {
        if (hit.rigidbody)
        {
            hit.rigidbody.AddForceAtPosition(Vector3.forward * collisionForceMultiplier, this.transform.position);
        }

        GameObject gameObjectHit = hit.collider.gameObject;

        if (gameObjectHit.layer == 8) //TODO: use enemyLayer
        {
            damageManager.TryApplyDamage(gameObjectHit);
            SoundManager.instance.PlaySFX(bodyHitClip, 0.2f);
            Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
            GameObject bulletHole = Instantiate(normalHitPrefab, hit.point, rotation);
            Destroy(bulletHole, 5f);
        }
        else if (gameObjectHit.layer.Equals(9)) //TODO: use weakPointLayer
        {
            WeakPoint weakPoint = gameObjectHit.transform.parent.GetComponent<WeakPoint>();
            if (weakPoint != null)
            {
                DamageData critical = damageManager.GetDamageData();
                critical.isCriticalHit = true;
                damageManager.SetDamage(critical);
                damageManager.ApplyDamage(weakPoint.healthManager);
            }
            SoundManager.instance.PlaySFX(criticalHitClip, 0.2f);
            Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
            GameObject bulletHole = Instantiate(criticalHitPrefab, hit.point, rotation);
            Destroy(bulletHole, 5f);
        }
        else
        {
            //Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
            GameObject bulletHole = Instantiate(bulletHolePrefab, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(bulletHole, 5f);
        }

        Destroy(gameObject);
    }

    private void SetBulletDamageFromUpgradeData()
    {
        if(weaponData == null || damageManager == null || weaponData.upgradeData == null)
            return;

        int baseDamage = 0;
        float criticalMultiplier = 1f;
        int explosionDamage = 0;
        int pierceCount = 0;

        if (weaponData.upgradeData is SniperUpgradeSO sniper) 
        {
            baseDamage = sniper.baseDamageByLevel[upgradeLevel];
            criticalMultiplier = sniper.critMultiplierByLevel[upgradeLevel];
        }

        else if (weaponData.upgradeData is ShotgunUpgradeSO shotgun)
        {
            baseDamage = shotgun.baseDamageByLevel[upgradeLevel];
            explosionDamage = shotgun.explosionDamageByLevel[upgradeLevel];
        }

        else if (weaponData.upgradeData is SMGUpgradeSO smg)
        {
            baseDamage = smg.baseDamageByLevel[upgradeLevel];
            pierceCount = smg.pierceCountByLevel[upgradeLevel];
        }

        DamageData damageData = new DamageData(baseDamage, this.gameObject)
        {
            criticalMultiplier = criticalMultiplier,
            explosionDamage = explosionDamage,
            zombiesToPierceCount = pierceCount
        };

        damageManager.SetDamage(damageData);
    }
}