using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Target;
    public float SmoothSpeed = 10f;
    public Vector3 Offset = new Vector3(0,4,-6) ;

    // Update is called once per frame
    void LateUpdate()
    {
        if (Target == null) return;
 
        Vector3 posisiTujuan = Target.position + Offset;
        transform.position = Vector3.Lerp(transform.position, posisiTujuan, SmoothSpeed * Time.deltaTime);

        transform.LookAt(Target);
    }
}
