using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlassShatter : MonoBehaviour
{
    public GameObject WholeGlass;
    public Rigidbody[] Shards;
    public GameObject HamsterNull;

    public float explosionForce = 100f;
    public float explosionRadius = 2f;
    public float Yforce = 0.4f;

    public float BreakForceThreshold = 10f;
    private bool HasShattered = false;

    void Start()
    {
        foreach (Rigidbody r in Shards)
        {
            r.gameObject.SetActive(false);
            r.isKinematic = true;
        }
        WholeGlass.SetActive(true);
        HamsterNull.SetActive(true);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (HasShattered) return;

        bool isObstacle = collision.gameObject.CompareTag("Obstacle");
        bool isPlayer = collision.gameObject.CompareTag("Player");
        bool shouldBreak = false;

        if (isObstacle || isPlayer)
        {
            shouldBreak = true;
        }

        if (shouldBreak)
        {
            Vector3 hitPoint = collision.contacts[0].point;
            BreakGlass(hitPoint);

            ArduinoController arduino = collision.gameObject.GetComponent<ArduinoController>();
            if (arduino != null)
            {
                arduino.enabled = false;
            }

            if (isPlayer) {
                SpawnPoint sp = collision.gameObject.GetComponent<SpawnPoint>();
                if (sp != null) { 
                    StartCoroutine(DelayRespawn(sp, 0.5f));
                }
            }
        }
    }

    IEnumerator DelayRespawn(SpawnPoint Spawn, float delay)
    {
        yield return new WaitForSeconds(delay);
        Spawn.respawnPoint();
    }

    void BreakGlass(Vector3 hitPoint)
    {
        HasShattered = true;

        HamsterNull.SetActive(false);
        WholeGlass.SetActive(false);
        foreach (Rigidbody r in Shards)
        {
            r.gameObject.SetActive(true);
            r.isKinematic = false;
            r.AddExplosionForce(explosionForce, hitPoint, explosionRadius, Yforce);
        }

        AudioManager.instance.PlaySFX(AudioManager.instance.glassShatterSound);
    }

    public void RepairGlass()
    {
        HasShattered = false;
        if (HamsterNull != null)
        {
            HamsterNull.SetActive(true);
        }
        if (WholeGlass != null)
        {
            WholeGlass.SetActive(true);
        }

        foreach (Rigidbody r in Shards)
        {
            r.gameObject.SetActive(false);
            r.isKinematic = true;
        }
    }
}