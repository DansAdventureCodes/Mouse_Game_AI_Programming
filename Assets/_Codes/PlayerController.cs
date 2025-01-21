using UnityEngine;
using UnityEngine.Android;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private AnimationHandler secondHandler;

    public CharacterController controller;
    public Vector3 playerVelocity;
    private bool groundedPlayer;
    [SerializeField]
    public float playerSpeed = 2.0f;
    public float jumpHeight = 1.0f;
    public float gravityValue = -9.81f;
    bool onground;
    AnimationHandler handler;
    public float GroundTimer;

    public SkinnedMeshRenderer _skin;
    public Color _flashColor;
    private Color _normalColor;
    public float intensity;


   //REMOVED AT OLEG'S INSTRUCTION'S, 28.12: public void Start()
   public void Awake()
    {
        // Get the CharacterController component already attached to the Mouse object
        controller = GetComponent<CharacterController>();

        handler = gameObject.GetComponent<AnimationHandler>();

        //REMOVED AT OLEG'S INSTRUCTION'S, 28.12: _skin = GetComponentInChildren<SkinnedMeshRenderer>();
        _normalColor = _skin.material.GetVector("_EmissionColor");

        // Check if CharacterController is missing and log an error if it's not found
        if (controller == null)
        {
            Debug.LogError(" CharacterController not found on " + gameObject.name);
            Debug.Log("Hello");
        }
    }

    void Update()
    {
        groundedPlayer = controller.isGrounded;

        if(groundedPlayer)
        {
            GroundTimer = 0.2f;
        }
        if(GroundTimer > 0)
        {
            GroundTimer -= Time.deltaTime;
            handler.Landed();
        }
        else
        {
            handler.Airborn();  
        }

        if (groundedPlayer && playerVelocity.y < 0)
        {
            playerVelocity.y = 0f;
        }

        Vector3 move = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        //Debug.Log("Move Vector: " + move);
        controller.Move(move * Time.deltaTime * playerSpeed);

        if (move != Vector3.zero)
        {
            //moving
            handler.Run();
            gameObject.transform.forward = move;
        }
        else
        {
            //not moving
            handler.Idle();
        }
        // Makes the player jump
        if (Input.GetButtonDown("Jump"))
        {
            if(GroundTimer > 0)   {         
                GroundTimer = 0;
                handler.Jump();
                playerVelocity.y += Mathf.Sqrt(jumpHeight * -2.0f * gravityValue);
                onground = false;
            }
        }

        playerVelocity.y += gravityValue * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    public void flashRed()
    {
        _skin.material.SetVector("_EmissionColor", _flashColor * intensity);
        Invoke("normal", 0.12f);
    }
    void normal()
    {
        _skin.material.SetVector("_EmissionColor", _normalColor);
    }
}