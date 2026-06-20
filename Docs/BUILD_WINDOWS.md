# Build dumbassbenkyou for Windows

## Verified toolchain

- Unity Editor: `6000.4.6f1`
- Build target: Windows x86_64 (`StandaloneWindows64`)
- Scripting backend: Mono (Unity default for this project)
- Render pipeline: Unity built-in render pipeline
- Required Unity module: Windows Build Support (Mono)
- Package dependency: `com.unity.ugui` `2.0.0`
- Built-in modules: Audio, JSON serialization, Particle System, Physics, UnityWebRequest, and UnityWebRequest Audio

No external SDK, server, API key, environment variable, or internet connection is required.

## Editor build

1. Open the repository in Unity `6000.4.6f1`.
2. Wait until the Console shows no compilation errors.
3. Choose **dumbassbenkyou > Regenerate Project Scenes**.
4. Open `Assets/Scenes/Main Room.unity` and press Play for a functional check.
5. Choose **dumbassbenkyou > Build Windows x86_64**.
6. Find the output at `Builds/Windows/dumbassbenkyou.exe`.

The build command regenerates scenes, selects Windows x86_64, includes Boot and Main Room in the correct order, and fails if `BuildPipeline` does not report success.

## Standard Unity Build Profiles flow

1. Open **File > Build Profiles**.
2. Select or add **Windows**.
3. Set architecture to **Intel 64-bit**.
4. Confirm `Assets/Scenes/Boot.unity` is first and `Assets/Scenes/Main Room.unity` is second.
5. Leave **Development Build** disabled for a release build.
6. Click **Build** and select a folder outside the repository or `Builds/Windows`.

Recommended output: `Builds/Windows/dumbassbenkyou.exe`. The entire output folder is required; do not distribute the `.exe` by itself.

## Command-line build

Run from PowerShell after adjusting the Unity path if needed:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.6f1\Editor\Unity.exe' `
  -batchmode -nographics -quit `
  -projectPath 'C:\path\to\dumbassbenkyou' `
  -executeMethod DumbassBenkyou.Editor.AppBuilder.BuildWindows `
  -logFile 'C:\path\to\dumbassbenkyou\Logs\build-windows.log'
```

## Verification checklist

- Launch `dumbassbenkyou.exe` and confirm Boot transitions into Main Room.
- Confirm the procedural room and companion are visible.
- Click the companion and confirm a reaction and dialogue.
- Start, pause, resume, complete, and stop a timer.
- Add, edit, complete, and delete a task.
- Change a volume and visual setting, restart, and confirm persistence.
- Open Credits and the data folder.
- Test window resizing, 1280×720, 1600×900, 1920×1080, and fullscreen.
- Confirm the build folder contains no audio that is not listed in `Docs/ATTRIBUTIONS.md`.

## Known build issues

- **Windows target is missing:** add Windows Build Support (Mono) to this exact Editor version in Unity Hub.
- **A local package cache reports access denied:** close all Unity instances, remove the generated `Library` folder, and reopen the project. Do not delete `Assets`, `Packages`, or `ProjectSettings`.
- **Audio fails after copying a file:** UnityWebRequest supports the listed formats, but a malformed or DRM-protected file is rejected. Re-encode a legally usable source as standard PCM WAV or Ogg Vorbis.
- **Start minimized appears to do nothing in Editor:** this is intentionally applied only in a Windows standalone player through `user32.dll`.

`Builds/`, `Library/`, `Logs/`, and other generated folders are ignored and must not be committed.

