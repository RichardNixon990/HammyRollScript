using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

[System.Serializable] public class LevelDataUI
{
    public Button levelButton;
    public GameObject lockedVisual;
    public GameObject unlockVisual;
    public TMP_Text levelText;
    public GameObject[] YellowStar;
}

public class LevelSection : MonoBehaviour
{
    public LevelDataUI[] levels;

    private void OnEnable()
    {
        RefreshLevelUI();
    }
    public void RefreshLevelUI() 
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 0; i < levels.Length; i++)
        {
            int levelNumber = i + 1;
            LevelDataUI ui = levels[i];

            if (ui.levelText != null)
            {
                ui.levelText.text = levelNumber.ToString();
            }

            if (levelNumber <= unlockedLevel)
            {
                // -- LEVEL TERBUKA --
                ui.levelButton.interactable = true;

                if (ui.lockedVisual != null) { ui.lockedVisual.SetActive(false); }
                if (ui.unlockVisual != null) { ui.unlockVisual.SetActive(true); }

                int starsObtained = PlayerPrefs.GetInt("LevelStars" + levelNumber, 0);

                for (int s = 0; s < ui.YellowStar.Length; s++)
                {
                    if (ui.YellowStar[s] != null)
                    {
                        ui.YellowStar[s].SetActive(s < starsObtained);
                    }
                }

                ui.levelButton.onClick.RemoveAllListeners();
                ui.levelButton.onClick.AddListener(() => LoadLevelScene(levelNumber));
            }
            else
            {
                ui.levelButton.interactable = false;

                if (ui.lockedVisual != null) { ui.lockedVisual.SetActive(true); }
                if (ui.unlockVisual != null) { ui.unlockVisual.SetActive(false); }
            }
        }
    }

    private void LoadLevelScene(int levelNumber)
    {
        MenuManager menu = FindFirstObjectByType<MenuManager>();
        if (menu != null) {
            menu.OpenSelectModePanel();
        }
    }
}
