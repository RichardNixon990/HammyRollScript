using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] Transform SafeSpawnPoint;

    private List<GameObject> ActivatedPlayers = new List<GameObject> ();


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !ActivatedPlayers.Contains(other.gameObject) )
        { 
            ActivatedPlayers.Add(other.gameObject);

            AudioManager.instance.PlaySFX(AudioManager.instance.checkPointSound);

            SpawnPoint RespawnSystem = other.GetComponent <SpawnPoint>();

            if (RespawnSystem != null)
            {
                if (SafeSpawnPoint != null)
                {
                    RespawnSystem.SetNewSpawnPoint(SafeSpawnPoint);
                }
                else {
                RespawnSystem.SetNewSpawnPoint(this.transform);
                    Debug.LogWarning("SafeSpawnpoint belum ada ");
                }
                Debug.Log("CheckPoint baru terdeteksi");
            }
        }
    }
}
