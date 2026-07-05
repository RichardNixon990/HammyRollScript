using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] GameObject Player;
    [SerializeField] Transform spawnPoint;
    [SerializeField] float SpawnValue;
    [SerializeField] Vector3 spawnOffset;
    [SerializeField] Camera playerCamera;

    // Start is called before the first frame update
    void Start()
    {
        respawnPoint();
    }

    // Update is called once per frame
    void Update()
    {
      //  Debug.Log("cek Y: " + Player.transform.position.y);
        if (Player.transform.position.y < SpawnValue)
        {
            respawnPoint();
        }
        
    }

    public void respawnPoint()
    {
        Player.transform.position = spawnPoint.position + spawnOffset;
        Player.transform.rotation = spawnPoint.rotation;
        Rigidbody rb = Player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (Camera.main != null)
        { 
            if(Camera.main.transform.parent != null)
            {
                Camera.main.transform.parent.rotation = spawnPoint.rotation;
            }

            Camera.main.transform.rotation = spawnPoint.rotation;
        }

        ArduinoController arduino = Player.GetComponent<ArduinoController>();
        if (arduino != null)
        {
            arduino.enabled = true;
        }

        GlassShatter[] AllGlass = FindObjectsOfType<GlassShatter>();

            foreach (GlassShatter glass in AllGlass)
            {
                glass.RepairGlass();
            } 
    }

    public void SetNewSpawnPoint(Transform newPoint)
    {
        spawnPoint = newPoint;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            respawnPoint();
        }
    }
}
