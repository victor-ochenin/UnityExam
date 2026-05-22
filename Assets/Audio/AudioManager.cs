using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            musicDictionary = musicCollection.CollectionAsDictionary();
            soundsDictionary = soundsCollection.CollectionAsDictionary();
        }
        else Destroy(gameObject);
    }

    [SerializeField] private AudioCollection musicCollection;
    [SerializeField] private AudioCollection soundsCollection;

    private Dictionary<string, AudioClip> musicDictionary;
    private Dictionary<string, AudioClip> soundsDictionary;

    private AudioSource musicSource;
    private AudioSource soundsSource;

    private AudioSource GetMusicSource()
    {
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.volume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        }
        return musicSource;
    }

    private AudioSource GetSfxSource()
    {
        if (soundsSource == null)
        {
            soundsSource = gameObject.AddComponent<AudioSource>();
            soundsSource.volume = PlayerPrefs.GetFloat("SfxVolume", 1f);
        }
        return soundsSource;
    }

    public float MusicVolume
    {
        get => GetMusicSource().volume;
        set
        {
            GetMusicSource().volume = value;
            PlayerPrefs.SetFloat("MusicVolume", value);
        }
    }

    public float SfxVolume
    {
        get => GetSfxSource().volume;
        set
        {
            GetSfxSource().volume = value;
            PlayerPrefs.SetFloat("SfxVolume", value);
        }
    }

    public void PlaySound(string soundName)
    {
        if (soundsDictionary.TryGetValue(soundName, out var clip)) GetSfxSource().PlayOneShot(clip);
    }

    public void PlayMusic(string musicName)
    {
        var src = GetMusicSource();
        src.Stop();
        if (musicDictionary.TryGetValue(musicName, out var clip))
        {
            src.clip = clip;
            src.Play();
        }
    }

}
