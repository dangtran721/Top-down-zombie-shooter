using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings01 : MonoBehaviour
{
    [SerializeField] Button _back;
    [SerializeField] Slider _masterSD, _musicSD, _sfxSD;
    [SerializeField] AudioMixer _mixer;
    void Start()
    {
        this.LoadValueFirst();
        _back.onClick.AddListener(BackClicked);
        _masterSD.onValueChanged.AddListener(SetMaster);
        _musicSD.onValueChanged.AddListener(SetMusic);
        _sfxSD.onValueChanged.AddListener(SetSFX);
        this.LoadValue();

    }
   
    void BackClicked()
    {
        UIStateMain.Instance.SwitchState(UIState.Back);
    }
    void LoadValueFirst()
    {
        _masterSD.value = 1f;
        _musicSD.value = 1f;
        _sfxSD.value = 1f;
    }

    void LoadValue()
    {
        _masterSD.value = PlayerPrefs.GetFloat("Master");
        _musicSD.value = PlayerPrefs.GetFloat("Music");
        _sfxSD.value = PlayerPrefs.GetFloat("SFX");
    }

    #region AudioMixer
    void SetMaster(float value)
    {
        this.SetVolume("Master", value);
        PlayerPrefs.SetFloat("Master", value);
    }

    void SetMusic(float value)
    {
        this.SetVolume("Music", value);
        PlayerPrefs.SetFloat("Music", value);
    }
    void SetSFX(float value)
    {
        this.SetVolume("SFX", value);
        PlayerPrefs.SetFloat("SFX", value);
    }
    //hàm đổi sang dB
    void SetVolume(string exposedParam, float value01)
    {
        // AudioMixer dùng dB (logarithmic), 0–1 phải map sang dB
        float dB = (value01 <= 0.0001f) ? -80f : Mathf.Log10(value01) * 20f;
        _mixer.SetFloat(exposedParam, dB);
    }
    #endregion
    
}
