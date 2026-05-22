using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        var am = AudioManager.instance;
        if (am == null) return;

        musicSlider.value = am.MusicVolume;
        sfxSlider.value = am.SfxVolume;

        musicSlider.onValueChanged.AddListener(v => am.MusicVolume = v);
        sfxSlider.onValueChanged.AddListener(v => am.SfxVolume = v);
    }
}
