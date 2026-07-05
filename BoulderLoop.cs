using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoulderLoop : MonoBehaviour
{

    private Vector3 DefaultPosition;
    private Rigidbody rb;

    public float Delay = 3f;
    public float LimitObstacleY = 8f;
    // Start is called before the first frame update
    void Start()
    {
        DefaultPosition = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
       // Debug.Log("Posisi bola y    : " + transform.position, gameObject);
        // Pastikan Invoke hanya dipanggil sekali saja agar tidak terjadi penumpukan pemanggilan Respawn setiap frame
        if (transform.position.y < LimitObstacleY && !IsInvoking("Respawn"))
        {
            Invoke("Respawn", Delay) ;

        }
    }

    void Respawn()
    {
        transform.position = DefaultPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

       // Debug.Log("respawn");
    }
}
