using UnityEngine;
using Unity.Netcode;



public enum GameEvent
{
    PlayerJoined,
    PlayerLeft,
    GameStarted,
    GameEnded
}

public class GameManager : NetworkSubject<GameEvent, None>
{
    
    public NetworkObject playerPrefab;
    [SerializeField] private int playerCount;
    [SerializeField] private Transform[] spawnPoints;
   // public TrackingCamera trackingCamera;
    
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!IsServer)
            return;

        NetworkManager.OnClientConnectedCallback += NetworkManagerOnClientConnectedCallback;
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        NetworkManager.OnClientConnectedCallback -= NetworkManagerOnClientConnectedCallback;
    }

    private void NetworkManagerOnClientConnectedCallback(ulong clientId)
    {
        NotifyObservers(GameEvent.PlayerJoined, new None());

        Transform spawnPoint = spawnPoints[playerCount];

    
        var newPlayer = NetworkManager.ConnectedClients[clientId].PlayerObject;

        newPlayer.transform.position = spawnPoints[playerCount].position;
        newPlayer.transform.rotation = spawnPoints[playerCount].rotation;

        playerCount++;
    
        if (playerCount >= spawnPoints.Length)
        {
            playerCount = 0;
        }

        if (newPlayer != null)
        {
            
            AssignCamera_Rpc(newPlayer);
        }
    }

    [Rpc(SendTo.ClientsAndHost, Delivery = RpcDelivery.Reliable)]
    private void AssignCamera_Rpc(NetworkObjectReference newPlayer)
    {
        newPlayer.TryGet(out NetworkObject networkObject);
        if (networkObject.IsLocalPlayer)
        {
          //    trackingCamera.target = networkObject.transform;
        }
         
    }
}
