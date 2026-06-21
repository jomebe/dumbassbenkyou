# dumbassbenkyou

`dumbassbenkyou` is a cozy 3D Windows focus companion for studying, working, or quietly getting one thing done. It runs fully offline and builds its original stylized room and companion from Unity primitives, so the project has no dependency on a downloaded character or environment pack.

## Features

- Original procedural 3D study room with desk, laptop, lamp, window, bookshelf, books, plant, sofa, decorations, warm shadows, subtle camera drift, and optional particles.
- Original procedural companion with breathing, blinking, head movement, click reactions, five emotion states, multiple positions, and contextual dialogue.
- Complete focus timer with 25/5, 50/10, custom focus duration, breaks, start, pause, resume, stop, complete early, progress display, and active-session quit confirmation.
- Persistent Today/All task list with add, edit, complete, delete, and low/normal/high priority.
- Music playback with play/pause, previous/next, loop, shuffle, volume, and runtime folder discovery.
- Five independently mixed ambience channels: rain, café, fireplace, keyboard, and wind/night.
- 90 original English dialogue lines across startup, idle, focus, break, task, time-of-day, progression, encouragement, and click categories, with recent-line suppression.
- Separate XP and affection, level unlocks, streaks, total focus time, completed-session/task statistics, and a profile screen.
- Lighting, companion position, UI theme, and particle customization with visible unlock requirements.
- Persistent audio, resolution, fullscreen, VSync, quality, start-minimized, and general settings.
- JSON save with atomic temporary writes, previous-save backup, corruption recovery, and confirmed reset.
- Responsive 1280×720 reference UI that scales to 1600×900 and 1920×1080.
- Original generated Windows icon and original generated completion chime.

## Unity version

Use Unity `6000.4.6f1` with Windows Build Support (Mono) installed. This is newer than Unity 2022.3 LTS and is the version used for compilation and the verified Windows build.

## Open and run in the editor

1. Install Unity `6000.4.6f1` and its Windows Build Support module in Unity Hub.
2. In Unity Hub, choose **Add > Add project from disk** and select the repository root.
3. Wait for the first package import and script compilation.
4. Open `Assets/Scenes/Main Room.unity` for direct iteration, or `Assets/Scenes/Boot.unity` to test startup flow.
5. Press Play.

The generated scenes can be safely recreated with **dumbassbenkyou > Regenerate Project Scenes**. The Main Room uses `RuntimeBootstrap`, so no manually wired scene references are required.

## Keyboard shortcuts

| Shortcut | Action |
|---|---|
| `Space` | Start, pause, or resume the focus timer |
| `Esc` | Close the current overlay |
| `Ctrl+F` | Toggle fullscreen |
| `Ctrl+T` | Open tasks |
| `Ctrl+S` | Open settings |
| `Ctrl+C` | Open customization |
| `Ctrl+Q` | Quit, with confirmation during an active session |

## Add music

1. Copy legally licensed `.wav`, `.ogg`, or `.mp3` files into `Assets/StreamingAssets/Music/`.
2. Restart Play mode or the built app. Files are sorted by filename and discovered at startup.
3. Record the file, creator, source URL, and license in `Docs/ATTRIBUTIONS.md` before distribution.

An empty folder is valid. The UI reports that no music files were found and continues without errors.

## Add ambience

1. Copy legally licensed `.wav`, `.ogg`, or `.mp3` files into `Assets/StreamingAssets/Ambience/`.
2. Include one matching keyword in each filename: `Rain`, `Cafe`, `Fireplace`, `Keyboard`, or `Wind`.
3. Restart the app and use the Sound Desk sliders.
4. Update `Docs/ATTRIBUTIONS.md` before distribution.

Missing channels use a generated silent placeholder and do not interrupt the app.

## Replace the character

The current character is the attributed Shibahu FBX under `Assets/Resources/Models/Shibahu`. `CompanionCharacterController` adds runtime scaling, breathing, blink blendshape support, head reactions, and click interaction. `ProceduralRoomBuilder.BuildCompanion` loads it with the original procedural character retained as a missing-asset fallback.

1. Import a model whose license explicitly permits app/game use and redistribution in your intended build.
2. Replace the primitive construction in `BuildCompanion` with an instantiated prefab.
3. Keep a `CompanionCharacterController` or an adapter component exposing click reaction and emotion behavior.
4. If the model uses an Animator or blendshapes, map Neutral, Happy, Sleepy, Encouraging, and Surprised in that adapter.
5. Preserve the root collider so click reactions continue to work.
6. Add complete licensing details to `Docs/ATTRIBUTIONS.md` and the in-app Credits screen.

For VRM, import a Unity-6-compatible UniVRM release and verify both the importer license and the model's individual usage license. A model being downloadable does not automatically permit redistribution.

## Replace room assets

The room is built in `Assets/Scripts/Core/ProceduralRoomBuilder.cs`.

1. Import licensed models and materials under `Assets/Models`, `Assets/Materials`, and `Assets/Prefabs`.
2. Replace individual `Box`/`Sphere` calls with prefab instantiation while preserving approximate placement and camera sight lines.
3. Keep the named lights, camera, companion positions, and particle systems, or update the corresponding preset methods.
4. Test all four lighting presets and all three companion positions.
5. Update attribution documentation and the Credits overlay.

## Save data

Save data is stored as `dumbassbenkyou.save.json` under `Application.persistentDataPath` (`%USERPROFILE%\AppData\LocalLow\jomebe\dumbassbenkyou` on standard Windows installations). The previous valid save is retained as `.bak`. Use **Settings > Open data folder** to open the exact active folder.

## Troubleshooting

- **Unity reports missing Windows support:** install Windows Build Support (Mono) for `6000.4.6f1` through Unity Hub.
- **No music appears:** verify the extension and place the file directly inside `StreamingAssets/Music`, then restart the app.
- **An ambience slider is silent:** verify the filename contains its channel keyword and check master, ambience, and channel volumes.
- **Scene assets were deleted or changed:** run **dumbassbenkyou > Regenerate Project Scenes**.
- **The save cannot be read:** the app attempts `.bak` recovery and otherwise creates a clean save. The original files remain visible through **Open data folder**.
- **The UI is too large or small:** select one of the three supported resolutions in Settings; the Canvas Scaler is designed around 1280×720.
