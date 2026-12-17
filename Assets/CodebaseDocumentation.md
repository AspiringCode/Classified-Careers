
# Codebase Documentation

This document describes the Unity project contained in this `Assets` directory. It focuses on authored gameplay code and project structure, and summarizes imported packages and asset libraries separately.

## Project At A Glance

<<CLASSIFIED CAREERS>>

- Engine: Unity `6000.4.3f1`
- Render pipeline: Universal Render Pipeline, with URP 17.4 packages in `Packages/manifest.json`
- Input: Unity Input System, plus some legacy `Input` API polling in scene scripts
- Main authored areas:
  - `Main Game`: menu flow, dialogue, mission select, timer/results screens, score and morality/resource UI
  - `Drone Mission`: first-person drone mission, procedural city generation, pseudocode compiler, scan validation, entity counters
- Imported/support areas:
  - `Main Game/StarterAssets`: Unity Starter Assets first-person controller and input helpers
  - `Main Game/TextMesh Pro` and `Drone Mission/TextMesh Pro`: TextMesh Pro resources, examples, shaders, fonts
  - `Main Game/Art`: low-poly city assets, fantasy skyboxes, prefabs, materials, models, and demo scenes
  - `Drone Mission/Demo`: asset demo scene content

## Inventory Snapshot


- `97` C# files total
- `55` authored C# files outside imported `TextMesh Pro` and `StarterAssets`
- `70` Unity scenes
- `161` prefabs
- `158` materials
- `111` FBX models
- `60` Unity asset files
- `3` `.inputactions` files
- `1268` Unity `.meta` files


## Top-Level Structure

### `Main Game/`

Primary 2D/UI game flow and narrative shell.

Important child folders:

- `Main Game/Scripts`: main menu, configuration, score display, and simple menu animations
- `Main Game/AttachedScipts`: most scene-attached MonoBehaviours for timers, mission map UI, dialogue, results, panels, and animation helpers
- `Main Game/AttachedScipts/DecisionTree`: dialogue variants that route into fixed or random decision scenes
- `Main Game/Art`: city/skybox/model assets and prefabs used by mission scenes
- `Main Game/StarterAssets`: imported Starter Assets first-person controller and input system scripts
- `Main Game/TextMesh Pro`: TMP fonts, examples, shaders, resources
- `Main Game/Settings`: URP renderer and pipeline assets
- `Main Game/Sound`: audio assets

### `Drone Mission/`

First-person drone mission implementation and supporting assets.

Important child folders:

- `Drone Mission/Scripts`: authored drone mission systems
- `Drone Mission/Scenes`: mission scenes, including `Mission 2.unity` and `Mission2Hard.unity`
- `Drone Mission/Materials`: mission materials
- `Drone Mission/TextMesh Pro`: local TMP resources
- `Drone Mission/Demo`: imported low-poly city demo content

### `Resources/`

Contains Unity performance testing run metadata:

- `PerformanceTestRunInfo.json`
- `PerformanceTestRunSettings.json`

### Root Assets

- `Thingy.cs`: empty MonoBehaviour stub
- `Mission1Hard.unity`: root-level scene
- `PlayerInput.inputactions`: root player/UI input actions
- `UniversalRenderPipelineGlobalSettings.asset`: root URP global settings

## Package And Runtime Dependencies

The project uses standard Unity packages plus several optional systems:

- `com.unity.render-pipelines.universal` and `com.unity.shadergraph` for URP rendering
- `com.unity.inputsystem` for generated input action assets and Starter Assets input
- `com.unity.cinemachine` for camera tooling
- `com.unity.postprocessing` for post-processing profiles
- `com.unity.ai.assistant`, `com.unity.ai.inference`, and `com.unity.ai.navigation`
- `com.unity.test-framework` and `com.unity.test-framework.performance`, although no authored tests were found in `Assets`
- `com.unity.ugui` and TextMesh Pro resources for UI

## Scene Map

Authored scenes outside imported example/demo folders:

- Root:
  - `Mission1Hard.unity`
- Main game:
  - `Booting.unity`
  - `First_Meeting.unity`
  - `Introduction.unity`
  - `Main_Menu.unity`
  - `Controls.unity`
  - `Configuration.unity`
  - `MissionSelect.unity`
  - `Mission_Select.unity`
  - `Mission1.unity`
  - `DifficultyOne.unity`
  - `DifficultyTwo.unity`
  - `D1.unity` through `D6.unity`
  - `ResultsScene.unity`
  - `ResultsSceneTwo.unity`
  - `ScoreScreen.unity`
  - `Final Screen.unity`
  - `EndingOne.unity` through `EndingTen.unity`
