<p align="center">
  <img src="docs/banner.jpg" alt="Spinback — Rewind Time · Uncover the Truth" width="100%" />
</p>

<h1 align="center">Spinback</h1>

<p align="center">
  <strong>A stylized 3D narrative investigation game where you scrub through time and tune audio frequencies using a DJ MIDI controller.</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.7.0f1-000000?style=flat&logo=unity&logoColor=white" alt="Unity 6" />
  <img src="https://img.shields.io/badge/Render%20Pipeline-URP%2017-0EA5E9?style=flat" alt="URP" />
  <img src="https://img.shields.io/badge/Input-MIDI%20(Minis)%20%2B%20KB%2FM-F59E0B?style=flat" alt="MIDI Input" />
  <img src="https://img.shields.io/badge/C%23-Unity%20Scripts-239120?style=flat&logo=csharp&logoColor=white" alt="C#" />
</p>

---

## Overview

**Spinback** is an interactive mystery investigation set during a lively apartment house party. Using a DJ controller (via MIDI) or keyboard & mouse, you rewind and scrub through the timeline of the evening, zoom in on suspicious conversations, isolate voices from the crowd by tuning the frequency potentiometer, collect clues, and assemble your investigation report to uncover what really happened.

### Key Features

- **Time-Scrubbing Timeline**: Spin the jog wheel (or scroll the mouse wheel) to rewind, pause, and replay the entire party timeline in real time via Unity Playables / Timeline.
- **Audio Frequency Isolation**: Zoom in on conversing NPCs and dial in the right audio frequency with the gain potentiometer to cut through ambient music and crowd noise.
- **Clue Collection & Investigation Report**: Spot interactive objects and overheard conversations, collect clues, and review/submit findings in an interactive 2D carousel report UI.
- **Native MIDI Controller Support**: Powered by [`jp.keijiro.minis`](https://github.com/keijiro/Minis) and Unity's Input System with a configurable `MidiBindingConfig` ScriptableObject.
- **Stylized Cel-Shaded Visuals**: Built on Unity 6 Universal Render Pipeline (URP) with MK Toon shaders, custom outlines, and post-processing volume profiles per time period.

---

## Controls

| Action | DJ MIDI Controller | Keyboard / Mouse (AZERTY & QWERTY) |
| :--- | :--- | :--- |
| **Look / Move Camera** | Mouse / Trackpad | `Mouse` or `Z Q S D` / `W A S D` (`F1` to toggle cursor) |
| **Zoom In / Out** | `TEMPO_FADER_1` / `TEMPO_FADER_2` | `Ctrl + Mouse Wheel`, `F` / `C`, or `Up` / `Down Arrow` |
| **Scrub / Rewind Timeline** | `JOG_ROLL_1/2`, `JOG_BUTTON_ROLL_1/2` | `Mouse Scroll Wheel` |
| **Hold / Pause Timeline** | `JOG_BUTTON_1` / `JOG_BUTTON_2` | Hold `Right Click` or `Alt` |
| **Tune Audio Frequency** | `GAIN_POT_1` / `GAIN_POT_2` | `Shift + Mouse Wheel` or `Left` / `Right Arrow` |
| **Interact / Collect Clue** | `BUTTON_2_CUE_1` / `BUTTON_2_ROLL_1` | `E` |
| **Toggle Investigation Report** | `BUTTON_1_CUE_1` / `BUTTON_1_ROLL_1` / `BROWSER_BUTTON` | `Tab` (or `R` / `I`) |
| **Switch Time Period / Checkpoint** | Configured `MidiBind` triggers | `Space` |
| **Pause Menu** | Configured `MidiBind` triggers | `Escape` + Mouse / `Submit` |
| **Skip Cinematic** | `IN_BUTTON_LONG_PRESS_1/2` | Hold `Space` or `Enter` |

> **Automatic Fallback:** When no physical MIDI controller is detected (`MidiBinding.IsMidiConnected == false`), `KeyboardMidiFallback` automatically activates so the entire game — including audio frequency tuning, timeline hold/pause, onboarding tooltips, and cinematic skipping — is 100% playable with keyboard & mouse. Plugging in a MIDI turntable seamlessly switches back to hardware input.

---

## Scene Flow

All 8 build scenes are registered in `ProjectSettings/EditorBuildSettings.asset` under `Assets/_Project/Scenes/`:

```text
Start.unity
  └─► (loads TransitionScene.unity additively)
        └─► Cinematics/Cinematic Start.unity
              └─► PlayScene_1.unity  ◄──►  PlayScene_2.unity
                    └─► (Pause.unity overlay)
                          └─► EndScene.unity
                                └─► Cinematics/Cinematic End.unity
```

---

## Project Structure

The repository follows a clean `_Project/` + `ThirdParty/` separation so game-specific code and assets stay isolated from Asset Store packages:

```text
Assets/
├── _Project/
│   ├── Art/
│   │   ├── Animations/        # Character & NPC animation clips/controllers
│   │   ├── Characters/        # Character models & animation FBX assets
│   │   ├── Environment/       # Apartment models & scene props
│   │   ├── Materials/         # Game-specific materials
│   │   ├── Shaders/           # Custom shaders
│   │   └── Textures/          # Custom textures
│   ├── Audio/                 # Conversations, ambience, music & UI SFX
│   ├── Data/
│   │   ├── Clues/             # Clue ScriptableObjects
│   │   ├── Input/             # InputSystem_Actions.inputactions
│   │   └── Signals/           # Timeline SignalAssets
│   ├── Prefabs/               # Characters, UI, Sound, Timeline, Lights, Objects
│   ├── Scenes/                # All 8 build scenes (+ Cinematics/)
│   ├── Scripts/               # Game C# codebase (Spinback.asmdef)
│   │   ├── Audio/             # Conversation & dynamic audio managers
│   │   ├── Camera/            # Camera follow, zoom & target detection
│   │   ├── Character/         # NPC outlines, naming & collider helpers
│   │   ├── Cinematics/        # PlayableDirector sequencer & video transitions
│   │   ├── Clue/              # Clue database, activators & interactables
│   │   ├── Game/              # GameManager, Onboarding steps & save state
│   │   ├── Midi/              # Minis MIDI binding & configuration
│   │   ├── Object/            # Interactable state machine & report data
│   │   ├── Steps/             # Start step triggers
│   │   ├── TimeSystem/        # Timeline rewind, UI sync & checkpoints
│   │   ├── UI/                # Carousel, cursor, pause menu, report, tooltips
│   │   └── Utils/             # Easings, anchors & helpers
│   ├── Settings/              # URP Pipeline assets, Renderers & Post-Processing
│   ├── UI/                    # UI sprites, fonts, designs & legacy assets
│   └── Videos/                # Transition video & RenderTexture
│
├── Resources/                 # Strictly runtime-loaded ScriptableObjects only
├── Plugins/                   # DOTween, ProceduralUIImage, TextMesh Pro
└── ThirdParty/                # Clock, Flow, GridMaster, ithappy, MKToon, Nenn,
                               # PandazoleHome, QuickOutline, SimpleToon, Skybox
```

---

## Getting Started

### Prerequisites

- **Unity Editor**: `6000.7.0f1` (Unity 6) with **Universal Render Pipeline (URP)**
- **Optional Hardware**: Any USB MIDI DJ controller (mapped via `Assets/Resources/MidiBindingConfig.asset`)

### Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/slyicies/spinback.git
   cd spinback
   ```
2. Open the project folder in **Unity Hub** using Unity **`6000.7.0f1`**.
3. Open `Assets/_Project/Scenes/Start.unity` and press **Play**.

---

## Tech Stack & Packages

- **Engine**: Unity `6000.7.0f1` (URP `com.unity.render-pipelines.universal`)
- **Input & MIDI**: `com.unity.inputsystem`, `jp.keijiro.minis`
- **Animation & Cutscenes**: `com.unity.timeline`, **DOTween** (`DG.Tweening`)
- **UI**: uGUI, **TextMesh Pro**, **ProceduralUIImage**
- **Rendering & FX**: **MK Toon (URP)**, **VolFx / Flow**, **QuickOutline**

---

## Contributing

Commits follow the **Angular Commit Message Convention**:

```text
<type>(<scope>): <description>
```

Allowed types: `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`.
