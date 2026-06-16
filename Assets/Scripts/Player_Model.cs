using Unity.Netcode;
using UnityEngine;

public class Player_Model : NetworkBehaviour
{
    public Light light;
    public bool state;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    [Rpc(SendTo.ClientsAndHost, Delivery = RpcDelivery.Reliable)]
    private void ChangeLightStateRpc(bool newState)
    {
        if (IsClient)
        {
            light.enabled = newState;
        }
    }
}