- Drone mission:
  - `Drone Mission/Scenes/Mission 2.unity`
  - `Drone Mission/Scenes/Mission2Hard.unity`

Imported/demo scenes also exist in `TextMesh Pro`, `Fantasy Skybox FREE`, `StarterAssets`, and `Drone Mission/Demo`.

## High-Level Game Flow


1. `Booting` runs `DotsCycler`, animating boot text and loading `First_Meeting`.
2. `First_Meeting` uses `DialogueManager` to type dialogue and load the next configured scene.
3. `Main_Menu` uses `ButtonNavigation` for keyboard menu navigation.
4. Mission selection uses `MissionButton`, `MissionOverlayController`, `MissionOverlayAnimator`, map panning, and panel helpers.
5. Configuration screens use `Config` to spend resources for more mission time.
6. Timed mission scenes use one of the countdown scripts to decrement time and resources.
7. Drone mission scenes use `MouseLock`, `pseudocodeConsole`, `Detector`, `UIManager`, and procedural generation scripts.
8. Result scenes use `PostTimerResultDisplay`, `ResourceAssignment`, `ScoreShowcase`, and `ScoreCalculator`.
9. Ending scenes likely present final narrative outcomes.


- `Introduction`
- `Controls`
- `First_Meeting`
- `Configuration`
- `ResultsScene`

## Shared Global State

The global game state lives in `Drone Mission/Scripts/GlobalValues.cs`:

```csharp
public static class GlobalValues
{
    public static int totalHumansFound = 0;
    public static int totalRobotsFound = 0;
    public static float resources = 1000;
    public static int time = 120;
    public static int timeHard = 90;
    public static int morality = 50;
    public static int corporate_royalty = 50;
    public static bool help = false;
    public static bool options = false;
    public static bool outdatedText = false;
    public static int missionLevel = 1;
}
```

Because Unity compiles C# files in `Assets` into the same default assembly unless assembly definitions are added, this static class is used across both `Main Game` and `Drone Mission`.

Key consumers:

- Resource/time configuration: `Config`
- Timers/resource drain: `CountdownAndTimer`, `CountdownTimerTwo`, `CountdownTimerIDK`, `CountdownAndTimerOtherIDK`
- Drone mission counters: `Detector`, `Colider`, `UIManager`
- Score/morality displays: `ScoreShowcase`, `ScoreCalculator`, `ResourceAssignment`
- Console state indicator: `pseudocodeConsole`, `outputSwitcher`
- Options/help navigation flags: `PanelManager`

There is no persistence layer for `GlobalValues`; values reset when the application domain reloads. Mission unlock state uses `PlayerPrefs` in `MissionButton`.

## Input

The project mixes the new Unity Input System and legacy `Input` polling.

Input action assets:

- `PlayerInput.inputactions`
  - Maps: `Player`, `UI`
  - Player actions: `Move`, `Look`, `Fire`
  - UI actions: `Navigate`, `Submit`, `Cancel`, `Point`, `Click`, `ScrollWheel`, and tracked-device actions
- `Drone Mission/InputSystem_Actions.inputactions`
  - Player actions: `Move`, `Look`, `Attack`, `Interact`, `Crouch`, `Jump`, `Previous`, `Next`, `Sprint`
  - UI actions similar to root `PlayerInput`
- `Main Game/StarterAssets/InputSystem/StarterAssets.inputactions`
  - Player actions: `Move`, `Look`, `Jump`, `Sprint`, `altitudeUp`, `altitudeDown`
  - UI actions: pointer, click, navigation, submit, cancel

Legacy input polling examples:

- Menu navigation: arrow keys and Return in `ButtonNavigation`
- Map panning: mouse drag, WASD, arrows, and legacy axes in `MapPanner`/`MapPanController`
- Terminal toggle: `Alpha1` in `MouseLock`
- Timed text skip: Return in `Typer1`
- Quit: Escape in `Escape`
- Regenerate city: Jump button and `R` in `GeneratedObjectControl`

## Authored Script Reference

### Main Game/Scripts

