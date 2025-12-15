using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Config Movement")]
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float jumpForce = 2f;
    [SerializeField] private LayerMask floorMask;
    [SerializeField] private Transform groundCheckTransform;

    [Header("Debug Movement")]
    [SerializeField] float horizontalMovement;
    [SerializeField] float verticalMovement;

    private CharacterController characterController;
    private Vector3 velocity;
    private bool isGrounded = true;
    private float gravity = -9.81f;

    private bool isSprinting = false;
    private bool canSprint = true;
    private const float sprintMovementMultiplier = 2f;
    [SerializeField] private float maxSprintTime = 10f;
    private float currentStamina;
    private float staminaConsumptionMultiplier = 1f;
    private float staminaRefillMultiplier = 1f;


    [SerializeField] private float gravityMultiplier = 1f;
    [SerializeField] private float groundCheckDistance = 0.25f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        isSprinting = false;
        currentStamina = maxSprintTime;
    }

    private void Update()
    {
        CheckGround();
        HandleMovement();
        HandleJump();
        ApplyGravity();
        RefillStamina();
    }

    private void CheckGround()
    {
        isGrounded = Physics.Raycast(groundCheckTransform.position, Vector3.down, groundCheckDistance, floorMask);
        Debug.DrawRay(transform.position, Vector3.down * groundCheckDistance, isGrounded ? Color.green : Color.red);
        //Debug.Log("is grounded? " + isGrounded);
    }

    private void HandleMovement()
    {
        horizontalMovement = Input.GetAxis("Horizontal"); // A, D 
        verticalMovement = Input.GetAxis("Vertical");// W, S


        isSprinting = Input.GetButton("Sprint");// Shift
        //Dirección a la que se mueve el personaje
        Vector3 movementVector = ((transform.right * horizontalMovement) + (transform.forward * verticalMovement)).normalized;
        //Si pulsamos Shift
        if (isSprinting && currentStamina > 0f && movementVector.magnitude > 0f && canSprint)
        {
            //multiplicamos la velocidad del personaje por sprintMovementMultiplier
            movementVector = movementVector * sprintMovementMultiplier;
            currentStamina -= Time.deltaTime * staminaConsumptionMultiplier;
        }
        if (currentStamina <= 0)
        {
            canSprint = false;
        }

        //Calculamos la velocidad del personaje
        Vector3 motion = movementVector * movementSpeed * Time.deltaTime;
        //Aplicamos la velocidad
        characterController.Move(motion);
    }

    private void HandleJump()
    {
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            // Formula: v = sqrt(2 * g * f)
            //El numero 2 está en negativo por cosas del eje Y. Si fuese positivo la fuerza se aplicaría hacia abajo
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }
    }

    private void ApplyGravity()
    {
        //Si el personaje está en el aire le aplicamos gravedad para que baje
        if (!isGrounded)
        {
            velocity.y += gravity * gravityMultiplier * Time.deltaTime;
        }
        //Si el personaje está en el suelo lo movemos
        characterController.Move(velocity * Time.deltaTime);
    }

    private void RefillStamina()
    {
        if (isSprinting)
        {
            return;
        }

        if(currentStamina < maxSprintTime)
        {
            currentStamina += Time.deltaTime * staminaRefillMultiplier;
        }

        if(currentStamina >= maxSprintTime)
        { 
            canSprint = true; 
        }
    }

    public float GetCurrentStamina()
    {
        return currentStamina;
    }
}