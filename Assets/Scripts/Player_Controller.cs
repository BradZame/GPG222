using Unity.Netcode;
using UnityEngine;

public class Player_Controller : NetworkBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (IsClient)
        {
            if (Input.GetKeyDown(KeyCode.Space)) // TODO - change to new input system 
            {
                Debug.Log("Pressed Space");
            }
        }
    }
}