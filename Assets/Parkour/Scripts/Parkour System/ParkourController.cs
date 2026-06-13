using System.Collections;
using System.Collections.Generic;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using Unity.Mathematics;
using UnityEngine;

public class ParkourController : MonoBehaviour
{

    [SerializeField] List<ParkourAction> parkourActions;
    [SerializeField] ParkourAction jumpDownAction;
    [SerializeField] ParkourAction idleJumpAction;
    [SerializeField] ParkourAction runningJumpAction;
    [SerializeField] float autoDropHeightLimit=1;

    bool inAction;
    EnviornmentScanner enviornmentScanner;

    Animator animator;

    public ParkourAction IdleJumpAction=> idleJumpAction;
    public ParkourAction RunningJumpAction=> runningJumpAction;
    PlayerController playerController;
    private void Awake()
    {
        enviornmentScanner = GetComponent<EnviornmentScanner>();
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        var hitData = enviornmentScanner.ObstacleCheck();
        if (Input.GetButton("Jump") && !inAction)
        {

            if (hitData.forwardHitFound)
            {
                Debug.Log("Obstacle Found " + hitData.forwardHit.transform.name);
                foreach (var action in parkourActions)
                {
                    if (action.CheckIfPossible(hitData, transform))
                    {
                        StartCoroutine(DoParkourAction(action));
                        break;
                    }
                }


            }
            // 2️⃣ NO obstacle → normal jump (idle / running)
          //  TryNormalJump();
        }
        if (playerController.isOnLedge && !inAction && !hitData.heightHitFound )
        {
            bool shouldJump = true;
            if(playerController.LedgeData.height> autoDropHeightLimit && !Input.GetButton("Jump"))
                shouldJump = false;

            if (shouldJump && playerController.LedgeData.angle <= 50)
            {
                playerController.isOnLedge = false;
                StartCoroutine(DoParkourAction(jumpDownAction));
            }
            
        }


    }

    void TryNormalJump()
    {
        if (!playerController.HasControl)
            return;

        if (playerController.isOnLedge)
            return;

        float moveAmount = animator.GetFloat("moveAmount");

        // 🏃 Running Jump → animation only
        if (moveAmount > 0.2f)
        {
            animator.CrossFade(runningJumpAction.AnimName, 0.1f);
            playerController.DoJump(true);
            return;
        }

        // 🧍 Idle Jump → parkour-style action
        if (idleJumpAction != null)
        {
            StartCoroutine(DoParkourAction(idleJumpAction));
            playerController.DoJump(false);
        }
    }



    IEnumerator DoParkourAction(ParkourAction action)
    {
        inAction = true;
        playerController.SetControl(false);

        animator.SetBool("mirrorAction",action.Mirror);
        animator.CrossFade(action.AnimName, 0.2f);
        yield return null;
        var animState=animator.GetNextAnimatorStateInfo(0);
        if (!animState.IsName(action.AnimName))
        {
            Debug.LogError("The Parkour animation is wrong");
        }
        

        float timer = 0f;
        while (timer <= animState.length)
        {
            timer += Time.deltaTime;

            if (action.RotateToObstacle)
             transform.rotation=   Quaternion.RotateTowards(transform.rotation,action.TargetRotation,playerController.RotationSpeed* Time.deltaTime);

            if (action.EnableTargetMatching)
                MatchTarget(action);

            if (animator.IsInTransition(0) && timer > 0.5f)
                break; 
            yield return null;
        }

        yield return new WaitForSeconds(action.PostActionDelay);
        inAction = false;
        playerController.SetControl(true);
    }

    void MatchTarget(ParkourAction action)
    {
        if (animator.isMatchingTarget) return;
        animator.MatchTarget(action.matchPos,transform.rotation,
            action.MatchBodyPart,new MatchTargetWeightMask(action.MatchPosWeight,0),action.MatchStartTime,action.MatchTargetTime);
    }
}

