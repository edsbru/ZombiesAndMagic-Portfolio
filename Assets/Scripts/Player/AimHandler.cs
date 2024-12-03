using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class AimHandler : MonoBehaviour
{
    [SerializeField] private Transform _firePointTransform;
    [SerializeField] private RectTransform _realAimCenter;

    private Vector3 hitPoint;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hitInfo;
        bool hasHit = Physics.Raycast(_firePointTransform.position, _firePointTransform.forward, out hitInfo, Mathf.Infinity);

        hitPoint = hitInfo.point;
        if (hasHit)
        {
            Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(Camera.main, hitPoint);
            _realAimCenter.position = screenPosition;

            Debug.DrawLine(_firePointTransform.position, hitPoint);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(hitPoint, 1f);
    }
}
