using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float mouseSensitivity = 2.5f;
    private float xRot = 0f;
    private float verticalRotLimit = 90f;

    void Start()
    {
        
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        xRot -= mouseY;
        xRot = Mathf.Clamp(xRot, -verticalRotLimit, verticalRotLimit);
        transform.localRotation = Quaternion.Euler(mouseY, 0f, 0f);
        player.Rotate(Vector3.up, mouseX);
    }
}
