# Brawl Stars 2.0 — Offline Prototype

An original, offline-first 3D arena brawler prototype for Android, built with Unity.

## Current milestone
- Unity project foundation (Unity 2022.3 LTS)
- Runtime-generated stylized desert arena and original placeholder fighter
- Offline enemy bots
- Mobile joystick and attack controls
- Main menu, match HUD, win/defeat flow
- Android APK build workflow

This is an original fan-inspired project. It does not include Supercell assets, characters, logos, or game files.

## Build
The GitHub Actions workflow is in **Actions → Android APK**. A Unity Personal license is required:
1. Create a Unity license file using Unity's official activation process.
2. Add it to repository Actions secrets as `UNITY_LICENSE`.
3. Run the workflow manually.

The workflow uploads the APK as an Actions artifact. No release is published.

## Controls
- Left virtual joystick: move
- ATTACK: fire
- SUPER: short burst ability (prototype)

## Project
Open the repository folder in Unity Hub using Unity **2022.3 LTS**.
