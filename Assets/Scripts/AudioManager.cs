using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    private AudioSource musicSource;
    private float musicVolume = 1.0f;
    private float effectsVolume = 1.0f;
    private List<AudioSource> effectSources = new List<AudioSource>();
    
    

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            musicSource = GetComponent<AudioSource>();

            // Load stored values
            musicVolume = PlayerPrefs.GetFloat("musicVolume", 1.0f);
            effectsVolume = PlayerPrefs.GetFloat("effectsVolume", 1.0f);

            SetMusicVolume(musicVolume);
            SetEffectsVolume(effectsVolume);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = volume;
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }

        PlayerPrefs.SetFloat("musicVolume", musicVolume);
        PlayerPrefs.Save();
        Debug.Log("[AudioManager] Громкость музыки установлена: " + musicVolume);
    }

    public float GetMusicVolume()
    {
        return musicVolume;
    }

    public void SetEffectsVolume(float volume)
    {
        effectsVolume = volume;

        // Удаляем неактивные источники
        effectSources.RemoveAll(source => source == null);

        // Применяем новую громкость ко всем зарегистрированным источникам
        foreach (var source in effectSources)
        {
            source.volume = effectsVolume;
        }

        PlayerPrefs.SetFloat("effectsVolume", effectsVolume);
        PlayerPrefs.Save();
        Debug.Log("[AudioManager] Громкость эффектов установлена: " + effectsVolume);
    }


    public float GetEffectsVolume()
    {
        return effectsVolume;
    }

    public void PlayEffect(AudioSource effectSource, AudioClip clip)
    {
        if (effectSource != null && clip != null)
        {
            effectSource.volume = effectsVolume;
            effectSource.clip = clip;
            effectSource.Play();
        }
    }
    
    public void RegisterEffectSource(AudioSource source)
    {
        if (!effectSources.Contains(source))
        {
            effectSources.Add(source);
            source.volume = effectsVolume; // Применяем текущую громкость
        }
    }
   
    public void UnregisterEffectSource(AudioSource source)
    {
        effectSources.Remove(source);
    }
    
}