| Script | Class | Responsibility |
| --- | --- | --- |
| `ButtonNavigation.cs` | `ButtonNavigation`, `ButtonData` | Keyboard navigation for menu buttons. `ButtonData` stores a button plus normal/highlight sprites. Tracks selected index, swaps sprites, invokes selected button on Return, and exposes `PlayGame`, `OpenOptions`, `QuitGame`. |
| `Config.cs` | `Config` | Configuration purchase button. Displays current time/resources and spends `GlobalValues.resources` to increase `GlobalValues.time` and `GlobalValues.timeHard`. |
| `ConfigManager.cs` | `ConfigManager` | Loads a configured scene string, usually to return from configuration. |
| `fblaScript.cs` | `fblaScript` | Moves an object from an off-screen/start position to a target position over two seconds, with mouse click skip. |
| `ScoreShowcase.cs` | `ScoreShowcase` | Updates TMP text with morality, corporate loyalty, and resource totals. |
| `titleScript.cs` | `titleScript` | Moves a title object into place over two seconds, with mouse click skip. |

### Main Game/AttachedScipts

This folder contains most scene-specific UI behaviors.

| Script | Class | Responsibility |
| --- | --- | --- |
| `ButtonFollower.cs` | `FollowMap` | Keeps a UI button offset relative to a moving map RectTransform. |
| `closeOverlay.cs` | `MissionOverlayController` | Launches a mission scene, opens configuration scene, and closes the mission overlay. |
| `ClueProgressTracker.cs` | `ClueProgressTracker` | Singleton counter for total clues found. Persists across scenes with `DontDestroyOnLoad`. |
| `CountdownTimer.cs` | `CountdownAndTimer` | Pre-countdown plus active mission timer using `GlobalValues.time`; drains resources, loads a configured scene when time ends, and routes to `ResultsScene` when resources reach zero. |
| `CountDownTimerIDK.cs` | `CountdownTimerIDK` | Button-started hard timer using `GlobalValues.timeHard`; loads `ResultsScene` on timeout. |
| `CountdownTimerOtherIDK.cs` | `CountdownAndTimerOtherIDK` | Pre-countdown hard timer using `GlobalValues.timeHard`; loads a configured scene on timeout. |
| `CountdownTimerTwo.cs` | `CountdownTimerTwo` | Button-started normal timer using `GlobalValues.time`; drains resources and loads `ResultsScene` on timeout or resource depletion. |
| `Cycler.cs` | `DotsCycler` | Boot text dot animation. Shows `COMPLETE`, then loads `First_Meeting`. |
| `DismissScript.cs` | `InfoPanelDismiss` | Hides an info panel. |
| `Escape.cs` | `Escape` | Quits the application when Escape is pressed. |
| `firstMeetingController.cs` | `DialogueManager` | Types first meeting dialogue, lets the player skip the current line, and loads `nextSceneName` after the final line. |
| `HideButton.cs` | `ButtonActivatorManager` | Waits for a trigger button to become active, attaches a click listener, then activates configured objects once. |
| `IndeterminateLoadingBar.cs` | `IndeterminateLoadingBar` | Loops a RectTransform block across a loading bar. |
| `InfiniteScrollDown.cs` | `InfiniteDownwardScroll` | Scrolls two RectTransforms downward and wraps them for infinite background movement. |
| `MapFollower.cs` | `MapFollower` | Keeps an object in sync with map movement using initial local-position offsets. |
| `MapPanController.cs` | `MapPanController` | Drag handler and keyboard pan controller with explicit min/max anchored-position clamps. |
| `mapPanner.cs` | `MapPanner` | Mouse-drag and keyboard map panning with velocity, flick inertia, deceleration, and viewport/map bounds clamping. |
| `MissionButton.cs` | `MissionButton` | Controls mission button unlock state. Missions 1 and 2 are always unlocked; later missions depend on `PlayerPrefs` completion for the prior mission. Opens an overlay on click. |
| `MissionOverlayAnimator.cs` | `MissionOverlayAnimator` | On enable, expands an image and types configured TMP text blocks. |
| `PanelManager.cs` | `PanelManager` | Main mission-map panel controller. Switches between parent panels A/B, opens zoom panels, moves between zoom siblings, tracks child action state, and routes help/options buttons. |
| `PostTimerResultDisplay.cs` | `PostTimerResultDisplay` | Unlocks result panels based on `ClueProgressTracker.Instance.totalCluesFound` thresholds of 2, 5, and 8. Can load a decision scene by name. |
| `ProgressButton.cs` | `ProgressButton` | One-shot clue/progress button. Registers sentence progress, opens an info panel, and enables an icon. |
| `ResourceAssignment.cs` | `ResourceAssignment` | Applies morality and corporate-loyalty deltas for decision buttons. |
| `ScoreCalculator.cs` | `ScoreCalculator` | Computes and displays a final score using morality/corporate loyalty alignment plus a random 0-100 addition. |
| `ScrollUp.cs` | `CreditsScroller` | Starts after a pause and scrolls credits upward. |
| `SentenceTracker.cs` | `SentenceTracker`, `SentenceData` | Tracks clue sentence progress, updates sentence text variants/counters, and increments global clue count. |
| `ShowButtonAfterDelay.cs` | `ShowButtonAfterDelay` | Shows a button after a coroutine delay, invokes it on Return, and loads a configured scene. |
| `slideDown.cs` | `SlideImageDown` | Moves a RectTransform downward over a configured duration. |
| `Typer1.cs` | `Typer1` | Types a configured string into TMP text; Return skips to full text. |
| `vossMove.cs` | `MoveImage` | Moves a RectTransform left after a delay. |

