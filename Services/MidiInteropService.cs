using WhiteKeyNamesTrainer.Models;
using Microsoft.JSInterop;

namespace WhiteKeyNamesTrainer.Services;

/// <summary>
/// Wraps calls into wwwroot/js/midiInterop.js, which talks to the Web MIDI API
/// (real hardware/synth output + input) and falls back to a built-in WebAudio
/// synthesizer when no MIDI output device is available.
/// </summary>
public class MidiInteropService : IAsyncDisposable
{
    private readonly IJSRuntime _js;
    private IJSObjectReference? _module;
    private DotNetObjectReference<MidiInteropService>? _selfRef;

    /// <summary>Raised when the list of available MIDI output devices changes.</summary>
    public event Action<List<MidiDeviceInfo>>? DevicesChanged;

    /// <summary>Raised when a MIDI Note On is received from an external input device (practice/quiz mode).</summary>
    public event Action<int, int>? NoteOnReceived; // (midiNote, velocity)

    /// <summary>Raised when a MIDI Note Off is received from an external input device.</summary>
    public event Action<int>? NoteOffReceived; // (midiNote)

    public bool MidiSupported { get; private set; }

    public MidiInteropService(IJSRuntime js)
    {
        _js = js;
    }

    private async Task<IJSObjectReference> GetModuleAsync()
    {
        if (_module is null)
        {
            _module = await _js.InvokeAsync<IJSObjectReference>("import", "./js/midiInterop.js");
            _selfRef = DotNetObjectReference.Create(this);
            MidiSupported = await _module.InvokeAsync<bool>("init", _selfRef);
        }
        return _module;
    }

    /// <summary>Call once on page start-up; safe to call multiple times.</summary>
    public async Task InitializeAsync() => await GetModuleAsync();

    /// <summary>Gets the currently known list of MIDI output devices.</summary>
    public async Task<List<MidiDeviceInfo>> GetOutputDevicesAsync()
    {
        var module = await GetModuleAsync();
        return await module.InvokeAsync<List<MidiDeviceInfo>>("getOutputs");
    }

    /// <summary>Gets the currently known list of MIDI input devices (for practice/quiz mode).</summary>
    public async Task<List<MidiDeviceInfo>> GetInputDevicesAsync()
    {
        var module = await GetModuleAsync();
        return await module.InvokeAsync<List<MidiDeviceInfo>>("getInputs");
    }

    /// <summary>
    /// Plays a note. If <paramref name="deviceId"/> is set, sends real MIDI Note On/Off
    /// to that output device; otherwise plays through the built-in WebAudio synth.
    /// </summary>
    public async Task PlayNoteAsync(string? deviceId, int midiNote, int durationMs, int velocity = 100)
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync("playNote", deviceId, midiNote, durationMs, velocity);
    }

    /// <summary>Stops all currently sounding notes (panic).</summary>
    public async Task StopAllAsync(string? deviceId)
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync("stopAll", deviceId);
    }

    /// <summary>Starts listening to a MIDI input device for practice/quiz mode.</summary>
    public async Task StartListeningAsync(string inputDeviceId)
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync("startListening", inputDeviceId);
    }

    public async Task StopListeningAsync()
    {
        if (_module is not null)
        {
            await _module.InvokeVoidAsync("stopListening");
        }
    }

    [JSInvokable]
    public void OnDevicesChanged(List<MidiDeviceInfo> outputs)
    {
        DevicesChanged?.Invoke(outputs);
    }

    [JSInvokable]
    public void OnNoteOn(int midiNote, int velocity)
    {
        NoteOnReceived?.Invoke(midiNote, velocity);
    }

    [JSInvokable]
    public void OnNoteOff(int midiNote)
    {
        NoteOffReceived?.Invoke(midiNote);
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            try
            {
                await _module.InvokeVoidAsync("dispose");
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException) { /* page already unloading */ }
        }
        _selfRef?.Dispose();
    }
}
