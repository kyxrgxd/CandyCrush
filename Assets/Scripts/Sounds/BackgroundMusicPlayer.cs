using UnityEngine;
using UnityEngine.SceneManagement;

public class BackgroundMusicPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] tracks;
    private int currentTrackIndex = 0;
    private bool isMuted = false;  // Флаг для отслеживания mute

    void Awake()
    {
        // Проверяем, если это первый объект, который должен играть музыку
        if (FindObjectsOfType<BackgroundMusicPlayer>().Length > 1)
        {
            Destroy(gameObject); // Уничтожаем дубликаты
        }
        else
        {
            DontDestroyOnLoad(gameObject); // Не уничтожаем объект при смене сцены
        }
    }

    void Start()
    {
        if (tracks.Length > 0)
        {
            audioSource.clip = tracks[currentTrackIndex];
            audioSource.Play();
        }

        // Подписываемся на событие смены сцены
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Update()
    {
        if (!audioSource.isPlaying)
        {
            PlayNextTrack();
        }
    }

    void PlayNextTrack()
    {
        currentTrackIndex = (currentTrackIndex + 1) % tracks.Length;
        audioSource.clip = tracks[currentTrackIndex];
        audioSource.Play();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Если сцена изменилась, делаем mute для всех AudioSource в родительском объекте
        if (!isMuted)
        {
            MuteAllAudioSources(true);  // Выключаем звук
            isMuted = true; // Отмечаем, что звук выключен
        }
        else
        {
            MuteAllAudioSources(false); // Включаем звук обратно
            isMuted = false; // Отмечаем, что звук включен
        }
    }

    // Метод для включения/выключения всех звуков в родительском объекте и его дочерних объектах
    void MuteAllAudioSources(bool mute)
    {
        AudioSource[] audioSources = GetComponentsInChildren<AudioSource>(); // Получаем все AudioSource в родительском объекте
        foreach (AudioSource source in audioSources)
        {
            source.mute = mute; 
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
