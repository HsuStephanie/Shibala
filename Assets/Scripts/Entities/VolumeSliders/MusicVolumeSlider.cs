using UnityEngine;

namespace Shibala
{
    public class MusicVolumeSlider : UIVolumeSlider
    {
        protected override void Start()
        {
            base.Start();
        }

        public override void SetVolume()
        {
            audioManager.SetMusicVolume();
        }
    }
}