### Main Game/AttachedScipts/DecisionTree

These scripts are dialogue controllers

| Script | Class | Responsibility |
| --- | --- | --- |
| `D1.cs` | `DOne` | Types dialogue line by line, shows the Next button only after typing completes, then loads `nextSceneName`. |
| `D2.cs` | `DTwo` | Same as `DOne`, but after the final line randomly loads one of `possibleNextScenes`. |
| `AltD1.cs` | `AltDOne` | Alternate version where the Next button stays active and can skip the current typing coroutine. Loads `nextSceneName`. |
| `AltD2.cs` | `AltDTwo` | Alternate random-route version with active skip behaviour and `possibleNextScenes`. |

### Drone Mission/Scripts

| Script | Class | Responsibility |
| --- | --- | --- |
| `BuildingGenerator.cs` | `BuildingGenerator` | Builds a vertical building stack based on Perlin noise. Spawns base, middle, and top pieces, parents them to the generator, and registers generated objects. |
| `ChangeColor.cs` | `ChangeColor` | Sets the attached renderer material color to grey on start. |
| `Colider.cs` | `Colider` | Simple trigger scanner. Tags `Human`/`Robot` objects as `Found` and increments global counters. |
| `Detector.cs` | `Detector` | Main mission scan validator. Uses flags set by the pseudocode compiler to decide whether a collision counts, updates human/robot counters, tags found entities, displays pass/fail unit-test UI, logs status output, notification counts, and fade animations. |
| `Generator.cs` | `GeneratedObjectControl` | Singleton registry for generated objects. Regenerates Perlin/grid content on Jump, clears generated objects, and reloads scene 0 on `R`. |
| `GlobalValues.cs` | `GlobalValues` | Static global state for counters, resources, timers, morality, corporate loyalty, help/options flags, outdated-output flag, and mission level. |
| `GridSpawner.cs` | `GridSpawner` | Spawns a rectangular grid of prefabs with configurable dimensions, origin, and offset. |
| `MouseLock.cs` | `MouseLock` | Opens/closes the coding terminal. Pauses the countdown timer, toggles UI panels, changes cursor lock/visibility, and disables the drone movement script while the terminal is open. |
| `outputSwitcher.cs` | `outputSwitcher` | Switches terminal UI between coding console, output window, and unit-test result view. Updates active button colors and clears notifications. |
| `PerlinGenerator.cs` | `PerlinGenerator` | Singleton Perlin noise texture generator. Supports randomized offsets, grid sampling, optional 3D visualization, UI texture preview, and slider-controlled noise scale. |
| `pseudocodeConsole.cs` | `pseudocodeConsole` | Lightweight keyword-based compiler for player pseudocode. Parses scan intent, human/robot targets, Found tagging, and count commands; spends resources on compile; sets `Detector` validation flags; writes compile status and warning state. |
| `SceneSwitch.cs` | `CountdownPanelSwitcher` | Pre-countdown panel switcher. Disables one panel and enables another after a countdown. |
| `SpawnNew.cs` | `SpawnNew` | Spawns a configured number of prefab instances at random positions, attempts to avoid buildings, scales/rotates the new objects, and logs their tags. |
| `UIManager.cs` | `UIManager` | Updates human/robot found counter text and resource text during drone missions. |

### Imported Starter Assets

The project includes `Main Game/StarterAssets`, including:

- `FirstPersonController.cs`
- `BasicRigidBodyPush.cs`
- `StarterAssetsInputs.cs`
- Mobile virtual input scripts

