using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;


namespace Shibala
{
    [RequireComponent(typeof(Slider))]
    public class UIVolumeSlider : MonoBehaviour
    {
        
        [SerializeField] protected AudioMixer mixer;
        [SerializeField] protected string parameterName; // "MasterVolume", "musicVolume", "SFXVolume"
        protected Slider slider;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected virtual void Start()
        {
            slider = GetComponent<Slider>();

            float savedVol = PlayerPrefs.GetFloat(parameterName, slider.maxValue);
            SetVolume(savedVol);
            slider.value = savedVol;
            slider.onValueChanged.AddListener(SetVolume);
        }

         protected virtual void OnDestroy()
        {
            if (slider != null) slider.onValueChanged.RemoveListener(SetVolume);
            PlayerPrefs.Save();
        }

        protected virtual void SetVolume(float value)
        {
            mixer.SetFloat(parameterName, ConvertToDecibel(value / slider.maxValue));
            PlayerPrefs.SetFloat(parameterName, value);
        }

        public static float ConvertToDecibel(float value)
        {
            return Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
        }

        
    }
}
