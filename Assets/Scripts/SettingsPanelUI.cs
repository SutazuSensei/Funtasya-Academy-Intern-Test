using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    public Slider bgmSlider;
    public Slider sfxSlider;
    public TextMeshProUGUI bgmValueText;
    public TextMeshProUGUI sfxValueText;

    private float _lastSfxPreviewTime;
    private bool _isInitializing;

    private void OnEnable()
    {
        _isInitializing = true;

        float bgm = AudioManager.Instance != null ? AudioManager.Instance.bgmVolume : PlayerPrefs.GetFloat("bgm_volume", 0.4f);
        float sfx = AudioManager.Instance != null ? AudioManager.Instance.sfxVolume : PlayerPrefs.GetFloat("sfx_volume", 1f);

        if (bgmSlider != null)
        {
            bgmSlider.SetValueWithoutNotify(bgm);
            bgmSlider.onValueChanged.RemoveListener(OnBgmVolumeChanged);
            bgmSlider.onValueChanged.AddListener(OnBgmVolumeChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfx);
            sfxSlider.onValueChanged.RemoveListener(OnSfxVolumeChanged);
            sfxSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
        }

        UpdateLabels(bgm, sfx);
        _isInitializing = false;
    }

    private void OnDisable()
    {
        if (bgmSlider != null) bgmSlider.onValueChanged.RemoveListener(OnBgmVolumeChanged);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSfxVolumeChanged);
    }

    public void OpenPanel()
    {
        AudioManager.Instance?.PlayButtonClick();
        gameObject.SetActive(true);
    }

    public void ClosePanel()
    {
        AudioManager.Instance?.PlayButtonClick();
        gameObject.SetActive(false);
    }

    private void OnBgmVolumeChanged(float value)
    {
        if (_isInitializing) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetBgmVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat("bgm_volume", Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }

        if (bgmValueText != null)
        {
            bgmValueText.text = Mathf.RoundToInt(value * 100f) + "%";
        }
    }

    private void OnSfxVolumeChanged(float value)
    {
        if (_isInitializing) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSfxVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat("sfx_volume", Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }

        if (sfxValueText != null)
        {
            sfxValueText.text = Mathf.RoundToInt(value * 100f) + "%";
        }

        if (Time.unscaledTime - _lastSfxPreviewTime >= 0.12f)
        {
            _lastSfxPreviewTime = Time.unscaledTime;
            AudioManager.Instance?.PlayButtonClick();
        }
    }

    private void UpdateLabels(float bgm, float sfx)
    {
        if (bgmValueText != null)
        {
            bgmValueText.text = Mathf.RoundToInt(bgm * 100f) + "%";
        }

        if (sfxValueText != null)
        {
            sfxValueText.text = Mathf.RoundToInt(sfx * 100f) + "%";
        }
    }
}
