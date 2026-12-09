using UnityEngine;
using UnityEngine.SceneManagement;

public class Soundtrack : MonoBehaviour
{
    [SerializeField] private AudioSource _source;
    [SerializeField] private AudioClip _darkForest, _colorfulWorld;
    [SerializeField] private float _fadeTime = 1.0f;
    
    void Start()
    {
        _source = GetComponent<AudioSource>();
        _source.clip = _darkForest;
        _source.loop = true;
        _source.Play();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Safety")
        {
            _source.clip = _colorfulWorld;
            _source.Play();
        }
    }

    // void MusicFade()
    // {
    //     Debug.Log("fading fading");
    //     float currentVolume = _source.volume;
    //     float endVolume = 0.0f;
    //     float elapsedTime = 0.0f;
    //     while (elapsedTime < _fadeTime)
    //     {
    //         Debug.Log("Hi 1");
    //         _source.volume = Mathf.Lerp(currentVolume, endVolume, elapsedTime / _fadeTime);
    //         elapsedTime += Time.deltaTime;
    //     }
    //     _source.volume = endVolume;
    //     float newVolume = 1.0f;
    //     _source.clip = _colorfulWorld;
    //     _source.Play();
    //     elapsedTime = 0.0f;
    //     while (elapsedTime < _fadeTime)
    //     {
    //         Debug.Log("Hi 2");
    //         _source.volume = Mathf.Lerp(endVolume, newVolume, elapsedTime / _fadeTime);
    //     }
    //     _source.volume = newVolume;
    // }
}
