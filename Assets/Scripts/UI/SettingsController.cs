using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace DetectiveLastClue
{
    public class SettingsController : MonoBehaviour
    {
        private const string VolumeKey = "settings.masterVolume";
        private const string FullscreenKey = "settings.fullscreen";
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private string exposedVolumeParameter = "MasterVolume";
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Toggle fullscreenToggle;

        private void Start()
        {
            float volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
            bool fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
            if (volumeSlider != null) volumeSlider.SetValueWithoutNotify(volume);
            if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(fullscreen);
            if (volumeSlider != null) volumeSlider.onValueChanged.AddListener(SetVolume);
            if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
            ApplyVolume(volume);
            ApplyFullscreen(fullscreen);
        }

        public void SetVolume(float value)
        {
            PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value));
            ApplyVolume(value);
            PlayerPrefs.Save();
        }

        public void SetFullscreen(bool enabled)
        {
            PlayerPrefs.SetInt(FullscreenKey, enabled ? 1 : 0);
            ApplyFullscreen(enabled);
            PlayerPrefs.Save();
        }

        private void ApplyVolume(float value)
        {
            if (audioMixer == null) { AudioListener.volume = Mathf.Clamp01(value); return; }
            float db = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
            audioMixer.SetFloat(exposedVolumeParameter, db);
        }

        private static void ApplyFullscreen(bool enabled) => Screen.fullScreen = enabled;
    }
}


