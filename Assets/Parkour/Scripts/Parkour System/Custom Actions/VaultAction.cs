using Autodesk.Fbx;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Parkour System/Custom Actions/New vault actions")]
public class VaultAction : ParkourAction
{
    public override bool CheckIfPossible(ObstacleHitData hitData, Transform player)
    {
        if (!base.CheckIfPossible(hitData, player))
            return false;
        // Inverse Transform Point Converts the trabsform position from worldspace to local
        var hitpoint = hitData.forwardHit.transform.InverseTransformPoint(hitData.forwardHit.point);

        if (hitpoint.z < 0 && hitpoint.x < 0 || hitpoint.z>0 && hitpoint.x>0)
        {
            //Mirror Animation
            Mirror=true;
            matchBodyPart= AvatarTarget.RightHand;
        }
        else
        {
            Mirror = false;
            matchBodyPart = AvatarTarget.LeftHand;
            //Dont Mirror

        }
        return true;
    }
}
