// midiInterop.js
// Bridges Web MIDI API (real hardware output/input) and a built-in WebAudio
// synthesizer (used whenever no MIDI output device is selected) to Blazor.

let dotNetRef = null;
let midiAccess = null;
let audioCtx = null;
let activeOscillators = new Map(); // midiNote -> {osc, gain}
let listeningInput = null;
let listeningHandler = null;

function midiToFrequency(midiNote) {
    return 440 * Math.pow(2, (midiNote - 69) / 12);
}

function ensureAudioContext() {
    if (!audioCtx) {
        const Ctx = window.AudioContext || window.webkitAudioContext;
        audioCtx = new Ctx();
    }
    if (audioCtx.state === "suspended") {
        audioCtx.resume();
    }
    return audioCtx;
}

function collectDevices() {
    const outputs = [];
    if (midiAccess) {
        for (const output of midiAccess.outputs.values()) {
            outputs.push({ id: output.id, name: output.name || "Unknown device", manufacturer: output.manufacturer || "" });
        }
    }
    return outputs;
}

function notifyDevicesChanged() {
    if (dotNetRef) {
        dotNetRef.invokeMethodAsync("OnDevicesChanged", collectDevices());
    }
}

export async function init(ref) {
    dotNetRef = ref;
    if (!navigator.requestMIDIAccess) {
        return false;
    }
    try {
        midiAccess = await navigator.requestMIDIAccess({ sysex: false });
        midiAccess.onstatechange = () => notifyDevicesChanged();
        return true;
    } catch (e) {
        console.warn("Web MIDI access denied or unavailable:", e);
        return false;
    }
}

export function getOutputs() {
    return collectDevices();
}

export function getInputs() {
    const inputs = [];
    if (midiAccess) {
        for (const input of midiAccess.inputs.values()) {
            inputs.push({ id: input.id, name: input.name || "Unknown device", manufacturer: input.manufacturer || "" });
        }
    }
    return inputs;
}

function synthNoteOn(midiNote, velocity) {
    const ctx = ensureAudioContext();
    const osc = ctx.createOscillator();
    const gain = ctx.createGain();
    osc.type = "triangle";
    osc.frequency.value = midiToFrequency(midiNote);
    const vol = Math.max(0.05, Math.min(1, velocity / 127)) * 0.35;
    gain.gain.setValueAtTime(0, ctx.currentTime);
    gain.gain.linearRampToValueAtTime(vol, ctx.currentTime + 0.015);
    osc.connect(gain).connect(ctx.destination);
    osc.start();
    activeOscillators.set(midiNote, { osc, gain });
}

function synthNoteOff(midiNote) {
    const entry = activeOscillators.get(midiNote);
    if (!entry) return;
    const ctx = ensureAudioContext();
    const { osc, gain } = entry;
    gain.gain.cancelScheduledValues(ctx.currentTime);
    gain.gain.setValueAtTime(gain.gain.value, ctx.currentTime);
    gain.gain.linearRampToValueAtTime(0, ctx.currentTime + 0.08);
    osc.stop(ctx.currentTime + 0.09);
    activeOscillators.delete(midiNote);
}

function getOutputById(deviceId) {
    if (!midiAccess || !deviceId) return null;
    return midiAccess.outputs.get(deviceId) || null;
}

export function playNote(deviceId, midiNote, durationMs, velocity) {
    const output = getOutputById(deviceId);
    if (output) {
        output.send([0x90, midiNote, velocity]); // Note On, channel 1
        setTimeout(() => output.send([0x80, midiNote, 0]), durationMs); // Note Off
    } else {
        synthNoteOn(midiNote, velocity);
        setTimeout(() => synthNoteOff(midiNote), durationMs);
    }
}

export function stopAll(deviceId) {
    const output = getOutputById(deviceId);
    if (output) {
        for (let n = 0; n < 128; n++) output.send([0x80, n, 0]);
    }
    for (const midiNote of Array.from(activeOscillators.keys())) {
        synthNoteOff(midiNote);
    }
}

export function startListening(inputDeviceId) {
    stopListening();
    if (!midiAccess) return;
    const input = midiAccess.inputs.get(inputDeviceId);
    if (!input) return;
    listeningHandler = (event) => {
        const [status, note, velocity] = event.data;
        const command = status & 0xf0;
        if (command === 0x90 && velocity > 0) {
            dotNetRef?.invokeMethodAsync("OnNoteOn", note, velocity);
        } else if (command === 0x80 || (command === 0x90 && velocity === 0)) {
            dotNetRef?.invokeMethodAsync("OnNoteOff", note);
        }
    };
    input.addEventListener("midimessage", listeningHandler);
    listeningInput = input;
}

export function stopListening() {
    if (listeningInput && listeningHandler) {
        listeningInput.removeEventListener("midimessage", listeningHandler);
    }
    listeningInput = null;
    listeningHandler = null;
}

export function dispose() {
    stopListening();
    stopAll(null);
    dotNetRef = null;
}