These are imported support scripts for first-person movement, camera look, physics pushing, and mobile controls. `MouseLock` references `StarterAssetsInputs` to disable look/cursor behaviour while the terminal is open.

### Imported TextMesh Pro Examples

The project includes the standard TextMesh Pro examples and extra scripts under `Main Game/TextMesh Pro/Examples & Extras/Scripts`. These are Unity sample scripts such as `Benchmark01`, `VertexJitter`, `TeleType`, `TMP_TextSelector_A`, and similar demonstration utilities. They are not core gameplay code unless referenced by a scene.

## Core Systems

### Mission Selection

Mission select is driven by:

- `MissionButton`
- `MissionOverlayController`
- `MissionOverlayAnimator`
- `PanelManager`
- map movement helpers

Unlock logic is currently local to `MissionButton`:

- Mission 1 and Mission 2 are always interactable.
- Mission N for N greater than 2 checks `PlayerPrefs.GetInt("Mission" + (missionID - 1) + "_Completed", 0) == 1`.

The documentation pass did not find code that writes `MissionX_Completed`, so mission completion persistence may be assigned elsewhere in scenes or still incomplete.

### Configuration And Economy

The resource economy is global and static:

- Starting resources: `1000`
- Normal mission time: `120`
- Hard mission time: `90`
- Config purchase cost: `200`
- Config purchase reward: `30` seconds added to both normal and hard timers

Timers drain resources by subtracting `remainingTime / 20000` every frame while active. Compiling pseudocode costs `100` resources.

### Dialogue And Narrative

Dialogue scripts use TextMesh Pro text fields, coroutines, and configurable timings:

- `DialogueManager` handles the first meeting.
- `DOne`, `DTwo`, `AltDOne`, and `AltDTwo` handle decision-tree style Voss dialogue.
- `Typer1` provides a reusable typewriter effect for arbitrary configured text.

Most scene transitions are controlled by public string fields in the Inspector, which makes scene names data-driven but also sensitive to typos.

### Drone Mission Coding Console

The drone mission coding mechanic is split across three scripts:

- `pseudocodeConsole`: compiles/parses the player's pseudocode
- `Detector`: applies the resulting validation flags during trigger collisions
- `outputSwitcher`: presents console/output/unit-test views

The compiler is intentionally keyword-based rather than a real parser. It normalizes source to lowercase and searches for terms:

- Scan intent: `ontriggerenter`, `trigger`, `collision`, `collide`, `collider`, `scan`, `detect`, `sensor`, `radius`, `range`
- Human targets: `human`, `humans`, `civilian`, `civilians`, `person`, `people`
- Robot targets: `robot`, `robots`, `bot`, `bots`, `machine`, `machines`
- All-target aliases: `all entities`, `all targets`, `entities`, `targets`, `friendly`, `hostile`
- Found tagging: `found`, `tag other`, `other.tag`, `set tag`
- Count command: `count`, `totalhumansfound`, `totalrobotsfound`, `increment`, `++`

Compile failure occurs when scan intent or targets are missing. Missing Found tagging or count commands are warnings. The compiler writes validation booleans into `Detector`, which displays pass/fail unit-test results and controls collision behaviour.

### Procedural Generation

The procedural building system is based on:

- `PerlinGenerator`
- `GridSpawner`
- `BuildingGenerator`
- `GeneratedObjectControl`

`PerlinGenerator` generates a `Texture2D`, optionally displays it in a `RawImage`, and samples stepped grid values. `GridSpawner` creates a grid of building generator prefabs. `BuildingGenerator` samples Perlin values at its world position to choose building height and spawns random base/middle/top pieces. `GeneratedObjectControl` tracks generated objects so they can be cleared/regenerated.

### Clues, Results, And Scoring

Clue progress:

- `ClueProgressTracker` persists total clue count across scenes.
- `ProgressButton` increments a specific `SentenceTracker` entry and global clue count.
- `SentenceTracker` updates sentence variants and progress counters.
- `PostTimerResultDisplay` unlocks panels at clue thresholds of 2, 5, and 8.

Morality/corporate loyalty:

- `ResourceAssignment` modifies `GlobalValues.morality` and `GlobalValues.corporate_royalty`.
- `ScoreShowcase` displays current values.
- `ScoreCalculator` calculates a final score from the alignment between morality and corporate loyalty, plus randomness.

## Maintenance Notes

### File/Class Name Mismatches

