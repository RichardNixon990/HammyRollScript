    using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class PauseManager : MonoBehaviour
{
    public GameObject panelPause;
    public GameObject panelSetting;

    private bool isPaused = false;


    void Start()
    {
        if (panelSetting != null)
        {
            panelSetting.SetActive(false);
        }
        if (panelPause != null)
        {
            panelPause.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                if (panelSetting != null && panelSetting.activeInHierarchy)
                {
                    CloseSettings();
                } else
                {
                ResumeGame();

                }
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void ResetTimeAndAudio()
    {
        Time.timeScale = 1f;
        if (AudioManager.instance != null)
        {
            AudioManager.instance.SetMusicPitch(1f);
        }
    }

    public void PauseGame() 
    {
        panelPause.SetActive(true);

        Time.timeScale = 0f;
        isPaused = true;
        if (AudioManager.instance != null)
        {
        AudioManager.instance.SetMusicPitch(0.5f);
        }
        
    }

    public void ResumeGame()
    {
        ResetTimeAndAudio();
        panelPause.SetActive(false);

        if (panelSetting != null) panelSetting.SetActive(false);
        isPaused = false;
    }

    public void RestartGame()
    {
        ResetTimeAndAudio();
        LevelLoader.Instance.LoadSceneWithName(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        ResetTimeAndAudio();
        LevelLoader.Instance.LoadSceneWithName("MenuScene");
    }

    public void Settings()
    {
        panelSetting.SetActive(true);
        panelPause.SetActive(false);

        Debug.Log("setting berhasil di trigger");
    }

    public void CloseSettings()
    {
        panelPause.SetActive(true);
        panelSetting.SetActive(false);
    }
}
