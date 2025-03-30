using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    public Toggle toggleMusic;
    public Toggle toggleEffects;
    public Slider sliderVolumeMusic;
    public Slider sliderVolumeEffects;
    public GameObject muteIconMusic;
    public GameObject muteIconEffects;

    void Start()
    {
        // Find UI elements
        toggleMusic = GameObject.FindGameObjectWithTag("Toggle").GetComponent<Toggle>();
        toggleEffects = GameObject.FindGameObjectWithTag("EffectsTogle").GetComponent<Toggle>();
        sliderVolumeMusic = GameObject.FindGameObjectWithTag("Slider").GetComponent<Slider>();
        sliderVolumeEffects = GameObject.FindGameObjectWithTag("EffectsSlider").GetComponent<Slider>();
        muteIconMusic = toggleMusic.transform.Find("MuteIcon").gameObject;
        muteIconEffects = toggleEffects.transform.Find("MuteIcon").gameObject;

        // Load saved settings
        float savedMusicVolume = AudioManager.Instance.GetMusicVolume();
        float savedEffectsVolume = AudioManager.Instance.GetEffectsVolume();

        // Set values to UI elements
        sliderVolumeMusic.value = savedMusicVolume;
        sliderVolumeEffects.value = savedEffectsVolume;
        toggleMusic.isOn = savedMusicVolume > 0;
        toggleEffects.isOn = savedEffectsVolume > 0;
        UpdateMuteIcon(muteIconMusic, savedMusicVolume);
        UpdateMuteIcon(muteIconEffects, savedEffectsVolume);

        // Add listeners
        sliderVolumeMusic.onValueChanged.AddListener(delegate { SliderMusic(); });
        sliderVolumeEffects.onValueChanged.AddListener(delegate { SliderEffects(); });
        toggleMusic.onValueChanged.AddListener(delegate { ToggleMusic(); });
        toggleEffects.onValueChanged.AddListener(delegate { ToggleEffects(); });

        Debug.Log("[MusicManager] Volume settings initialized in UI");
    }

    public void SliderMusic()
    {
        // Update music volume when slider value changes
        float newVolume = sliderVolumeMusic.value;
        AudioManager.Instance.SetMusicVolume(newVolume);
        toggleMusic.isOn = newVolume > 0;
        UpdateMuteIcon(muteIconMusic, newVolume);
        Debug.Log("[MusicManager] Music volume changed: " + newVolume);
    }

    public void SliderEffects()
    {
        // Update effects volume when slider value changes
        float newVolume = sliderVolumeEffects.value;
        AudioManager.Instance.SetEffectsVolume(newVolume);
        toggleEffects.isOn = newVolume > 0;
        UpdateMuteIcon(muteIconEffects, newVolume);
        Debug.Log("[MusicManager] Effects volume changed: " + newVolume);
    }

    public void ToggleMusic()
    {
        // Toggle music on or off
        float newVolume = toggleMusic.isOn ? 1 : 0;
        AudioManager.Instance.SetMusicVolume(newVolume);
        sliderVolumeMusic.value = newVolume;
        UpdateMuteIcon(muteIconMusic, newVolume);
        Debug.Log("[MusicManager] Music toggled: " + newVolume);
    }

    public void ToggleEffects()
    {
        // Toggle sound effects on or off
        float newVolume = toggleEffects.isOn ? 1 : 0;
        AudioManager.Instance.SetEffectsVolume(newVolume);
        sliderVolumeEffects.value = newVolume;
        UpdateMuteIcon(muteIconEffects, newVolume);
        Debug.Log("[MusicManager] Effects toggled: " + newVolume);
    }

    private void UpdateMuteIcon(GameObject muteIcon, float volume)
    {
        // Update mute icon visibility
        if (muteIcon != null)
        {
            muteIcon.SetActive(volume == 0);
        }
    }
}
