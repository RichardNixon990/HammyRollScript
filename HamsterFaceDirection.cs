using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HamsterFaceDirection : MonoBehaviour
{
    public Rigidbody BallRigidbody;
    public float turn = 15f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 moveDirection = BallRigidbody.linearVelocity;
        
        moveDirection.y = 0;

        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion Targetrotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, Targetrotation, Time.deltaTime * turn );
        }

    }
}
