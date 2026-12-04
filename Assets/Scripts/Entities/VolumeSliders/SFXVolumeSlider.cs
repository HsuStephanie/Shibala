using UnityEngine;
using UnityEngine.EventSystems;

namespace Shibala
{
    public class SFXVolumeSlider : UIVolumeSlider, IPointerUpHandler
    {
       [SerializeField] int previewClipID = 0; // index in AudioManager's audioClips array

        void Reset() { parameterName = "SFXVolume"; }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (AudioManager.instance != null)
                AudioManager.instance.PlayClip(previewClipID);
        }
    }
    
}