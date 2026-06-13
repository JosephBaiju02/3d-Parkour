using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{



    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotationSpeed = 500f;

    Quaternion targetRotation;
    CameraController cameraController;
    Animator animator;
    CharacterController characterController;

    [Header("Ground Check Settings")]
    [SerializeField] float groundCheckRadious = 0.2f;
    [SerializeField] Vector3 groundCheckOffset;
    [SerializeField] LayerMask groundLayer;


    [Header("Jump Physics")]
    [SerializeField] float jumpForce = 6f;
    [SerializeField] int maxJumpCount = 2;

    int jumpCount;

    [Header("Sprint Settings")]
    [SerializeField] float sprintMultiplier = 1.6f;
    [SerializeField] KeyCode sprintKey = KeyCode.LeftShift;

    bool isSprinting;

    EnviornmentScanner enviornmentScanner;
    WallHitData currentWall;

    [SerializeField] float wallCrawlSpeed = 3f;

    bool isGrounded = false;

    bool hasControl=true;

    Vector3 desiredMoveDir;
    Vector3 moveDir;
    Vector3 velocity;
    public bool isOnLedge { get; set; }
    
    public LedgeData LedgeData {  get; set; }
    float ySpeed;

    public enum PlayerState
    {
        Normal,
        WallCrawl
    }
    public PlayerState CurrentState { get; private set; } = PlayerState.Normal;
    private void Awake()
    {
        cameraController = Camera.main.GetComponent<CameraController>();
        animator = GetComponent<Animator>();
        characterController =GetComponent<CharacterController>();
        enviornmentScanner = GetComponent<EnviornmentScanner>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (CurrentState == PlayerState.WallCrawl)
        {
            HandleWallCrawl();
            return;
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            var wall = enviornmentScanner.WallCheck();
            if (wall.hitFound)
            {
                Debug.Log("Wall Found");
                EnterWallCrawl(wall);
                return;
            }
        }
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        float moveAmount=Mathf.Clamp01( Mathf.Abs(h) +Mathf.Abs(v));

        

        var moveInput = (new Vector3(h, 0, v)).normalized;
        isSprinting = Input.GetKey(sprintKey) && v > 0.1f && isGrounded;


        desiredMoveDir = cameraController.PlanarRotation * moveInput;
        moveDir = desiredMoveDir;
        if(!hasControl)
            return;

        velocity = Vector3.zero;
        GroundCheck();
        animator.SetBool("isGrounded",isGrounded);
        if (isGrounded)
        {
            ySpeed = -0.5f;
            jumpCount = 0;
            //  velocity = desiredMoveDir * moveSpeed;

            float currentSpeed = isSprinting ? moveSpeed * sprintMultiplier : moveSpeed;
            velocity = desiredMoveDir * currentSpeed;

            isOnLedge = enviornmentScanner.LedgeCheck(desiredMoveDir, out LedgeData ledgeData);

            if (isOnLedge)
            {
                LedgeData= ledgeData;
                LedgeMovement();
            }

            //  animator.SetFloat("moveAmount", velocity.magnitude/ moveSpeed, 0.2f, Time.deltaTime);
            float speedMultiplier = isSprinting ? sprintMultiplier : 1f;
            animator.SetFloat("moveAmount", moveAmount * speedMultiplier, 0.2f, Time.deltaTime);


        }
        else
        {
            ySpeed += Physics.gravity.y * Time.deltaTime;
            velocity = transform.forward * moveSpeed / 2;
        }
       
        velocity.y = ySpeed;

        characterController.Move(velocity* Time.deltaTime);
        if (moveAmount > 0 && moveDir.magnitude>0.2f)
        {
            
            targetRotation= Quaternion.LookRotation(moveDir);
            
        }
      transform.rotation=  Quaternion.RotateTowards(transform.rotation, targetRotation,
          rotationSpeed*Time.deltaTime);

        
       
    }
  void EnterWallCrawl(WallHitData wall)
{
    currentWall = wall;
    CurrentState = PlayerState.WallCrawl;

    characterController.enabled = false;

    ySpeed = 0f;

    Vector3 wallForward = -wall.hit.normal;
    transform.rotation = Quaternion.LookRotation(wallForward, Vector3.up);

    animator.SetBool("isWallCrawling", true);
}



    void HandleWallCrawl()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 wallForward = -currentWall.hit.normal;
        Vector3 wallRight = Vector3.Cross(Vector3.up, wallForward);
        Vector3 wallUp = Vector3.Cross(wallForward, wallRight);

        Vector3 moveDir = (wallRight * h + wallUp * v).normalized;

        characterController.Move(moveDir * wallCrawlSpeed * Time.deltaTime);

        // Stick to wall
        characterController.Move(-currentWall.hit.normal * 0.05f);

        animator.SetFloat("moveAmount", moveDir.magnitude, 0.2f, Time.deltaTime);

        // Exit if wall is lost
        if (!Physics.Raycast(
            transform.position + Vector3.up,
            -currentWall.hit.normal,
            0.6f,
           enviornmentScanner.WallLayer))
        {
            ExitWallCrawl();
        }

        // Wall jump
        if (Input.GetButtonDown("Jump"))
        {
            WallJump();
        }
    }


    void WallJump()
    {
        ExitWallCrawl();

        ySpeed = 7f;
        Vector3 push = currentWall.hit.normal * 4f;

        characterController.Move(push);
    }

    void ExitWallCrawl()
    {
        CurrentState = PlayerState.Normal;
        hasControl = true;

        animator.SetBool("isWallCrawling", false);
    }

    void GroundCheck()
    {
      isGrounded= Physics.CheckSphere(transform.TransformPoint(groundCheckOffset), groundCheckRadious, groundLayer);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0,1,0,0.5f);
        Gizmos.DrawSphere(transform.TransformPoint(groundCheckOffset), groundCheckRadious);
    }

    void LedgeMovement()
    {
      float signedAngle=Vector3.SignedAngle(LedgeData.surfaceHit.normal, desiredMoveDir,Vector3.up);
        float angle = Mathf.Abs(signedAngle);

        if (Vector3.Angle(desiredMoveDir, transform.forward) >= 80)
        {
            velocity = Vector3.zero;
            return;
        }

        if(angle < 60)
        {
            velocity=Vector3.zero;
            moveDir = Vector3.zero;
        }
        else if (angle<90)
        {
           var left= Vector3.Cross(Vector3.up, LedgeData.surfaceHit.normal);
            var dir = left * Mathf.Sign(signedAngle);
            velocity = velocity.magnitude * dir;
            moveDir = dir;
        }
    }
    public void SetControl(bool hasControl)
    {
        this.hasControl = hasControl;
        characterController.enabled=hasControl;

        if (!hasControl)
        {
            animator.SetFloat("moveAmount",0);
            targetRotation=transform.rotation; 
        }
    }

    public float RotationSpeed => rotationSpeed;

    public bool HasControl { get => hasControl; set => hasControl = value; }

    public bool IsSprinting => isSprinting;

    public void DoJump(bool isRunningJump)
    {
        if (!hasControl) return;

        // vertical force
        ySpeed = jumpForce;

        // optional forward boost ONLY for running jump
        if (isRunningJump)
        {
            velocity += transform.forward * moveSpeed;
        }

        jumpCount++;
    }

    public void DoAirJump()
    {
        if (isGrounded) return;
        if (jumpCount >= maxJumpCount) return;

        ySpeed = jumpForce;
        jumpCount++;
    }
}
