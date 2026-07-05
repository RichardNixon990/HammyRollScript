using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject selectLevelPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditPanel;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject selectMode;

    private void Start()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusic(AudioManager.instance.mainMenuBGM);
        }

        if (selectLevelPanel == null)
        {
            selectLevelPanel = GameObject.Find("PanelSelectLevel");
            if (selectLevelPanel == null) Debug.LogWarning("PanelSelectLevel tidak ditemukan! Pastikan sudah di-assign di Inspector atau aktif saat Start");
        }
        
        if (creditPanel == null) 
        {
            creditPanel = GameObject.Find("PanelCredit");
            if (creditPanel == null) Debug.LogWarning("PanelCredit tidak ditemukan! Pastikan sudah di-assign di Inspector atau aktif saat Start");
        }

        if (menuPanel == null)
        {
            menuPanel = GameObject.Find("PanelMainMenu");
            if (menuPanel == null) Debug.LogWarning("MenuPanel tidak ditemukan!");
        }

        if (selectMode == null) {
            selectMode = GameObject.Find("PanelSelectMode");
            if (selectMode == null) Debug.LogWarning("PanelSelectMode tidak ditemukan!");
        }
        if (settingsPanel == null)
        {
            settingsPanel = GameObject.Find("PanelSetting");
            if (settingsPanel == null) Debug.LogWarning("settingpanel tidak ditemukan!");
        }

        if (menuPanel != null) menuPanel.SetActive(true);
        if (selectLevelPanel != null) selectLevelPanel.SetActive(false);
        if (creditPanel != null) creditPanel.SetActive(false);
        if (selectMode != null) selectMode.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }
    
    public void OpenSelectLevelPanel()
    {
      
        if (selectLevelPanel != null && menuPanel != null)
        {
            menuPanel.SetActive(false);
            selectLevelPanel.SetActive(true);
        }
    }

    public void OpenCreditPanel()
    {
     
        if (creditPanel != null && menuPanel != null)
        {
            menuPanel.SetActive(false);
            creditPanel.SetActive(true);
        }
    }
    public void OpenSettingPanel()
    {
        if(settingsPanel != null && menuPanel != null)
        {
            menuPanel.SetActive(false);
            settingsPanel.SetActive(true);
        } 
    }

    public void BackToMainMenu()
    {
     
        if (menuPanel != null) menuPanel.SetActive(true);
        if (selectLevelPanel != null) selectLevelPanel.SetActive(false);
        if (creditPanel != null) creditPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void CloseSelectModePanel()
    {
        if(selectLevelPanel != null) selectMode.SetActive(false);
    }

    public void OpenSelectModePanel()
    {
        if (selectMode != null ) selectMode.SetActive(true);
    }

    public void SetSoloMode()
    {
        PlayerPrefs.SetInt("GameMode", 1);
        PlayerPrefs.Save();

        int levelToLoad = PlayerPrefs.GetInt("SelectLevelToLoad", 1);

        LevelLoader.Instance.LoadSceneWithName("Map" +  levelToLoad);
    } 

    public void SetDuoMode()
    {
        PlayerPrefs.SetInt("GameMode", 2);
        PlayerPrefs.Save();

        int levelToLoad = PlayerPrefs.GetInt("SelectLevelToLoad", 1);
        LevelLoader.Instance.LoadSceneWithName("Map" + levelToLoad);

    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game is exiting");
    }
}
