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
    [SerializeField] private GameObject criticalHitSniperPrefab;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask weakPointLayer;

    [Header("Shotgun Explosion Settings")]
    [SerializeField] private float explosionRadius = 3.5f;
    [SerializeField] private GameObject explosionPrefab;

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

        var data = damageManager.GetDamageData();

        if (data.zombiesToPierceCount > 0)
        {
            RaycastHit[] raycastHitsArray = Physics.SphereCastAll(lastFramePosition, radius, bulletDirection.normalized, bulletDirection.magnitude, hitLayerMask);

            if (raycastHitsArray.Length > 0)
            {
                ProcessPiercingHits(raycastHitsArray);
            }
        }
        else
        {
            if (Physics.SphereCast(lastFramePosition, radius, bulletDirection.normalized, out RaycastHit hit, bulletDirection.magnitude, hitLayerMask))
            {
                OnBulletHit(hit);
            }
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

        if (gameObjectHit.layer == LayerMask.NameToLayer("Enemy")) //TODO: use enemyLayer
        {
            damageManager.TryApplyDamage(gameObjectHit);
            SoundManager.instance.PlaySFX(bodyHitClip, 0.2f);
            Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
            GameObject bulletHole = Instantiate(normalHitPrefab, hit.point, rotation);
            Destroy(bulletHole, 5f);

            TrySpawnExplosion(hit.point, gameObjectHit);
        }
        else if (gameObjectHit.layer == LayerMask.NameToLayer("WeakPoint")) //TODO: use weakPointLayer
        {
            WeakPoint weakPoint = gameObjectHit.transform.parent.GetComponent<WeakPoint>();
            if (weakPoint != null)
            {
                DamageData critical = damageManager.GetDamageData();
                critical.isCriticalHit = true;
                critical.criticalMultiplier = 1.5f;

                if (weaponData.upgradeData is SniperUpgradeSO sniperData)
                {
                    float sniperCritMultiplier = sniperData.critMultiplierByLevel[upgradeLevel];
                    if (sniperCritMultiplier > critical.criticalMultiplier)
                    {
                        critical.criticalMultiplier = sniperCritMultiplier;
                    }
                }
                damageManager.SetDamage(critical);
                damageManager.ApplyDamage(weakPoint.healthManager);
            }
            SoundManager.instance.PlaySFX(criticalHitClip, 0.2f);
            Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
            if (weaponData.weaponType is WeaponType.Sniper)
            {
                GameObject bulletHole = Instantiate(criticalHitSniperPrefab, hit.point, rotation);
                Destroy(bulletHole, 5f);
            }
            else
            {
                GameObject bulletHole = Instantiate(criticalHitPrefab, hit.point, rotation);
                Destroy(bulletHole, 5f);
            }
        }
        else if (gameObjectHit.layer == LayerMask.NameToLayer("Ragdoll")) 
        {
            if (gameObjectHit.TryGetComponent(out RagdollLimb limb))
            {
                DamageData critical = damageManager.GetDamageData();
                critical.isCriticalHit = true;
                critical.criticalMultiplier = limb.damageMultiplier;

                if (weaponData.upgradeData is SniperUpgradeSO sniperData)
                {
                    float sniperCritMultiplier = sniperData.critMultiplierByLevel[upgradeLevel];
                    if (sniperCritMultiplier > critical.criticalMultiplier)
                    {
                        critical.criticalMultiplier = sniperCritMultiplier;
                    }
                }
                damageManager.SetDamage(critical);
                damageManager.ApplyDamage(limb.healthManager);
            }
            SoundManager.instance.PlaySFX(criticalHitClip, 0.2f);
            Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
            GameObject bulletHole = Instantiate(criticalHitPrefab, hit.point, rotation);
            Destroy(bulletHole, 5f);
        }
        else
        {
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

    private void ProcessPiercingHits(RaycastHit[] hits)
    {
        int piercedZombies = 0;
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            GameObject hitObject = hit.collider.gameObject;

            //Weak point hit
            if (hitObject.layer == 9)
            {
                WeakPoint weakPoint = hit.collider.GetComponentInParent<WeakPoint>();
                if (weakPoint != null)
                {
                    DamageData data = damageManager.GetDamageData();
                    data.isCriticalHit = true;
                    damageManager.SetDamage(data);
                    damageManager.ApplyDamage(weakPoint.healthManager);
                    Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
                    GameObject bulletHole = Instantiate(criticalHitPrefab, hit.point, rotation);
                    Destroy(bulletHole, 5f);
                }
            }
            //Enemy hit
            else if (hitObject.layer == 8 || hitObject.layer == 12)
            {
                damageManager.TryApplyDamage(hitObject);
                Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
                GameObject bulletHole = Instantiate(normalHitPrefab, hit.point, rotation);
                Destroy(bulletHole, 5f);
            }
            //Count enemies pierced
            if (hitObject.layer == 8 || hitObject.layer == 9 || hitObject.layer == 12)
            {
                piercedZombies++;

                //Stop on max pierce count
                if (piercedZombies > damageManager.GetDamageData().zombiesToPierceCount)
                    break;
            }
            else
            {
                Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
                GameObject bulletHole = Instantiate(bulletHolePrefab, hit.point, rotation);
                Destroy(bulletHole, 5f);
            }
        }
        Destroy(gameObject); //Destroy bullet when reaching maxPiercing
    }

    private void TrySpawnExplosion(Vector3 pos, GameObject initialHit)
    {
        var damageData = damageManager.GetDamageData();

        if (damageData.explosionDamage <= 0) return;

        if (explosionPrefab != null)
        {
            GameObject explosionVFX = Instantiate(explosionPrefab, pos, Quaternion.identity);
            Destroy(explosionVFX, 1f);
        }

        Collider[] enemiesHitArray = Physics.OverlapSphere(pos, explosionRadius, enemyLayer);

        Debug.Log($"[Explosion] Attempting AoE damage at {pos}, radius {explosionRadius}, found {enemiesHitArray.Length} targets.");
        
        foreach (Collider col in enemiesHitArray)
        {
            GameObject target = col.gameObject;
            if (target == initialHit) continue;

            HealthManager healthManager = target.GetComponent<HealthManager>();
            if (healthManager != null)
            {
                DamageData splash = new DamageData(damageData.explosionDamage, this.gameObject);
                damageManager.ApplyDamage(healthManager, splash);
                
                Debug.Log($"[Explosion] Found: {col.gameObject.name}");
            }
        }
    }
}