using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public class InputPlayerComponent : MonoBehaviour

{
    [SerializeField] private float playerSpeed = 3.0f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float rotationSpeed = 10.0f;
    [SerializeField] private float gravityValue = -9.81f;
    private Vector3 playerVelocity = Vector3.zero;
    private bool groundedPlayer = false;

    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawn;
    [SerializeField] private Transform bulletParent;
    [SerializeField] protected float bulletMaxDistance = 75f;
    [SerializeField] private SwitchAimCamera switchAimCamera;

    [SerializeField] private Transform aimTarget;
    [SerializeField] private float aimDistance = 5f;
    private Rigidbody rb;
    private Transform cameraTransform;
    private UIManagerComponent uiManager;

    private PlayerAnimatorComponent animator;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction InventoryAction;
    private InputAction jumpAction;
    private InputAction aimAction;
    private InputAction shootAction;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        uiManager = GetComponent<UIManagerComponent>();
        animator = GetComponent<PlayerAnimatorComponent>();
        playerInput = GetComponent<PlayerInput>();
        cameraTransform = Camera.main.transform;

        moveAction = playerInput.actions["Move"];
        aimAction = playerInput.actions["Aim"];
        shootAction = playerInput.actions["Shoot"];
        jumpAction = playerInput.actions["Jump"];

        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Start()
    {

    }
    private void OnEnable()
    {
        aimAction.performed += _ => StartAim();
        aimAction.canceled += _ => CancelAim();
        shootAction.performed += _ => ShootGun();
        jumpAction.performed += _ => Jump();
    }

    private void OnDisable()
    {
        aimAction.performed -= _ => StartAim();
        aimAction.canceled -= _ => CancelAim();
        shootAction.performed -= _ => ShootGun();
        jumpAction.performed -= _ => Jump();
    }

    private void StartAim()
    {
        switchAimCamera.AimCameraEnabled();
        uiManager.ShowCanvas(CanvasType.AimCanvas);
    }

    private void CancelAim()
    {
        switchAimCamera.AimCameraDisabled();
        uiManager.ShowCanvas(CanvasType.BaseCanvas);
    }


    private void ShootGun()
    {
        RaycastHit hit;
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity, bulletParent);
        BulletController bulletController = bullet.GetComponent<BulletController>();

        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, Mathf.Infinity))
        {
            bulletController.target = hit.point;
            bulletController.hit = true;
        }
        else
        {
            bulletController.target = cameraTransform.position + cameraTransform.forward * bulletMaxDistance;
            bulletController.hit = false;
        }
    }
    private void Jump()
    {
        Debug.Log("jump");
        if (jumpAction.triggered)
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Acceleration);
        }
    }

    void FixedUpdate()
    {
         
         if (playerVelocity.y < 0)
         {
             playerVelocity.y = 0f;
         }

        // Read input
        Vector2 input = moveAction.ReadValue<Vector2>();
        animator.currentAnimationBlendVector = Vector2.SmoothDamp(
            animator.currentAnimationBlendVector,
            input,
            ref animator.animationVelocity,
            animator.animationSmoothTime);
        Vector3 movement = new Vector3(animator.currentAnimationBlendVector.x, 0, animator.currentAnimationBlendVector.y).normalized;
        movement = movement.x * cameraTransform.right.normalized + movement.z * cameraTransform.forward.normalized;
        if (movement.y > 0)
        {
            movement.y = 0f;
        }
        rb.velocity = movement * playerSpeed;
        

        float targetAngle = cameraTransform.eulerAngles.y;
        Quaternion targetRotation = Quaternion.Euler(0, cameraTransform.eulerAngles.y, 0);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        animator.MoveAnimation(input);

         // Apply gravity
         // playerVelocity.y += gravityValue * Time.deltaTime * 10;

         // Combine horizontal and vertical movement
         // Vector3 finalMove = (movement * playerSpeed) + (playerVelocity.y * Vector3.up);
         // controller.Move(finalMove * Time.deltaTime);
    } 
}


