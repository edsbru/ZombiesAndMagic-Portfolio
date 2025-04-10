using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class BulletHandler : MonoBehaviour
{
    public LayerMask hitLayerMask;
    public float collisionForceMultiplier = 2f;
    public float radius = .1f;
    DamageManager damageManager;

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

    Vector3 lastFramePosition;

    private void Awake()
    {
        damageManager = GetComponent<DamageManager>();
    }

    void Start()
    {
        lastFramePosition = transform.position;
        transform.parent = null;

        SoundManager.instance.PlaySFX(shootWeaponClip, 0.2f);
    }

    private void FixedUpdate()
    {
        transform.position += transform.forward * bulletSpeed * Time.fixedDeltaTime;

        Vector3 bulletDirection = transform.position - lastFramePosition;
        RaycastHit hit;
        if (Physics.SphereCast(lastFramePosition, radius, bulletDirection, out hit, bulletDirection.magnitude, hitLayerMask))
        {
            OnBulletHit(hit);
        }

        lastFramePosition = transform.position;
    }

    void OnBulletHit(RaycastHit hit)
    {
        //Apply impulse on object with rigidbody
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
            SoundManager.instance.PlaySFX(criticalHitClip, 0.2f);
            damageManager.ApplyDamage(weakPoint.healthManager);
            Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
            GameObject bulletHole = Instantiate(criticalHitPrefab, hit.point, rotation);
            Destroy(bulletHole, 5f);
        }
        else
        {
            Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
            GameObject bulletHole = Instantiate(bulletHolePrefab, hit.point, rotation);
            Destroy(bulletHole, 5f);
        }

        Destroy(gameObject);
    }
}