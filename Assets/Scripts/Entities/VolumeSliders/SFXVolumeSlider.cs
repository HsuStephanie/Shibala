using UnityEngine;

namespace Shibala
{
    public class SFXVolumeSlider : UIVolumeSlider
    {
        protected override void Start()
        {
            base.Start();
        }

        public override void SetVolume()
        {
            audioManager.SetSFXVolume();
        }
    }
}