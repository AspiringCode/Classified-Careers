# Classified Careers

A 3D career-exploration and espionage adventure game built in Unity for the **2024–2025 FBLA** competition.

## Overview

In *Classified Careers*, you take on covert assignments for Dr. Voss that introduce real-world career workflows through interactive missions:

- **Detective Mission (Street Clues):** Explore the town and rebel camp to locate, inspect, and analyze evidence (`ClueProgressTracker`).
- **Programming Terminal:** Complete logic and scripting challenges via an in-game pseudocode console (`pseudocodeConsole`).
- **Drone Mission:** Navigate and operate a drone through procedurally assisted urban environments across standard and hard difficulties (`Mission 2` / `Mission2Hard`).

Includes multiple story branches, difficulty modes, and endings (`EndingOne` through `EndingTen`).

## Tech Stack

- **Engine:** Unity `6000.4.3f1` (Universal Render Pipeline / URP)
- **Language:** C#
- **Target Platform:** Windows (x64)

## Repository Structure

```text
Assets/           # Game scenes, C# scripts, 3D models, UI, audio, shaders
Packages/         # Unity Package Manager manifest and lockfile
ProjectSettings/  # Unity project configuration and build scene list
```

## Opening the Source Project

1. Install **Unity `6000.4.3f1`** via Unity Hub (with Windows Build Support).
2. Clone this repository and add the folder in Unity Hub.
3. Open `Assets/Main Game/Main_Menu.unity` as the entry scene (all 35 build scenes are configured in `ProjectSettings/EditorBuildSettings.asset`).

## Running the Windows Build

1. Download `Classified-Careers-Windows-x64.zip` from the repository's **Releases** page.
2. Extract the entire archive (keep `Contraposition1.exe`, `Contraposition1_Data/`, `MonoBleedingEdge/`, `D3D12/`, and all `.dll` files together in the same folder).
3. Run `Contraposition1.exe`.

## Credits

- **Game Logic & Gameplay:** Aashrith Pisupati, Pragyan Singh
- **Game Visuals:** Aashrith Pisupati & royalty-free assets
- **Presentation & Trifold:** Jai Bindlish
- **Audio:** Royalty-free audio assets
