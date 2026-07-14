using System;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

public class Player_Controller : NetworkSubject<string, Vector3>
{
    PlayerControls playerControls;
    public Vector2 movementInput;
    public float verticalInput;
    public float horizontalInput;
    private float moveAmount;
    
    //todo move this to a camera script??
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float zoomLepSpeed = 10f; // Smoothing 
    [SerializeField] private float minZoom = 0.1f; // how close to player
    [SerializeField] private float maxZoom = 5f; // how far from player

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (playerControls == null)
        {
            playerControls = new PlayerControls();
            playerControls.PlayerMovement.Movement.performed += i => movementInput = i.ReadValue<Vector2>();
            playerControls.PlayerMovement.Movement.canceled += i => movementInput = Vector2.zero;
        }

        playerControls.Enable();
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        playerControls.Disable();
    }

    private void Update()
    {
       

        if (!IsOwner)
            return;

        HandleMovementInput();

      //  Debug.Log("Player_Controller notifying");
        NotifyObservers("HandleMovement", Vector3.zero);
    }

    private void HandleAllInputs()
    {
        HandleMovementInput();
        HandleJumpInput();
    }

    private void HandleMovementInput()
    {
        verticalInput = movementInput.y;
        horizontalInput = movementInput.x;
        moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));
    }

    private void HandleJumpInput()
    {
        Debug.LogWarning("TBA");
    }
}