using Unity.Netcode;
using UnityEngine;


public class LightSwitchable_Model : NetworkBehaviour
{
    public Light light;
    [SerializeField] private int flashProbability = 60;
    public bool state;
    
    void FixedUpdate()
    {
        if (IsServer)
        {
            if (Random.Range(1, flashProbability) == 1) // Server/Model
            {
                state = !state;
                ChangeLightState_Rpc(state);
            }
        }
    }
    
    [Rpc(SendTo.ClientsAndHost)]
    private void ChangeLightState_Rpc(bool newState)
    {
        if (IsClient)
        {
            light.enabled = newState; // Client/View
        }
    }
}