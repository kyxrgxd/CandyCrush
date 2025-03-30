using UnityEngine;
using UnityEngine.UI;

public class VanishButton : MonoBehaviour
{
    public AudioClip cancelSound;  // Звук отмены
    private AudioSource soundPlayer; // Источник звука, не привязанный к кнопке

    void Start()
    {
        // Получаем ссылку на объект с AudioSource (например, пустой объект в сцене, который управляет звуками)
        GameObject soundPlayerObject = GameObject.Find("SoundPlayer");  // Имя пустого объекта в сцене
        if (soundPlayerObject != null)
        {
            soundPlayer = soundPlayerObject.GetComponent<AudioSource>();  // Инициализируем компонент AudioSource
        }

        // Проверка: если его нет, создаём объект и добавляем AudioSource
        if (soundPlayer == null)
        {
            soundPlayerObject = new GameObject("SoundPlayer");
            soundPlayer = soundPlayerObject.AddComponent<AudioSource>();
        }

        // Регистрация источника в AudioManager
        AudioManager.Instance.RegisterEffectSource(soundPlayer);
        
        // Добавляем обработчик клика на кнопку
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(OnClick);
        }
    }

    void OnClick()
    {
        Debug.Log("Button clicked!");

        if (cancelSound != null && soundPlayer != null)
        {
            // Проигрываем звук
            soundPlayer.PlayOneShot(cancelSound);
            Debug.Log("Sound played.");
        }
        else
        {
            Debug.LogError("AudioSource or AudioClip is missing!");
        }

        // Можно добавить логику для удаления кнопки или другой интеракции после клика
    }
}