# Basic Music Player using NFA (Project #13)

A Windows Forms application that models a basic music player as a **nondeterministic
finite automaton (NFA)** while also actually playing audio. The automaton runs in real
time alongside the music, and a live window animates the state set and transitions.

The interface uses a custom full-pixel retro deck: a frameless 1040x620 window, built-in
5x7 bitmap font, owner-drawn controls, a cassette, an equalizer, an LED state strip, and a
transition-history overlay. No external fonts or image assets are required at runtime.

## Features

- Pixel-art deck UI (owner-drawn buttons, panels, progress bar, cassette, equalizer).
- Real audio playback (MP3/WAV/M4A/AAC/WMA/FLAC via Windows Media Foundation through WPF
  `MediaPlayer`).
- Bundled sample: a short chiptune WAV is generated on first run, so it works out of the box.
- Live NFA window: active states light up and each transition is logged.
- Info window with two pixel tabs: formal definition and transition table.
- Full history overlay with the complete transition log.
- Built-in pixel font and palette; no external font installation needed.

## How to play local music

1. Click **OPEN**.
2. Select an audio file (`.mp3`, `.wav`, `.m4a`, `.aac`, `.wma`, or `.flac`).
3. Press **PLAY**.

`OPEN` loads the track but does not start it. Drag-and-drop is not supported.

## NFA model

`M = (Q, Sigma, delta, q0, F)`

- `Q = { Stop, Play, Pause, Rewind, Fast Forward }`
- `Sigma = { Play, Pause, Stop, Rewind, Fast Forward }`
- `q0 = Stop`
- `F = { Stop }`

| State | Play | Pause | Stop | Rewind | Fast Forward |
|---|---|---|---|---|---|
| **->Stop (F)** | {Play} | {Stop} | {Stop} | {Stop} | {Stop} |
| **Play** | {Play} | {Pause} | {Stop} | {Play, Rewind} | {Play, Fast Forward} |
| **Pause** | {Play} | {Pause} | {Stop} | {Pause, Rewind} | {Pause, Fast Forward} |
| **Rewind** | {Play} | {Pause} | {Stop} | {Rewind} | {Fast Forward} |
| **Fast Forward** | {Play} | {Pause} | {Stop} | {Rewind} | {Fast Forward} |

The pairs such as `{Play, Rewind}` are the nondeterministic transitions. `delta` is
complete: every state has an entry for every input.

Reset is not an NFA input. It forces the machine back to `q0` and returns the player to
`Stop`.

## Controls

- **OPEN** - choose an audio file.
- **REW / PLAY / PAUSE / STOP / FWD** - apply the NFA input and control playback.
  `REW` and `FWD` seek 5 seconds.
- **RESET** - stop audio, clear the log, and return to `Stop`.
- **LIVE** - open the animated live NFA feed.
- **LOG** - toggle the full transition-history overlay (`L` also toggles it).
- **INFO** - open the formal definition / transition table window.
- Click the progress bar to seek.
- When a track ends, the player applies `Stop` automatically.
- `Esc` closes the history overlay or the active child window.
- Drag the title strip to move the deck; use the title-bar buttons to minimize or close.

## Build and run

Requires the .NET 10 SDK (Windows).

```powershell
dotnet build Source_Code/MusicPlayerNFA/MusicPlayerNFA.csproj
dotnet run --project Source_Code/MusicPlayerNFA/MusicPlayerNFA.csproj
```

Or open `Source_Code/MusicPlayerNFA.slnx` in Visual Studio and run.

## Project structure

```
Source_Code/MusicPlayerNFA/
  Program.cs
  Form1.cs / Form1.Designer.cs     Main deck, layout, events, history overlay control
  InfoForm.cs                      Tabs for formal definition / transition table
  Models/
    NfaDefinition.cs               Q, Sigma, delta, q0, F (single source of truth)
    MusicPlayerNfa.cs              Builds the player NFA
    NfaSimulator.cs                State-set machine + change events
  Audio/
    PlaybackController.cs          WPF MediaPlayer wrapper + StateChanged event
    SampleAudio.cs                 Generates the bundled chiptune WAV
  UI/
    PixelTheme.cs                  Palette
    PixelFont.cs                   Built-in 5x7 bitmap font and text helpers
    PixelSurface.cs                Pixel-aligned drawing helpers (panels, bevels, scanlines)
    PixelIcons.cs                  Vector pixel icons
    PixelForm.cs                   Frameless pixel window chrome
    PixelButton.cs                 Owner-drawn chunky button
    PixelPanel.cs                  Beveled panel
    PixelLabel.cs / PixelDot.cs    Text and indicator primitives
    PixelProgressBar.cs            Segmented seek bar
    CassetteControl.cs             Cassette + spinning reels
    EqualizerControl.cs            Animated equalizer bars
    PixelLedStrip.cs               State-set LED strip
    VolumeControl.cs               Volume slider
    HistoryOverlay.cs              Full-deck transition log overlay
    LogView.cs                     Live-window transition log
    PixelTextView.cs               Wrapped/scrolling text view
    DiagramControl.cs              NFA graph renderer for the live feed
    LiveDiagramForm.cs             Live feed window
  Assets/
    NFA_State_Diagram.png          Reference diagram (not loaded at runtime)
```

## Customizing the pixel look

All colors live in `UI/PixelTheme.cs`. The bitmap glyphs live in `UI/PixelFont.cs`; add or
adjust glyphs there if you need extra characters. Layout measurements are in `Form1.cs`,
`InfoForm.cs`, `DiagramControl.cs`, and `LiveDiagramForm.cs`.
