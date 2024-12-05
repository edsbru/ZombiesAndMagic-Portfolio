using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class BulletHandler : MonoBehaviour
{
    public LayerMask hitLayerMask;
    public float collisionForceMultiplier = 2f;
    public float radius = .1f;

    [SerializeField] private GameObject _bulletHolePrefab;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask weakPointLayer;
    [SerializeField] private const float bulletSpeed = 10f;

    Vector3 lastFramePosition;

    void Start()
    {
        lastFramePosition = transform.position;
        transform.parent = null;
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

        if(hit.collider.gameObject.layer == 8) //TODO: use enemyLayer
        {
            //TODO: enemy hit
            Debug.Log("Enemy hit");
        }
        else if (hit.collider.gameObject.layer.Equals(9)) //TODO: use weakPointLayer
        {
            Debug.Log("Weak point hit");
        }
        else
        {
            Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, hit.normal);
            GameObject bulletHole = Instantiate(_bulletHolePrefab, hit.point, rotation);
            Destroy(bulletHole, 5f);
        }

        Destroy(gameObject);
    }
}