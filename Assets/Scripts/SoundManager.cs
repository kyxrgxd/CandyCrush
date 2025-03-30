using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    private AudioSource[] soundSources;
    private float effectsVolume = 1.0f; // Громкость звуковых эффектов по умолчанию

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            soundSources = GetComponentsInChildren<AudioSource>();

            // Загружаем громкость звуков
            effectsVolume = PlayerPrefs.GetFloat("effectsVolume", 1.0f);
            SetEffectsVolume(effectsVolume);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySound(AudioClip clip)
    {
        foreach (var source in soundSources)
        {
            if (!source.isPlaying)
            {
                source.clip = clip;
                source.volume = effectsVolume;
                source.Play();
                break;
            }
        }
    }

    public void SetEffectsVolume(float newVolume)
    {
        effectsVolume = newVolume;
        foreach (var source in soundSources)
        {
            source.volume = effectsVolume;
        }

        PlayerPrefs.SetFloat("effectsVolume", effectsVolume);
        PlayerPrefs.Save();

        Debug.Log("[SoundManager] Громкость звуков установлена: " + effectsVolume);
    }

    public float GetEffectsVolume()
    {
        return effectsVolume;
    }
}