using UnityEngine;
public class Player_View : MonoBehaviour, INetworkObserver<string, Vector3>
{
    public Player_Controller playerController;
    [SerializeField] private Animator animator; // Check_With_Cam: is the animator better here or on Player_Model?? 

    private int horizontal;
    private int vertical;

    #region Observer Pattern

    private void OnEnable()
    {
        playerController.AddObserver(this);
    }

    private void OnDisable()
    {
        playerController.RemoveObserver(this);
    }

    #endregion

    private void Awake()
    {
        horizontal = Animator.StringToHash("horizontal");
        vertical = Animator.StringToHash("vertical");

        if (animator == null)
        {
            Debug.LogError("Animator missing on Player_View");
        }
    }

    private void Start()
    {
        Debug.Log("Controller: " + animator.runtimeAnimatorController.name);

        foreach (var clip in animator.runtimeAnimatorController.animationClips)
        {
            Debug.Log("Clip: " + clip.name + " Length: " + clip.length);
        }
    }

    private void Update()
    {
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        if (state.IsName("Idle"))
            if (state.IsName("Walk"))
                if (state.IsName("Run"))
                    ;
    }


    public void OnNotify(string eventName, Vector3 data)
    {
        Debug.Log("Player_View received: " + eventName);

        switch (eventName)
        {
            case "HandleMovement":
                // Debug.Log(" HorizontalInput: " + playerController.horizontalInput + " VerticalInput: " + playerController.verticalInput);

                animator.SetFloat(horizontal, playerController.horizontalInput, 0.1f, Time.deltaTime);
                animator.SetFloat(vertical, playerController.verticalInput, 0.1f, Time.deltaTime);

                break;
        }
    }
}