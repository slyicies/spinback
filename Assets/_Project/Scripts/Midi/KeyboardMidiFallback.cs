using Cinematics;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Automatically provides full keyboard &amp; mouse controls for all MIDI-bound gameplay mechanics
/// whenever no physical MIDI controller (turntable) is detected.
/// </summary>
public class KeyboardMidiFallback : MonoBehaviour
{
    [Header("Audio Frequency Potentiometer (GAIN_POT_1)")]
    [SerializeField] private KeyCode potDecreaseKey = KeyCode.LeftArrow;
    [SerializeField] private KeyCode potIncreaseKey = KeyCode.RightArrow;
    [SerializeField] private float potentiometerSpeed = 0.45f;

    [Header("Timeline Hold / Pause (JOG_BUTTON_1)")]
    [SerializeField] private KeyCode jogHoldKey = KeyCode.LeftShift;
    [SerializeField] private KeyCode jogHoldAltKey = KeyCode.RightShift;
    [SerializeField] private bool allowRightClickJogHold = true;

    [Header("Cinematic Skip (IN_BUTTON_LONG_PRESS_1)")]
    [SerializeField] private KeyCode skipCinematicKey = KeyCode.Space;
    [SerializeField] private KeyCode skipCinematicAltKey = KeyCode.Return;
    [SerializeField] private float skipHoldDuration = 0.8f;

    private float _potentiometerValue = 0.5f;
    private bool _isHoldingJog = false;
    private float _skipHoldTimer = 0f;
    private bool _cinematicSkipTriggered = false;
    private bool _hasCinematicInScene = false;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        RefreshSceneState();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        ReleaseJogHoldIfNeeded();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshSceneState();
    }

    private void RefreshSceneState()
    {
        _skipHoldTimer = 0f;
        _cinematicSkipTriggered = false;
        _hasCinematicInScene = FindFirstObjectByType<CinematicSequencer>() != null;
    }

    private void Update()
    {
        var midi = MidiBinding.Instance;
        if (midi == null)
            return;

        // Yield completely to hardware when a physical MIDI controller is connected
        if (midi.IsMidiConnected)
        {
            ReleaseJogHoldIfNeeded();
            _skipHoldTimer = 0f;
            return;
        }

        HandlePotentiometer(midi);
        HandleJogHold(midi);
        HandleTooltipValidation();
        HandleCinematicSkip(midi);
    }

    private void HandlePotentiometer(MidiBinding midi)
    {
        float delta = 0f;
        if (Input.GetKey(potDecreaseKey))
            delta -= potentiometerSpeed * Time.unscaledDeltaTime;
        if (Input.GetKey(potIncreaseKey))
            delta += potentiometerSpeed * Time.unscaledDeltaTime;

        if (!Mathf.Approximately(delta, 0f))
        {
            float nextValue = Mathf.Clamp01(_potentiometerValue + delta);
            if (!Mathf.Approximately(nextValue, _potentiometerValue))
            {
                _potentiometerValue = nextValue;
                midi.SimulateBind(MidiBind.GAIN_POT_1, _potentiometerValue);
            }
        }
    }

    private void HandleJogHold(MidiBinding midi)
    {
        bool wantsHold = Input.GetKey(jogHoldKey)
                         || Input.GetKey(jogHoldAltKey)
                         || (allowRightClickJogHold && Input.GetMouseButton(1));

        if (wantsHold && !_isHoldingJog)
        {
            _isHoldingJog = true;
            midi.SimulateBind(MidiBind.JOG_BUTTON_1, 1f);
        }
        else if (!wantsHold && _isHoldingJog)
        {
            _isHoldingJog = false;
            midi.SimulateBind(MidiBind.JOG_BUTTON_1, 0f);
        }
    }

    private void ReleaseJogHoldIfNeeded()
    {
        if (!_isHoldingJog)
            return;

        _isHoldingJog = false;
        if (MidiBinding.Instance != null)
            MidiBinding.Instance.SimulateBind(MidiBind.JOG_BUTTON_1, 0f);
    }

    private void HandleTooltipValidation()
    {
        var tooltips = TooltipActivator.Instance;
        if (tooltips == null)
            return;

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow))
            tooltips.DisableTooltip(TooltipType.Slider);

        if (Mathf.Abs(Input.GetAxis("Mouse ScrollWheel")) > 0.001f)
            tooltips.DisableTooltip(TooltipType.JogWheel);
    }

    private void HandleCinematicSkip(MidiBinding midi)
    {
        if (!_hasCinematicInScene || _cinematicSkipTriggered)
            return;

        if (Input.GetKey(skipCinematicKey) || Input.GetKey(skipCinematicAltKey))
        {
            _skipHoldTimer += Time.unscaledDeltaTime;
            if (_skipHoldTimer >= skipHoldDuration)
            {
                _cinematicSkipTriggered = true;
                midi.SimulateBind(MidiBind.IN_BUTTON_LONG_PRESS_1, 1f);
            }
        }
        else
        {
            _skipHoldTimer = 0f;
        }
    }
}