Several MonoBehaviour file names differ from their class names:

- `ButtonFollower.cs` contains `FollowMap`
- `closeOverlay.cs` contains `MissionOverlayController`
- `CountdownTimer.cs` contains `CountdownAndTimer`
- `Cycler.cs` contains `DotsCycler`
- `DismissScript.cs` contains `InfoPanelDismiss`
- `firstMeetingController.cs` contains `DialogueManager`
- `HideButton.cs` contains `ButtonActivatorManager`
- `InfiniteScrollDown.cs` contains `InfiniteDownwardScroll`
- `mapPanner.cs` contains `MapPanner`
- `ScrollUp.cs` contains `CreditsScroller`
- `slideDown.cs` contains `SlideImageDown`
- `vossMove.cs` contains `MoveImage`
- `Generator.cs` contains `GeneratedObjectControl`
- `SceneSwitch.cs` contains `CountdownPanelSwitcher`

Unity projects are easiest to maintain when MonoBehaviour class and file names match. Renaming these requires care because existing scene/prefab script references can break if `.meta` GUIDs or script bindings are not preserved.

### Static State

`GlobalValues` and `pseudocodeConsole` use static state. This is simple, but it means:

- Values reset on domain reload or application restart.
- Values can leak between scenes during a single play session.
- Tests, if added later, will need explicit reset setup.

### Scene Name Safety

Scene loads are mostly raw strings. Misspelled scene names or missing build settings entries will fail at runtime. A central scene-name constants file or ScriptableObject could reduce this risk.

### Null Reference Risk

Most scripts expose public Inspector fields and assume they are assigned. Some scripts guard against nulls, but many do not. Missing TMP, Button, RectTransform, panel, or singleton references can cause runtime exceptions.

### Timer Resource Drain

Timer scripts subtract `remainingTime / 20000` every frame. Since `remainingTime` changes over time and this is frame-rate dependent, resource cost varies with frame rate. If resource drain should be deterministic, use `Time.deltaTime` in the formula.

### Duplicate Timer And Dialogue Logic

There are several variants of countdown timers and dialogue managers with similar logic. Consolidating them into reusable configurable components would reduce bugs, but should be done carefully because scenes may depend on the current public fields.

### Tests

No authored test scripts were found. The best first test targets would be pure or mostly pure logic:

- `pseudocodeConsole` parsing rules
- `ScoreCalculator` score formula after extracting it from `Start`
- `SentenceTracker` progress counting
- `MissionButton` unlock logic after extracting the `PlayerPrefs` lookup

## Practical Entry Points For Future Work

- To change main menu behaviour: start with `Main Game/Scripts/ButtonNavigation.cs`.
- To change mission selection or map panels: start with `Main Game/AttachedScipts/MissionButton.cs`, `closeOverlay.cs`, `MissionOverlayAnimator.cs`, and `PanelManager.cs`.
- To change resources or timer values: start with `Drone Mission/Scripts/GlobalValues.cs`, `Main Game/Scripts/Config.cs`, and the countdown scripts.
- To change drone coding rules: start with `Drone Mission/Scripts/pseudocodeConsole.cs` and `Drone Mission/Scripts/Detector.cs`.
- To change procedural city generation: start with `Drone Mission/Scripts/PerlinGenerator.cs`, `GridSpawner.cs`, `BuildingGenerator.cs`, and `Generator.cs`.
- To change clue/result thresholds: start with `Main Game/AttachedScipts/PostTimerResultDisplay.cs`, `ProgressButton.cs`, and `SentenceTracker.cs`.
- To change scoring: start with `Main Game/AttachedScipts/ScoreCalculator.cs`, `ScoreShowcase.cs`, and `ResourceAssignment.cs`.

## Glossary

- ATLAS: The in-game AI/logic system referred to in dialogue.
- Dr. Voss: Dialogue speaker used by first meeting and decision tree scripts.
- Found: Tag assigned to scanned humans/robots after correct detection logic.
- Corporate loyalty: Global score axis stored as `GlobalValues.corporate_royalty`.
- Morality: Global score axis stored as `GlobalValues.morality`.
- Resources: Global economy value used by configuration, timers, and pseudocode compilation.
- Unit Test Results: In-game terminal view that reports whether the player's pseudocode satisfied required scan behaviours.


## Citations 
Royalty Free Sound Tracks
Low - poly 3D assets
Title screen stock image
Pixel-ator websites for all pixelated assets
Warhammer Map Stock Image.

