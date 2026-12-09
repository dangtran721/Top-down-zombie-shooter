using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings01 : MonoBehaviour
{
    [SerializeField] Button _back;
    [SerializeField] Slider _masterSD, _musicSD, _sfxSD;
    [SerializeField] AudioMixer _mixer;
    [Tooltip("C11 value labels, same order as the sliders")]
    [SerializeField] TMP_Text _masterValue, _musicValue, _sfxValue;
    void Start()
    {
        this.LoadValue();
        _back.onClick.AddListener(BackClicked);
        _masterSD.onValueChanged.AddListener(SetMaster);
        _musicSD.onValueChanged.AddListener(SetMusic);
        _sfxSD.onValueChanged.AddListener(SetSFX);
    }
   
    void BackClicked()
    {
        UIStateMain.Instance.Back();
    }

    void LoadValue()
    {
        _masterSD.value = PlayerPrefs.GetFloat("Master",1f);
        _musicSD.value = PlayerPrefs.GetFloat("Music",1f);
        _sfxSD.value = PlayerPrefs.GetFloat("SFX",1f);
        ShowValue(_masterValue, _masterSD.value);
        ShowValue(_musicValue, _musicSD.value);
        ShowValue(_sfxValue, _sfxSD.value);
    }

    static void ShowValue(TMP_Text label, float value01)
    {
        if (label != null) label.SetText("{0}%", Mathf.RoundToInt(value01 * 100f));
    }

    #region AudioMixer
    void SetMaster(float value)
    {
        this.SetVolume("Master", value);
        PlayerPrefs.SetFloat("Master", value);
        ShowValue(_masterValue, value);
    }

    void SetMusic(float value)
    {
        this.SetVolume("Music", value);
        PlayerPrefs.SetFloat("Music", value);
        ShowValue(_musicValue, value);
    }
    void SetSFX(float value)
    {
        this.SetVolume("SFX", value);
        PlayerPrefs.SetFloat("SFX", value);
        ShowValue(_sfxValue, value);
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
