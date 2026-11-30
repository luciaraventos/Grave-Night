using GraveNight.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GraveNight.UI
{
    /// <summary>Menú principal: jugar, opciones (volumen, sensibilidad) y salir.</summary>
    public class MenuScreen : UIScreen
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Slider sensitivitySlider;

        private void Start()
        {
            playButton.onClick.AddListener(() => GameManager.Instance.StartGame());
            quitButton.onClick.AddListener(() => GameManager.Instance.QuitGame());

            volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
            sensitivitySlider.SetValueWithoutNotify(GameSettings.Sensitivity);
            volumeSlider.onValueChanged.AddListener(value => GameSettings.Volume = value);
            sensitivitySlider.onValueChanged.AddListener(value => GameSettings.Sensitivity = value);
        }
    }
}
