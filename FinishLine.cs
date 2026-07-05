using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{

    [SerializeField] private GameObject FinishUIPanel;
    [SerializeField] private GameObject UIinGame;
    
    [SerializeField] private int maxCoinsInLevel = 3;
    [SerializeField] private float targetTime = 30f; 
    [SerializeField] private GameObject[] yellowStars;

    [SerializeField] private string NextSceneName = null;
    [SerializeField] private int currentLevelID = 1;

    private List<GameObject> finishedPlayers = new List<GameObject> ();
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(FinishUIPanel != null)
        {
            FinishUIPanel.SetActive(false);
        }
    }

  /*  private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isFinished)
        {
            Debug.Log("Berhasil trigger finish");
            isFinished = true;

            if (FinishUIPanel != null)
            {
                FinishUIPanel.SetActive(true);
            }

            if (UIinGame != null)
            {
                UIinGame.SetActive(false);
            }

            if (GameManager.Instance != null) 
            {
                GameManager.Instance.StopTimer();

                int earnedStars = 1; 
               
                if (GameManager.Instance.GetCoinCount() >= maxCoinsInLevel)
                {
                    earnedStars++;
                }
                
                if (GameManager.Instance.GetTime() <= targetTime)
                {
                    earnedStars++;
                }

                // Tampilkan Bintang Kuning sesuai urutan (Kiri ke Kanan)
                for (int i = 0; i < yellowStars.Length; i++)
                {
                    if (yellowStars[i] != null)
                    {
                        // SetActive True jika urutan bintang (i) kurang dari total bintang yang didapat (earnedStars)
                        yellowStars[i].SetActive(i < earnedStars);
                    }
                }

                int SavedStars = PlayerPrefs.GetInt("LevelStars" + currentLevelID, 0);
                if (earnedStars > SavedStars)
                {
                    PlayerPrefs.SetInt("LevelStars" + currentLevelID, earnedStars);
                }

                int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel",  1);
                int nextLevelID = currentLevelID + 1;
                
                if (nextLevelID > unlockedLevel)
                {
                    PlayerPrefs.SetInt("UnlockedLevel", nextLevelID);
                }
                PlayerPrefs.Save();
            }

            ArduinoController arduino = other.GetComponent<ArduinoController>();
            if (arduino != null)
            {
                arduino.enabled = false;
            }

            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            if (AudioManager.instance != null)
            {
                AudioManager.instance.StopMusic();
                AudioManager.instance.PlaySFX(AudioManager.instance.finishSound);
            }
        }

    } */

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !finishedPlayers.Contains(other.gameObject))
        {
            finishedPlayers.Add(other.gameObject);

            ArduinoController arduino = other.GetComponent<ArduinoController>();
            if (arduino != null) arduino.enabled = false;

            KeyboardController keyboard = other.GetComponent<KeyboardController>();
            if (keyboard != null) keyboard.enabled = false;

            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            if (AudioManager.instance != null) AudioManager.instance.PlaySFX(AudioManager.instance.checkPointSound);

            int gameMode = PlayerPrefs.GetInt("GameMode", 1);
            int targetPlayer = (gameMode == 2) ? 2 : 1;

            if (finishedPlayers.Count < targetPlayer) {
                Debug.Log("satu player berhasil finish");
                return;
            }

            Debug.Log("semua player berhasil finish");

            if (FinishUIPanel != null) FinishUIPanel.SetActive(true);
            if (UIinGame != null) UIinGame.SetActive(false);

            if (AudioManager.instance != null)
            {
                AudioManager.instance.StopMusic();
                AudioManager.instance.PlaySFX(AudioManager.instance.finishSound);
            }

            if (GameManager.Instance != null) { 
                GameManager.Instance.StopTimer();
                int earnedStars = 1;

                if (GameManager.Instance.GetCoinCount() >= maxCoinsInLevel) earnedStars++;
                if (GameManager.Instance.GetTime() <= targetTime) earnedStars++;

                for (int i = 0; i < yellowStars.Length; i++) 
                { 
                    if (yellowStars[i] != null) yellowStars[i].SetActive(i < earnedStars);
                }

                int SavedStars = PlayerPrefs.GetInt("LevelStars" + currentLevelID, 0);
                if (earnedStars > SavedStars) 
                {
                    PlayerPrefs.SetInt("LevelStars" + currentLevelID, earnedStars);
                }
                PlayerPrefs.Save();
                

            }

        }
    }

    public void NextButton()
    {
        LevelLoader.Instance.LoadSceneWithName(NextSceneName);
    }
    public void RestartButton()
    {
        ArduinoController arduino = GetComponent<ArduinoController>();
        if (arduino != null)
        {
            arduino.enabled = true;
        }
        LevelLoader.Instance.LoadSceneWithName(SceneManager.GetActiveScene().name);
    }
    public void MenuButton() 
    {
        LevelLoader.Instance.LoadSceneWithName("MenuScene");
    }
}