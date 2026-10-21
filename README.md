# 2D Endless Runner Template

A beginner-friendly 2D Endless Runner template for Unity.

The template is designed to be easy to customize through the Unity Inspector without requiring changes to the core gameplay code.

\---

## 1\. Requirements

* Unity 6000.3.23f1
* Universal Render Pipeline (URP)
* Unity Input System

The project was developed and tested with the Unity version listed above.

\---

## 2\. Quick Start

### Run the Demo

1. Open the project in Unity.
2. Open the Demo scene:

   `Assets/Scenes/`
3. Adjusting `Game Manager` ( In `---Systems---` Obj)
4. Press **Play**.
5. Click **Start** to begin the game.

The Demo scene is already configured. No additional Inspector setup is required to run the included Demo.

\---

## 3\. Controls Gameplay

* **Space**/**LMB** — Jump 
* **ESC** — Pause / Resume

The Player uses Unity's Input System.

\---

## 4\. Project Structure

```text
Assets/
├── Ani/
│   ├── BackGround/
│   ├── Coins/
│   ├── Obstacle/
│   ├── Player/
│   └── UI/
│
├── Audio/
│   ├── Music/
│   └── SFX/
│
├── Fonts/
│
├── Prefabs/
│   ├── Coins/
│   ├── Environments/
│   ├── Obstacle/
│   ├── Pattern/
│   ├── Scene/
│   │   ├── Scene\_Menu
│   │   └── Scene\_Game
│   ├── Systems/
│   └── UI/
│
├── Scenes/
│   └── Demo
│
├── Scripts/
│   ├── Environment/
│   │   └── PatternPool/
│   ├── GamePlay/
│   ├── Scene/
│   ├── Systems/
│   └── UI/
│
└── Settings/
    └── Scenes/
```

### Folder Overview

|Folder|Purpose|
|-|-|
|`Ani/`|Artwork and animation assets|
|`Audio/`|Music and sound effects|
|`Fonts/`|Font assets|
|`Prefabs/`|Reusable game objects and systems|
|`Prefabs/Pattern/`|Gameplay pattern prefabs|
|`Prefabs/Scene/`|Scene controller prefabs|
|`Prefabs/UI/`|Reusable UI prefabs|
|`Scenes/`|Demo scene|
|`Scripts/`|Gameplay and system scripts|
|`Settings/`|Project settings assets|

\---

## 5\. Scene Setup

The project contains one Demo scene and two scene controller prefabs.

### Demo Scene

Located in:

`Assets/Scenes/`

The Demo scene is the starting point for testing the template.

### Scene\_Menu

Located in:

`Assets/Prefabs/Scene/`

`Scene\_Menu` controls the Menu scene functionality, including:

* Start
* Settings
* Exit

### Scene\_Game

Located in:

`Assets/Prefabs/Scene/`

`Scene\_Game` controls gameplay-related UI and scene functionality, including:

* Countdown
* Pause / Resume
* Game Over
* Restart
* Settings
* Return to Menu

The Demo scene is already configured to use these systems.

\---

## 6\. Player Customization

Player artwork is located in:

`Assets/Ani/Player/`

Player-related prefabs are located in:

`Assets/Prefabs/`

The included Player system supports:

* Movement
* Jumping
* Multi jump
* Jump sound

Gameplay values can be configured through the corresponding Inspector fields.

### Replace the Player Artwork

1. Import your new Player artwork.
2. Open the Player prefab.
3. Replace the existing sprites/animation assets.
4. Keep the required Player components and references.
5. Save the prefab.
6. Test the Demo.

The core Player gameplay code does not need to be modified for a normal artwork replacement.

\---

## 7\. Creating a New Pattern/ Obstacle

Located in:

`Assets/Prefabs/Pattern/`
`Assets/Prefabs/Obstacle/`

A Pattern is a reusable group of obstacles that is spawned by the Pattern system.

### Create a Pattern

1. Create new Prefab Variant from Pattern prefab.
2. Rename the new one.
3. Open it.
4. Add, remove, or rearrange obstacles.
5. Position obstacles.
6. Move End Point Obj and Start Point Obj.
7. Save the prefab.
8. Add the new Pattern prefab to the Pattern configuration in `GameManager`.

### Important

Keep the obstacles inside the Pattern hierarchy.

Obstacle positions should be configured relative to the Pattern root.

This allows the Pattern system to move and recycle the complete pattern as one unit.

\---

## 8\. Pattern Pool

The template uses object pooling for gameplay Patterns.

The Pattern Pool creates reusable Pattern instances instead of continuously creating and destroying Pattern objects during gameplay.

Pool-related scripts are located in:

`Assets/Scripts/Environment/PatternPool/`

The pool size and Pattern configuration can be adjusted through the appropriate Inspector settings.

\---

## 9\. Difficulty

Difficulty settings are configured through `GameManager`.

Available settings include:

### Start Speed

The initial obstacle movement speed.

### Maximum Speed

The maximum obstacle movement speed.

### Difficulty Time

The amount of gameplay time used to progress from the starting speed toward the maximum speed.

Adjust these values to control the overall difficulty curve.

\---

## 10\. Coins

Coin-related assets are located in:

`Assets/Ani/Coins/`

Coin prefabs are located in:

`Assets/Prefabs/Coins/`

The included system supports:

* Coin collection
* Coin value
* Collection sound
* Coin animation
* Score/high-score related UI

Coin configuration can be adjusted through the corresponding Coin/Game settings.

\---

## 11\. Background

Background artwork is located in:

`Assets/Ani/BackGround/`

The template includes a parallax background setup.

### Replace the Background

1. Prepare your background artwork.
2. Import the artwork into the project.
3. Replace the existing background sprites/layers.
4. Assign the required layers to the parallax system.
5. Adjust the layer speed values.
6. Test the result in the Demo scene.

The background system is designed so that different layers can use different movement speeds.

\---

## 12\. Audio

Audio assets are located in:

```text
Assets/Audio/
├── Music/
└── SFX/
```

The template supports:

* Background music
* Sound effects
* Master volume
* Music volume
* SFX volume
* Saved audio settings

### Replace Music or SFX

1. Import your audio file.
2. Select the corresponding settings/system object.
3. Replace the assigned `AudioClip`.
4. Save the relevant prefab or scene.
5. Test the Demo.

\---

## 13\. UI

UI artwork is located in:

`Assets/Ani/UI/`

UI prefabs are located in:

`Assets/Prefabs/UI/`

The included UI supports:

* Main Menu
* Settings
* Pause
* Resume
* Game Over
* Restart
* Return to Menu
* Countdown

The included UI is already configured for the Demo.

When replacing UI artwork, keep the existing UI hierarchy, components, and references unless you understand the corresponding system dependencies.

\---

## 14\. Settings

The template includes settings for audio and gameplay systems.

Settings are designed to be adjusted through the Inspector where possible.

PlayerPrefs is used for persistent settings such as saved audio values and high score data.

\---

## 15\. Input System

The template uses Unity's Input System.

The project contains separate input actions for gameplay and UI.

### Default Controls

```text
Gameplay
Space  -> Jump

UI
ESC    -> Pause / Resume
```

If you want to change the controls, edit the project's Input Actions asset and update the corresponding bindings.

\---

## 16\. Game Flow

The included Demo follows this flow:

```text
Demo Scene
    ↓
Main Menu
    ↓
Start
    ↓
Loading / Initialization
    ↓
Countdown
    ↓
Gameplay
    ↓
Pause / Resume
    ↓
Game Over
    ↓
Restart or Return to Menu
```

The gameplay input is disabled during appropriate loading, countdown, pause, and game-over states.

\---

## 17\. Customization Workflow

For a typical new project, the recommended workflow is:

### Change the Player

`Assets/Ani/Player/`

Replace the Player artwork and animations.

### Change the Background

`Assets/Ani/BackGround/`

Replace the background layers and adjust parallax speeds.

### Add Obstacles

`Assets/Prefabs/Obstacle/`

Create or modify obstacle prefabs.

### Create Patterns

`Assets/Prefabs/Pattern/`

Duplicate an existing Pattern and create a new obstacle arrangement.

### Change Difficulty

Configure the difficulty values through `GameManager`.

### Change Music / SFX

`Assets/Audio/Music/`

`Assets/Audio/SFX/`

Replace the assigned audio clips.

\---

## 18\. Third-Party Assets

Third-party assets and their corresponding licenses are documented in:

`Third-Party Notices.txt`

Please review the included notices before redistributing the project.

\---

## 19\. AI Content Disclosure

Background artwork was generated using ChatGPT and subsequently edited, refined, resized, and prepared for use as background/parallax artwork.

The Player sprites, UI buttons, and other original artwork were created manually using Aseprite and were not AI-generated.

The source code was written by the developer. ChatGPT was used as a development assistance tool for debugging and troubleshooting during development. Code was reviewed, modified, and integrated by the developer.

Additional AI/licensing information is documented in:

`AI-Content.md`

\---

## 20\. Support / Troubleshooting

### The Demo does not start correctly

Make sure you opened the included Demo scene from:

`Assets/Scenes/`

and that you are using the recommended Unity version.

### Patterns do not appear

Check that:

* Pattern prefabs are assigned to the Pattern configuration.
* The Pattern Pool is configured.
* The Demo scene contains the required gameplay systems.
* The Pattern prefabs contain their required child objects.

### Audio does not play

Check that:

* The required AudioClips are assigned.
* Audio volume settings are not set to zero.
* The required audio system references are configured.

### Player does not jump

Check that:

* The Player Input Actions are enabled.
* The Jump action has a valid binding.
* The Player has the required Rigidbody2D and gameplay components.

\---

## 21\. License

This template contains original artwork, code, and third-party assets.

Original project code and original artwork are provided as part of this template according to the license and terms under which this asset is distributed.

Third-party assets remain subject to their respective licenses.

See:

`Third-Party Notices.txt`

for third-party asset and license information.

