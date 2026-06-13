using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
[CreateAssetMenu(menuName = "Parkour System/New parkour action")]

public class ParkourAction : ScriptableObject
{
    [SerializeField] string animationName;
    [SerializeField] string obstacleTag;
    [SerializeField] float minHeight;
    [SerializeField] float maxHeight;


    [SerializeField] bool rotateToObstacle;

    [SerializeField] float postActionDelay=0;
    [Header("Target Matching")]
    [SerializeField] bool enableTargetMatching = true;
    //protected for accessing it from the child class
    [SerializeField] protected AvatarTarget matchBodyPart;
    [SerializeField] float matchStartTime;
    [SerializeField] float matchTargetTime;

    [SerializeField] Vector3 matchPosWeight = new Vector3(0, 1, 0);


    public quaternion TargetRotation { get; set; }
    public Vector3 matchPos { get; set; }

    public bool Mirror {  get; set; }

    //to make a function override from different class use Virtual
    public virtual bool CheckIfPossible(ObstacleHitData hitData, Transform player)
    {
        //Check Tag
        if (!string.IsNullOrEmpty(obstacleTag) && hitData.forwardHit.transform.tag != obstacleTag)
            return false;

        // Height Tag
        float height = hitData.heightHit.point.y - player.position.y;
        if (height < minHeight || height > maxHeight)
            return false;

        if (rotateToObstacle)
            TargetRotation = Quaternion.LookRotation(-hitData.forwardHit.normal);

        if (enableTargetMatching)
            matchPos = hitData.heightHit.point;
        return true;
    }

    public string AnimName => animationName;
    public bool RotateToObstacle => rotateToObstacle;
    public bool EnableTargetMatching => enableTargetMatching;
    public AvatarTarget MatchBodyPart => matchBodyPart;
    public float MatchStartTime => matchStartTime;
    public float MatchTargetTime => matchTargetTime;

    public Vector3 MatchPosWeight => matchPosWeight;

    public float PostActionDelay => postActionDelay;
}
