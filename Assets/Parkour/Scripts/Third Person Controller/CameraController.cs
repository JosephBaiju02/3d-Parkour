using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform followTarget;
    [SerializeField] float distance;


    [SerializeField] float rotationSpeed=2f;
    float rotationY;
    float rotationX;

    [SerializeField] float minVerticalAngle=-45;
    [SerializeField] float maxVerticalAngle=45;


    [SerializeField] Vector2 framingOffSet;

    [SerializeField] bool invertX;
    [SerializeField] bool invertY;

    float invertXVal;
    float invertYVal;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        invertXVal = (invertX) ? -1 : 1;
        invertYVal = (invertY) ? -1 : 1;

        rotationY+= Input.GetAxis("Camera X")* rotationSpeed * invertYVal;
        rotationX+= Input.GetAxis("Camera Y")*rotationSpeed * invertXVal;
        rotationX=Mathf.Clamp(rotationX,minVerticalAngle,maxVerticalAngle);

        var targetRotation= Quaternion.Euler(rotationX,rotationY,0);

        var focusPos= followTarget.position+ new Vector3(framingOffSet.x,framingOffSet.y,0);
        transform.position=focusPos- targetRotation *new Vector3(0,0,distance);
        transform.rotation=targetRotation;
    }

    public Quaternion PlanarRotation => Quaternion.Euler(0,rotationY,0);


    public quaternion GetPlanarRotation() 
    {
        return quaternion.Euler(0, rotationY, 0);
    }
}
