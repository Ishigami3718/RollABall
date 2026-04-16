using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    public float musicVolume = 1f;
    public bool isMusicOn = true;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void ChangeVolume(float value)
    {
        musicVolume = value;
        AudioListener.volume = musicVolume;
    }

    public void ToggleMusic(bool value)
    {
        isMusicOn = value;
        AudioListener.pause = !isMusicOn;
    }
}