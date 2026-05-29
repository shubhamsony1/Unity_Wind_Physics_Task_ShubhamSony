using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class WindUIController : MonoBehaviour
{
    [Header("Wind Controller")]
    public DynamicWindController wind;
    [Header("UI Panel")]
    public GameObject windPanel;
    [Header("Sliders")]
    public Slider WindSpeedSlider;
    public Slider TurbulenceSlider;
    public Slider PulseMagnitudeSlider;
    public Slider PulseFrequencySlider;
    public Slider WindDirectionSlider;

    private bool uiVisible = false;

    void Start()
    {
        WindSpeedSlider.value = wind.windMain;
        TurbulenceSlider.value = wind.windTurbulence;
        PulseMagnitudeSlider.value = wind.pulseMagnitude;
        PulseFrequencySlider.value = wind.pulseFrequency;
        WindDirectionSlider.value = wind.windDirectionY;

        windPanel.SetActive(false);
        LockCursor();
    }

    void Update()
    {
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            uiVisible = !uiVisible;
            windPanel.SetActive(uiVisible);
            if (uiVisible) UnlockCursor();
            else LockCursor();
        }

        wind.windMain = WindSpeedSlider.value;
        wind.windTurbulence = TurbulenceSlider.value;
        wind.pulseMagnitude = PulseMagnitudeSlider.value;
        wind.pulseFrequency = PulseFrequencySlider.value;
        wind.windDirectionY = WindDirectionSlider.value;
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}