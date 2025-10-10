using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

[DefaultExecutionOrder(-9999)]    // chạy siêu sớm
public class AudioManager : MonoBehaviour
{
    #region Singleton


    private static AudioManager _instance;
    public static AudioManager Instance => _instance;
    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        _instance = this;

    }
    #endregion
    [SerializeField] AudioMixer _mixer;
    [SerializeField] Transform Spawner;
    [SerializeField] SoundLibrary _soundLibrary;
    [SerializeField] MusicLibrary _musicLibrary;
    [SerializeField] AudioSource _audioSource;
    [SerializeField] AudioSource _musicSource;

    public AudioSource MusicSource => _musicSource;
    public AudioSource AudioSource => _audioSource;

    public AudioSource GetSound(string name)
    {
        AudioSource a = AudioPooling.Instant.GetAudio(_audioSource);
        a.gameObject.SetActive(true);
        a.clip = _soundLibrary.GetClips(name);
        a.PlayOneShot(a.clip);
        a.transform.parent = Spawner;
        StartCoroutine(DeactiveAudio(a));
        return a;
    }

    public AudioSource GetMusic(string name)
    {
       // AudioSource a = Instantiate(_musicSource);
        _musicSource.clip = _musicLibrary.MusicClips(name);
        _musicSource.Play();
        //a.loop = true;
        return _musicSource;
    }

    public void PlayMusic(string trackName, float fadeDuration)
    {
        // StartCoroutine(FadeMusic2(_musicLibrary.MusicClips(trackName), fadeDuration));
        this.GetMusic(trackName);
        StartCoroutine(LoopMusic(_musicSource, trackName));
    }
    // IEnumerator FadeMusic(AudioClip nextTrack, float fadeDuration)
    // {

    //     float t = 0;
    //     float start = _musicSource.volume;

    //     while (t < fadeDuration)
    //     {
    //         t += Time.unscaledDeltaTime;
    //         _musicSource.volume = Mathf.Lerp(start, 0f, t / fadeDuration);
    //         yield return null;
    //     }
    //     _musicSource.Stop();
    //     _musicSource.clip = nextTrack;
    //     _musicSource.Play();

    //     t = 0;
    //     while (t < fadeDuration)
    //     {
    //         t += Time.unscaledDeltaTime;
    //         _musicSource.volume = Mathf.Lerp(0f, start, t / fadeDuration);
    //         yield return null;
    //     }
    //     _musicSource.volume = start;

    // }
    IEnumerator FadeMusic2(AudioClip nextTrack, float fadeDuration)
    {

        float t = 0;
        float start;
        _mixer.GetFloat("Music", out start); // Lấy dB hiện tại


        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float newDB = Mathf.Lerp(start, -80f, t / fadeDuration);
            // -80 dB coi như tắt
            _mixer.SetFloat("Music", newDB);
            yield return null;
        }
        _musicSource.Stop();
        _musicSource.clip = nextTrack;
        _musicSource.Play();

        t = 0;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float newDB = Mathf.Lerp(start, -80f, t / fadeDuration);
            // -80 dB coi như tắt
            _mixer.SetFloat("Music", newDB);

            yield return null;
        }
        _mixer.SetFloat("Music", start);

    }

    IEnumerator DeactiveAudio(AudioSource a)
    {
        yield return new WaitUntil(() => !a.isPlaying);
        a.gameObject.SetActive(false);
    }

    IEnumerator LoopMusic(AudioSource Music,string trackName)
    {
        yield return new WaitUntil(() => !Music.isPlaying);
        _musicLibrary.MusicClips(trackName);
    }
  
}
