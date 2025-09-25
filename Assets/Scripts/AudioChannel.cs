using System;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "Audio Channel data", menuName = "ScriptableObjects/Audio/Audio Channel")]

public class AudioChannel : ScriptableObject
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string volumeKey;
    [SerializeField, Range(-80f, 20)] private float volumeRangeDB;
    [SerializeField, Range(0, 1)] private float volumeRangeNormal;

    public event Action<float> VolumeChanged;

    private void OnEnable()
    {
        VolumeChanged += UpdateVolume;
    }
    private void OnDisable()
    {
        VolumeChanged -= UpdateVolume;
    }
    public void UpdateMixerVolumeNormal(float newVolumeValue)
    {
        volumeRangeNormal = newVolumeValue;

        VolumeChanged?.Invoke(volumeRangeNormal);
        
    }

    private void UpdateVolume(float value)
    {
        volumeRangeDB = ToDecibeles(value);
        mixer.SetFloat(volumeKey, volumeRangeDB);
    }
    public float ToDecibeles(float value)
    {
        return Mathf.Clamp(Mathf.Log10(value) * 20f, -80f, 20);
    }
}

