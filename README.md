# White Key Note Names Trainer

A Blazor WebAssembly **Progressive Web App**, built with **Radzen Blazor Components**, that teaches
the letter names of the 7 white piano keys — **A, B, C, D, E, F, G** — through guided playback and a
flashcard quiz. Same tech stack and architecture as the Chromatic & Solfa MIDI Trainer app.

> Note: this project was hand-written in a sandbox that has no .NET SDK or NuGet access, so it could
> not be `dotnet build`'d here. Please build it on your machine — the steps below are all you need.

## 1. Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A Chromium-based browser (Chrome or Edge) if you want real MIDI hardware support — Web MIDI is not
  supported in Firefox or Safari. The built-in synth, guided trainer, and flashcard quiz all work in
  any modern browser even without a MIDI keyboard (you can click the on-screen keys instead).

> If `dotnet restore` complains about the pinned package versions in the `.csproj` (they can go stale
> as new versions ship), just relax them, e.g. `dotnet add package Radzen.Blazor` to pull the latest.
> This project targets **Radzen.Blazor 11**, whose setup changed from earlier versions: theming is now
> supplied by the `<RadzenTheme Theme="material" />` component (in `Shared/MainLayout.razor` for this
> standalone WebAssembly app) instead of a plain CSS `<link>`, alongside the `Radzen.Blazor.js` interop
> script in `wwwroot/index.html`.

## 2. Run it

The project is configured to run on **HTTPS port 5011** (see `Properties/launchSettings.json`). The
first time you run a .NET HTTPS project on a machine, trust the local dev certificate:

```bash
dotnet dev-certs https --trust
```

Then:

```bash
cd WhiteKeyNamesTrainer
dotnet restore
dotnet run
```

This launches on `https://localhost:5011` (with `http://localhost:5010` also available). Open
`https://localhost:5011` in your browser if it doesn't open automatically.

## 3. Install as a PWA

Once running (or after `dotnet publish` and hosting the `wwwroot` output), open it in Chrome/Edge and
use the browser's "Install app" icon in the address bar. The app will then launch standalone and work
offline (the production service worker caches the app shell — see `wwwroot/service-worker.published.js`).

To publish for deployment:

```bash
dotnet publish -c Release -o ./publish
```

Serve the contents of `./publish/wwwroot` from any static file host (GitHub Pages, Azure Static Web
Apps, IIS, nginx, etc.).

## 4. What it does

### Guided Trainer tab
- **Start note selector** — all 7 natural (white) keys: A, B, C, D, E, F, G.
- **Octave** and **span** — pick the starting octave (2-6) and how many octaves (1-3) the run covers.
- **Direction** — Ascending, Descending, or Ascending-then-Descending.
- **Tempo slider** — 40–200 BPM.
- **Now playing display** — large letter name and octave (e.g. "C4") as each white key sounds.
- **Piano keyboard visual** — SVG keyboard with every white key labeled with its letter name; the
  tonic is tinted and the currently sounding key is highlighted green as the run plays.
- **Reference table** — the full letter/octave/MIDI-number sequence for the selected run.
- **Sound** — built-in WebAudio synth by default, or send real MIDI to a connected output device.
- **Practice mode** — connect a MIDI keyboard as input and play along; the app only advances through
  the sequence when you play the correct next white key.

### Flashcard Quiz tab
- The app silently picks a random white key within your chosen octave range and highlights it on an
  **unlabeled** keyboard.
- Answer by **clicking the highlighted key's row of on-screen letter buttons (A-G)**, by **clicking
  directly on the piano keys**, or by **playing the matching key on a connected MIDI keyboard**.
- Optional **"Hear it"** button plays the pitch as an extra clue.
- Instant feedback reveals the correct letter, and the app tracks your **score** and current **streak**
  before moving on to the next question.

## 5. Project layout

```
WhiteKeyNamesTrainer/
├─ Models/MusicModels.cs          # NaturalNoteInfo, NoteStep, PlaybackDirection, MidiDeviceInfo, QuizFeedback
├─ Services/
│  ├─ WhiteKeyService.cs          # builds the 7 white keys + ascending/descending sequences
│  └─ MidiInteropService.cs       # C# wrapper over the JS Web MIDI / WebAudio module
├─ Shared/
│  ├─ MainLayout.razor            # Radzen layout shell
│  └─ PianoKeyboard.razor         # SVG piano keyboard visual (labels + click support)
├─ Pages/Home.razor                # Guided Trainer + Flashcard Quiz tabs (Radzen components)
├─ wwwroot/
│  ├─ js/midiInterop.js            # Web MIDI API + WebAudio synth (shared design w/ chromatic app)
│  ├─ manifest.json, service-worker*.js, icons/  # PWA
│  └─ index.html
├─ Properties/launchSettings.json  # HTTPS :5011 / HTTP :5010 dev profiles
└─ Program.cs
```

## 6. Extending it

- Add a "name the interval" mode once letter names are solid (e.g. "find the note a third above C").
- Add a fixed-do note-reading mode that shows the key on a musical staff instead of a keyboard.
- Add a metronome click track using the same WebAudio context in `midiInterop.js`.
- Track quiz history/streaks in browser storage to show long-term progress.
