using UnityEngine;
using Unity.Netcode;

public class Player_Model : NetworkBehaviour, INetworkObserver<string, Vector3>
{
    [SerializeField] private Player_Controller player_controller;
    [SerializeField] private Transform cameraObject;
    private Vector3 movementDirection;
    [SerializeField] private Rigidbody playerRigidbody;
    
    #region Lifecycle

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        Debug.Log("Player_Model spawned");

        if (player_controller == null)
        {
            Debug.LogError("Player_Controller reference is missing");
            return;
        }

        player_controller.AddObserver(this);

        Debug.Log("Player_Model subscribed");
    }
    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        player_controller.RemoveObserver(this);
        
    }

    #endregion
    
    public void OnNotify(string name, Vector3 data)
    {
        Debug.Log("Player_Model received: " + name);

        switch (name)
        {
            case "HandleMovement":
                HandleMovement();
                break;
        }
    }
    
    public void HandleMovement()
    {
        movementDirection = cameraObject.forward * player_controller.verticalInput;
        movementDirection += cameraObject.right * player_controller.horizontalInput;

        movementDirection.y = 0f;
        movementDirection.Normalize();

        Vector3 velocity = movementDirection * 5f;
        velocity.y = playerRigidbody.linearVelocity.y;

        playerRigidbody.linearVelocity = velocity;
    }
    
}
