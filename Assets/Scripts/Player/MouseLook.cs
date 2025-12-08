using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public Transform playerTransform;
    public float mouseSensitivity;
    private float xRot = 0f;

    [Header("Raycast")]
    public RaycastHit camRaycastHit;
    public LayerMask layersToRegister;

    void Start()
    {
        mouseSensitivity = PlayerPrefs.GetFloat("Sensitivity", 300f);
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRot -= mouseY;
        xRot = Mathf.Clamp(xRot, -90, 90);

        transform.localRotation = Quaternion.Euler(xRot, 0f, 0f);
        
        playerTransform.Rotate(Vector3.up * mouseX);

        Physics.Raycast(transform.position, transform.forward, out camRaycastHit, Mathf.Infinity, layersToRegister);
    }
}