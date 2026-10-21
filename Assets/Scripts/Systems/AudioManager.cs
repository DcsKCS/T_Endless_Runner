using UnityEngine;
using UnityEngine.Audio;
public class AudioManager : MonoBehaviour
{
    private AudioSettings AudioSettings;
    private int currentBGMIndex = -1;
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    private void Start()
    {
        AudioSettings = GameManager.Instance.GetAudioSettings();
        GameManager.Instance.GameOver += OnGameOver;
        PlayBGM();
    }
    private void OnDestroy()
    {
        GameManager.Instance.GameOver -= OnGameOver;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null)
            return;

        sfxSource.PlayOneShot(clip);
    }
    private void Update()
    {
        if (bgmSource.clip != null &&
            !bgmSource.isPlaying)
        {
            PlayBGM();
        }
    }

    public void PlayBGM()
    {
        if (AudioSettings.bgmPlaylist == null || AudioSettings.bgmPlaylist.Length == 0)
            return;

        if (AudioSettings.bgmPlayMode == BGMPlayMode.Sequential)
        {
            currentBGMIndex++;

            if (currentBGMIndex >= AudioSettings.bgmPlaylist.Length)
                currentBGMIndex = 0;
        }
        else
        {
            int newIndex;

            do
            {
                newIndex = Random.Range(0, AudioSettings.bgmPlaylist.Length);
            }
            while (
                AudioSettings.bgmPlaylist.Length > 1 &&
                newIndex == currentBGMIndex
            );

            currentBGMIndex = newIndex;
        }

        bgmSource.clip = AudioSettings.bgmPlaylist[currentBGMIndex];
        bgmSource.Play();
    }

    public void StopMusic()
    {
        bgmSource.Stop();
    }
    private void OnGameOver()
    {
        PlaySFX(AudioSettings.gameOverSFX);
    }


    //=================================================Mixer Control=================================================
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;
    public void SetMasterVolume(float value)
    {
        value = Mathf.Clamp(value, 0.0001f, 1f);
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(value) * 20f);
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    public void SetBGMVolume(float value)
    {
        value = Mathf.Clamp(value, 0.0001f, 1f);
        audioMixer.SetFloat("BGMVolume", Mathf.Log10(value) * 20f);
        PlayerPrefs.SetFloat("BGMVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        value = Mathf.Clamp(value, 0.0001f, 1f);
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(value) * 20f);
        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}
public enum BGMPlayMode
{
    Sequential,
    Random
}