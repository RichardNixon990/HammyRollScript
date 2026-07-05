using UnityEngine;
using UnityEngine.UI;

public class ClickButtonAudio : MonoBehaviour
{
    private Button myButton;

    void Awake()
    {
        myButton = GetComponent<Button>();
    }
    void Start()
    {
        if (myButton != null)
        {
        myButton.onClick.AddListener(PlayAudio);

        }
    }
    public void PlayAudio()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.clickUI);
        }
    }
}
