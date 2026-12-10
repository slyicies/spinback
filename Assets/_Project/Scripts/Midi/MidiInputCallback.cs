using System;
using System.Collections.Generic;
using Minis;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class MidiInputCallback : MonoBehaviour
{
    List<MidiDevice> _midiDevices = new();

    public bool HasConnectedMidiDevice => _midiDevices.Count > 0;
    public event Action<bool> OnMidiConnectionChanged;

    public event Action<MidiNoteControl, float> OnNoteOn;
    public event Action<MidiNoteControl> OnNoteOff;
    public event Action<MidiNoteControl, float> OnAftertouch;
    public event Action<MidiValueControl, float> OnControlChange;
    public event Action<AxisControl, float> OnChannelPressure;
    public event Action<AxisControl, float> OnPitchBend;

    void OnWillNoteOn(MidiNoteControl note, float velocity)
      => OnNoteOn?.Invoke(note, velocity);

    void OnWillNoteOff(MidiNoteControl note)
      => OnNoteOff?.Invoke(note);

    void OnWillAftertouch(MidiNoteControl note, float pressure)
      => OnAftertouch?.Invoke(note, pressure);

    void OnWillControlChange(MidiValueControl cc, float value)
      => OnControlChange?.Invoke(cc, value);

    void OnWillChannelPressure(AxisControl axis, float value)
      => OnChannelPressure?.Invoke(axis, value);

    void OnWillPitchBend(AxisControl axis, float value)
      => OnPitchBend?.Invoke(axis, value);

    void OnEnable()
    {
        InputSystem.onDeviceChange += OnDeviceChange;

        foreach (var device in InputSystem.devices)
        {
            if (device is MidiDevice midiDevice)
                ConnectMidiDevice(midiDevice);
        }
    }

    void OnDisable()
    {
        InputSystem.onDeviceChange -= OnDeviceChange;
        DisconnectAllDevices();
    }

    void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        var midiDevice = device as MidiDevice;
        if (midiDevice == null) return;

        switch (change)
        {
            case InputDeviceChange.Added:
            case InputDeviceChange.Reconnected:
            case InputDeviceChange.Enabled:
                ConnectMidiDevice(midiDevice);
                break;
            case InputDeviceChange.Removed:
            case InputDeviceChange.Disconnected:
            case InputDeviceChange.Disabled:
                DisconnectMidiDevice(midiDevice);
                break;
        }
    }

    void ConnectMidiDevice(MidiDevice midiDevice)
    {
        if (_midiDevices.Contains(midiDevice)) return;

        bool wasConnected = HasConnectedMidiDevice;

        midiDevice.onWillNoteOn += OnWillNoteOn;
        midiDevice.onWillNoteOff += OnWillNoteOff;
        midiDevice.onWillAftertouch += OnWillAftertouch;
        midiDevice.onWillControlChange += OnWillControlChange;
        midiDevice.onWillChannelPressure += OnWillChannelPressure;
        midiDevice.onWillPitchBend += OnWillPitchBend;

        _midiDevices.Add(midiDevice);

        if (!wasConnected && HasConnectedMidiDevice)
            OnMidiConnectionChanged?.Invoke(true);
    }

    void DisconnectMidiDevice(MidiDevice midiDevice)
    {
        if (!_midiDevices.Remove(midiDevice)) return;

        midiDevice.onWillNoteOn -= OnWillNoteOn;
        midiDevice.onWillNoteOff -= OnWillNoteOff;
        midiDevice.onWillAftertouch -= OnWillAftertouch;
        midiDevice.onWillControlChange -= OnWillControlChange;
        midiDevice.onWillChannelPressure -= OnWillChannelPressure;
        midiDevice.onWillPitchBend -= OnWillPitchBend;

        if (!HasConnectedMidiDevice)
            OnMidiConnectionChanged?.Invoke(false);
    }

    void DisconnectAllDevices()
    {
        bool wasConnected = HasConnectedMidiDevice;
        foreach (var midiDevice in _midiDevices)
        {
            midiDevice.onWillNoteOn -= OnWillNoteOn;
            midiDevice.onWillNoteOff -= OnWillNoteOff;
            midiDevice.onWillAftertouch -= OnWillAftertouch;
            midiDevice.onWillControlChange -= OnWillControlChange;
            midiDevice.onWillChannelPressure -= OnWillChannelPressure;
            midiDevice.onWillPitchBend -= OnWillPitchBend;
        }
        _midiDevices.Clear();

        if (wasConnected)
            OnMidiConnectionChanged?.Invoke(false);
    }
}
