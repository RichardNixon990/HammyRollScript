using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TMP_Text TimerText;
    public TMP_Text CoinText;

    private float CurrentTime = 0f;
    private int CoinCount = 0;
    private bool isTimerRunning = true;

    [SerializeField] private GameObject Player2;
    [SerializeField] private Camera CameraP1;
    [SerializeField] private Camera CameraP2;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        UpdateCoinUI();
        if (AudioManager.instance != null) {
            AudioManager.instance.PlayMusic(AudioManager.instance.gameplayBGM);
        }

        int gameMode = PlayerPrefs.GetInt("GameMode", 1);
        if (gameMode == 1)
        {
            if (Player2 != null) Player2.SetActive(false);
            if (CameraP2 != null) CameraP2.gameObject.SetActive(false);
            if (CameraP1 != null) CameraP1.rect = new Rect(0f, 0f, 1f, 1f);
        }
        else if (gameMode == 2) { 
            if (Player2 != null) Player2.SetActive(true);
            if (CameraP2 != null) CameraP2.gameObject.SetActive(true);

            if(CameraP1 != null) CameraP1.rect = new Rect(0f, 0f, 0.5f, 1f);
            if (CameraP2 != null) CameraP2.rect = new Rect(0.5f, 0f, 0.5f, 1f);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (isTimerRunning)
        {
            CurrentTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    public void AddCoin(int amount = 1)
    {
        Debug.Log("Coin bertambah" + CoinCount);
        CoinCount += amount;
        UpdateCoinUI();
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }

    public float GetTime()
    {
        return CurrentTime;
    }

    public int GetCoinCount()
    {
        return CoinCount;
    }

    private void UpdateTimerUI()
    {
        if (TimerText != null)
        {
            int minutes = Mathf.FloorToInt(CurrentTime / 60F);
            int seconds = Mathf.FloorToInt(CurrentTime % 60F);
            int millisecond = Mathf.FloorToInt((CurrentTime % 1f) * 100f);
            TimerText.text = string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, millisecond);
        }

    }

    private void UpdateCoinUI()
    {
        if (CoinText != null)
        {
            Debug.Log(CoinText);
            CoinText.text = CoinCount.ToString();
        }
    }
}
