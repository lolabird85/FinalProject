using System;
using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class VolumeKnob : MonoBehaviour
{
    [SerializeField] private AudioMixer _mixer;
    [SerializeField] private float _fadeTime = 4.0f;
    
    [SerializeField] private float _destinationVol;

    void Start()
    {
        StartCoroutine(VolumeDown());
    }

    public IEnumerator VolumeDown()
    {
        float elapsedTime = 0.0f;
        _mixer.GetFloat("SongVolume", out float firstVolume);
        while (elapsedTime < _fadeTime)
        {
            float value = Mathf.Lerp(firstVolume, _destinationVol, elapsedTime / _fadeTime);
            _mixer.SetFloat("SongVolume", value);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        _mixer.SetFloat("SongVolume", _destinationVol);
    }
}
