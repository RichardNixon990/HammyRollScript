using UnityEngine;
using UnityEngine.UI;
public class SettingsManager : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;

    public Toggle swapXYToggle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (musicSlider != null)
        {
            musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
            musicSlider.onValueChanged.AddListener(AudioManager.instance.SetMusicVolume);
        }
        if (sfxSlider != null)
        {
            sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
            sfxSlider.onValueChanged.AddListener(AudioManager.instance.SetSFXVolume);
        }
        if (swapXYToggle != null)
        {
            swapXYToggle.isOn = PlayerPrefs.GetInt("SwapXY", 0) == 1;
            swapXYToggle.onValueChanged.AddListener(SetSwapXY_UI);
        }
    }
    
    public void SetSwapXY_UI(bool isSwapped)
    {
        PlayerPrefs.SetInt("SwapXY", isSwapped ? 1 : 0);
        PlayerPrefs.Save();

        ArduinoController arduino = FindObjectOfType<ArduinoController>();
        if (arduino != null)
        {
            arduino.SetSwapXY(isSwapped);
        }
    }
    public void CalibrateArduino_UI()
    {
        ArduinoController arduino = FindObjectOfType<ArduinoController>();
        if (arduino != null)
        {
            arduino.Recalibrate();
        } else
        {
            Debug.Log("Kalibrate hanya bisa dilakukan di dalam level!");
        }
    }
}
