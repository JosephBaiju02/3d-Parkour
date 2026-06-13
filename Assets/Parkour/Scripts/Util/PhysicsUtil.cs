using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsUtil  
{
   public static bool ThreeRaycast(Vector3 origin,Vector3 dir,float spaceing,Transform transform,
       out List<RaycastHit> hits,float distance, LayerMask layer,bool debugDraw=false)
    {
      bool centerHitFound=Physics.Raycast(origin,Vector3.down,out RaycastHit centerHit,distance,layer );
      bool leftHitFound=Physics.Raycast(origin- transform.right * spaceing,Vector3.down,out RaycastHit leftHit,distance,layer );
      bool rightHitFound=Physics.Raycast(origin+ transform.right * spaceing,Vector3.down,out RaycastHit rightHit,distance,layer );

        hits = new List<RaycastHit>() { centerHit,leftHit,rightHit};
        bool hitFound= centerHitFound || leftHitFound || rightHitFound; 


        if (hitFound && debugDraw)
        {
            Debug.DrawLine(origin,centerHit.point,Color.red);
            Debug.DrawLine(origin- transform.right * spaceing,leftHit.point,Color.red);
            Debug.DrawLine(origin +transform.right * spaceing,rightHit.point,Color.red);
        }
        return hitFound;
    }
}
