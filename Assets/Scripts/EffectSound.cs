using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EffectSound : MonoBehaviour
{
    private AudioSource effectAudio;

    void Start()
    {
        effectAudio = GetComponent<AudioSource>();
        AudioManager.Instance.RegisterEffectSource(effectAudio);
    }
}
