# UnityChanGame

A 3D platformer game built in Unity featuring Unity-Chan as the main playable character.

![Engine](https://img.shields.io/badge/engine-Unity%202022.3%20LTS-black?logo=unity)
![Platform](https://img.shields.io/badge/platform-PC-blue)
![License](https://img.shields.io/badge/license-Unspecified-lightgrey)

## Table of Contents
- [Demo](#demo)
- [Project Details](#project-details)
- [Controls](#controls)
- [Technologies Used](#technologies-used)
- [How to Run / Build](#how-to-run--build)
- [How to Play](#how-to-play)
- [Notes for Developers](#notes-for-developers)
- [Credits](#credits)
- [License](#license)

## Demo

[![Watch Demo](https://img.shields.io/badge/Watch%20Demo-Gameplay%20Video-blue?style=for-the-badge&logo=youtube&logoColor=white)](https://res.cloudinary.com/dv7fu8gwf/video/upload/v1786214870/UnityChanGame_-_StartMenu_-_Windows_Mac_Linux_-_Unity_2022.3.62f3__DX11__2026-08-08_23-45-29_gm6iir.mp4)

*Click the button above to watch the full gameplay demo.*

> GitHub strips raw `<video>` tags from rendered READMEs, so a native inline player isn't possible on github.com. The badge above works with no extra files needed. For a richer preview:
> - **Best result:** add a short looping GIF at `docs/demo.gif` and swap the badge line for `![Demo](docs/demo.gif)` — GIFs autoplay directly in the README with no click needed.
> - **True inline playback:** drag-and-drop the mp4 into a GitHub issue/PR comment box on github.com — GitHub will host it and give you a `user-images.githubusercontent.com` URL that *does* play inline in rendered markdown. Swap that URL in here once you have it.

## Project Details
- **Objective:** Collect 12 rotating diamonds to win the game before the 50-second timer runs out.
- **Player Mechanics:** Control the character across platforms while avoiding falling off the map, which triggers a game over.
- **AI Enemies:** Enemies utilize Unity's NavMesh navigation system to actively pursue the player.
- **Level Obstacles:** Includes moving platforms and ledge mechanics to navigate.
- **Game Flow:** Features a main menu start screen, in-game UI (score, timer, and game status), and auto-return functionality after win/loss conditions.

## Controls
| Action | Input |
|---|---|
| Move | WASD or Arrow keys |
| Jump | Space |
| Camera | Mouse (click + drag), or Unity's default free camera in editor |

## Technologies Used
- Unity Engine (tested with Unity 2022.3 LTS)
- C#
- Unity NavMesh (AI Navigation)
- TextMesh Pro
- Unity UI
- Unity Audio

## How to Run / Build
1. Open the project in Unity (2022.3 recommended).
2. Let Unity import assets and compile scripts.
3. Open the `Main` scene (or the scene marked as the build/Start Menu scene).
4. Press Play in the editor to test locally.
5. To create a standalone build: File → Build Settings → select target platform → Build.

## How to Play
- Start the game from the main menu.
- Collect all 12 diamonds before the 50-second timer ends to win.
- Avoid falling off the map — falling triggers a game over and returns you to the start menu after a short delay.
- Enemies will chase you; use platforms and timing to avoid them.

## Notes for Developers
- NavMesh Agents are used for enemy pathfinding — rebake NavMesh if you modify level geometry.
- Timers and score logic are implemented in C# scripts inside the `Scripts` folder (look for files named `GameManager`, `PlayerController`, `EnemyAI`, etc.).
- TextMesh Pro is required for the UI elements included in the project. If migrating Unity versions, reimport TMP and fix font assets as needed.

## Credits
- Unity-Chan model and assets provided by Unity Technologies (check the asset package license if included).

## License
Specify your license here (e.g., MIT) or remove this section if you prefer a different license.
