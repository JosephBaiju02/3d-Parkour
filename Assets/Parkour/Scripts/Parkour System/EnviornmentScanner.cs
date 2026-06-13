using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class EnviornmentScanner : MonoBehaviour
{
    [SerializeField] Vector3 forwardRayOffset = new Vector3(0, 2.5f, 0);
    [SerializeField] float forwardRayLength = 0.8f;
    [SerializeField] float heightRayLength = 5f;
    [SerializeField] float ledgeRayLength = 10f;
    [SerializeField] LayerMask ObstacleLayer;
    [SerializeField] float ledgeHeightThreshold = 0.75f;




    [Header("Wall Crawl")]
    [SerializeField] float wallCheckDistance = 1f;
    [SerializeField] Vector3 wallCheckOffset = new Vector3(0, 1.5f, 0);
    [SerializeField] float maxWallAngle = 30f;
    [SerializeField] LayerMask wallLayer;

    public LayerMask WallLayer=> wallLayer;
    public ObstacleHitData ObstacleCheck()
    {
        var hitData = new ObstacleHitData();


        var forwardOrigin = transform.position + forwardRayOffset;
     hitData.forwardHitFound=  Physics.Raycast(transform.position+ forwardRayOffset,transform.forward,
            out hitData.forwardHit,forwardRayLength,ObstacleLayer);

      
        
       // Debug.DrawRay(forwardOrigin,transform.forward * forwardRayLength, (hitData.forwardHitFound) ? Color.red: Color.white);

        if (hitData.forwardHitFound)
        {
            var heightOrigin = hitData.forwardHit.point + Vector3.up * heightRayLength;
           hitData.heightHitFound= Physics.Raycast(heightOrigin,Vector3.down,out hitData.heightHit,heightRayLength,ObstacleLayer);

            Debug.DrawRay(heightOrigin, Vector3.down * heightRayLength, (hitData.heightHitFound) ? Color.red : Color.white);
        }
        return hitData;
    }

    public bool LedgeCheck(Vector3 moveDir, out LedgeData ledgeData)
    {
        ledgeData = new LedgeData();

        if(moveDir==Vector3.zero)
            return false;
        float originOffset = 0.5f;
        var origin= transform.position+ moveDir* originOffset + Vector3.up;

       if(PhysicsUtil.ThreeRaycast(origin, Vector3.down,0.25f,transform, 
           out List<RaycastHit> hits, ledgeRayLength, ObstacleLayer,true))
        {
           var validHits =  hits.Where(h => transform.position.y - h.point.y >ledgeHeightThreshold).ToList();
             

             if (validHits.Count > 0)
            {
                var surfaceRayOrigin = validHits[0].point;
                surfaceRayOrigin.y = transform.position.y-0.1f;
                if (Physics.Raycast(surfaceRayOrigin, transform.position-surfaceRayOrigin, out RaycastHit surfaceHit, 2, ObstacleLayer))
                {

                    Debug.DrawLine(surfaceRayOrigin,transform.position,Color.cyan);
                    float height = transform.position.y - validHits[0].point.y;

                    
                        ledgeData.angle = Vector3.Angle(transform.forward, surfaceHit.normal);
                        ledgeData.height = height;
                        ledgeData.surfaceHit = surfaceHit;
                        return true;
                    
                }
            }
            
         
        }
       return false;
    }


    public WallHitData WallCheck()
    {
        WallHitData data = new WallHitData();

        Vector3 origin = transform.position+ wallCheckOffset;

        if (Physics.Raycast(origin, transform.forward, out RaycastHit hit, wallCheckDistance, wallLayer))
        {
            float angle = Vector3.Angle(hit.normal, Vector3.up);

            // Ensure it's a vertical wall
            if (Mathf.Abs(angle - 90f) <= maxWallAngle)
            {
                data.hitFound = true;
                data.hit = hit;
            }

        }

        Debug.DrawRay(origin, transform.forward * wallCheckDistance,
        data.hitFound ? Color.green : Color.white);

        return data;
    }

}
public struct ObstacleHitData
{
    public bool forwardHitFound;
    public RaycastHit forwardHit;

    public bool heightHitFound;
    public RaycastHit heightHit;
}

public struct LedgeData
{
    public float height;
    public float angle;
    public RaycastHit surfaceHit;
}

public struct WallHitData
{
    public bool hitFound;
    public RaycastHit hit;
}