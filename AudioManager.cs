using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField] private AudioSource musicAudio;
    [SerializeField] private AudioSource sfxAudio;

    public AudioClip mainMenuBGM;
    public AudioClip gameplayBGM;

    public AudioClip clickUI;
    public AudioClip coinSound;
    public AudioClip finishSound;
    public AudioClip checkPointSound;
    public AudioClip glassShatterSound;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.Log("Duplikat berhasil di matikan");
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float savedMusic = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float savedSFX = PlayerPrefs.GetFloat("SFXVolume", 1f);

        SetMusicVolume(savedMusic);
        SetSFXVolume(savedSFX);

        PlayMusic(mainMenuBGM);
    }

    public void PlayMusic(AudioClip clip)
        {
            if (clip == null || musicAudio == null) return;

            if (musicAudio.clip == clip && musicAudio.isPlaying) return; 
            musicAudio.Stop();
            
            musicAudio.clip = clip;
            musicAudio.loop = true;
            musicAudio.Play();
        }

    public void StopMusic()
    {
        if (musicAudio != null)
        {
            musicAudio.Stop();
        }
    }
    
    public void PlaySFX(AudioClip clip)
        {
            if (clip == null || sfxAudio == null) return;

            sfxAudio.pitch = Random.Range(0.9f, 1.1f);
            sfxAudio.PlayOneShot(clip);
        }
    public void SetMusicPitch(float newPitch)
    {
        if (musicAudio != null)
        {
            musicAudio.pitch = newPitch; 
        }
    }

    public void SetMusicVolume(float volume)
    {
        if (musicAudio != null)
        {
            musicAudio.volume = volume;
            PlayerPrefs.SetFloat("MusicVolume",  volume);
        }
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxAudio != null)
        {
            sfxAudio.volume = volume;
            PlayerPrefs.SetFloat("SFXVolume", volume );
        }
    }
}
