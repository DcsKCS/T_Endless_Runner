# 2D Endless Runner Template

A beginner-friendly, fully customizable 2D Endless Runner template for Unity.

The template is designed to be modular and easy to configure via the Unity Inspector without requiring changes to the core gameplay code.

---

## 1. Requirements

* **Unity Version**: Unity 6 (`6000.3.23f1` or newer)
* **Render Pipeline**: Universal Render Pipeline (URP)
* **Input**: Unity Input System (`com.unity.inputsystem`)
* **Text**: TextMesh Pro (`com.unity.textmeshpro`)

---

## 2. Quick Start

### Running the Demo

1. Open the project in Unity.
2. Open the Demo scene:
   `Assets/Scenes/Demo.unity`
3. Press **Play** in the Unity Editor.
4. Click **Start** on the Main Menu to begin gameplay.

> [!NOTE]
> The Demo scene is fully pre-configured. No additional setup is required to run and test the included Demo.

---

## 3. Gameplay Controls

* **Space** / **Left Mouse Button (LMB)** — Jump / Multi-jump
* **ESC** — Pause / Resume

Controls are managed using Unity's new Input System via `Assets/Settings/PlayerInput.inputactions`.

---

## 4. Project Structure

```text
Assets/
├── Ani/
│   ├── BackGround/        # Background artwork and parallax layers
│   ├── Coins/             # Coin sprite animations
│   ├── Obstacle/          # Obstacle sprites
│   ├── Player/            # Player character sprite animations
│   └── UI/                # UI icons, buttons, and frames
│
├── Audio/
│   ├── Music/             # Background music tracks (.mp3)
│   └── SFX/               # Sound effects (.wav, .mp3)
│
├── Fonts/                 # Font assets and TextMesh Pro font assets
│
├── Prefabs/
│   ├── Coins/             # Coin prefabs
│   ├── Environments/      # Parallax background and PatternPool prefabs
│   ├── Obstacle/          # Individual obstacle prefabs
│   ├── Pattern/           # Composite pattern prefabs (obstacle groupings)
│   ├── Scene/             # Scene controller prefabs (Scene_Menu, Scene_Game)
│   ├── Systems/           # System prefabs (Audio manager, etc.)
│   ├── UI/                # Reusable UI prefabs (Settings popup, etc.)
│   └── Player.prefab      # Player character prefab
│
├── Scenes/
│   └── Demo.unity         # Main gameplay and demo scene
│
├── Scripts/
│   ├── Environment/       # Parallax background and pattern pooling scripts
│   ├── GamePlay/          # Player controller, coin collection, and coin data
│   ├── Scene/             # Scene UI controllers (Scene_Menu, Scene_Game)
│   ├── Systems/           # Core managers (GameManager, Audio, Coins, Difficulty)
│   └── UI/                # Settings UI, loading animations
│
└── Settings/              # URP assets, audio mixer, input actions
```

> [!TIP]
> In your project's folder hierarchy, the environment scripts may be located under `Assets/Scripts/Enviironment/`. Both refer to the environment and pooling logic.

---

## 5. Architecture & Scene Setup

The template uses a clean **Single-Scene Architecture**:

* **Demo Scene** (`Assets/Scenes/Demo.unity`): Houses the persistent systems, camera, and environment.
* Instead of loading separate scene files via `SceneManager.LoadScene`, the `LoadManager` component switches between two pre-configured Prefabs instantiated under the scene root:
  * **Scene_Menu** (`Assets/Prefabs/Scene/Scene_Menu.prefab`): Controls the Start Menu, Settings modal, and Quit action.
  * **Scene_Game** (`Assets/Prefabs/Scene/Scene_Game.prefab`): Controls the in-game HUD, countdown timer, pause modal, game over sequence, and score displays.

---

## 6. Player Customization

### How the Player Works
The game uses an auto-scrolling runner design:
* The Player stays in place horizontally while the background and obstacle patterns scroll to the left.
* The Player controller handles **Jumping**, **Multi-jump** (e.g., Double Jump), landing detection, and animation states.

### Where to Configure Settings

| What to configure | Location | Component / Asset |
|---|---|---|
| **Gameplay stats** (Jump Force, Max Jumps, Jump SFX) | `Demo.unity` -> GameObject `--Systems--` | `GameManager` (under `Player` header) |
| **Ground detection** (Layer mask, Check radius) | `Assets/Prefabs/Player.prefab` | `PlayerController` |
| **Visuals & Animations** | `Assets/Prefabs/Player.prefab` | `SpriteRenderer`, `Animator` |
| **Physics & Hitbox** | `Assets/Prefabs/Player.prefab` | `Rigidbody2D`, `CircleCollider2D` |

### Replacing the Player Artwork
1. Import your new sprites or sprite sheets into `Assets/Ani/Player/`.
2. Open `Assets/Prefabs/Player.prefab`.
3. Replace the assigned sprite on the `SpriteRenderer`.
4. Update or replace the animations in the Animator Controller (`Assets/Ani/Player/Player/`). Ensure parameter triggers (`Jump`, `Landed`) are preserved.
5. Save the prefab.

---

## 7. Creating Obstacles & Patterns

The spawning system uses **Patterns** (pre-arranged groups of obstacles and coins) spawned sequentially by the `PatternPool`.

### Creating a New Obstacle Prefab
1. Create a 2D GameObject with your sprite (`Assets/Ani/Obstacle/`).
2. Add a `Collider2D` (e.g. `BoxCollider2D` or `CircleCollider2D`).
3. **CRITICAL**: Set the GameObject's Tag to **`Obstacle`**. The Player's collision detection checks `collision.gameObject.CompareTag("Obstacle")` to trigger Game Over.
4. Save the object as a prefab in `Assets/Prefabs/Obstacle/`.

### Creating a New Pattern
1. In `Assets/Prefabs/Pattern/`, right-click `Pattern.prefab` and select **Create > Prefab Variant**.
2. Rename the new variant (e.g. `Pattern_003`).
3. Open the new Pattern variant:
   * Add, remove, or reposition obstacle and coin prefabs inside the hierarchy.
   * Adjust **`StartPointOBJ`** to mark where the pattern begins.
   * Adjust **`EndPointOBJ`** to mark where the pattern ends.
4. Save the prefab variant.
5. Open `Assets/Scenes/Demo.unity`, select `--Systems--`, and add your new Pattern prefab to the **`Pattern Prefabs`** list in the `GameManager` component.

---

## 8. Pattern Pool & Spawning System

The template utilizes an object pooling system to ensure zero runtime garbage collection and smooth gameplay.

Configure pool parameters on **`GameManager`** (`--Systems--` in the Demo scene):

* **Pattern Prefabs**: Array of all pattern prefabs that can be randomly chosen.
* **Pool Size Per Type**: Number of instances pre-warmed for each pattern type.
* **First Spawn X**: The X position where the first pattern appears when starting the game.
* **Spawn Trigger X**: The X threshold that triggers spawning the next pattern.
* **Pattern Gap**: Horizontal gap distance between consecutive patterns.
* **End Point X**: The X threshold where passed patterns are deactivated and recycled back to the pool.

---

## 9. Difficulty Progression

Game difficulty smoothly scales up obstacle movement speed over time via `DifficultyManager`:

* **Start Speed**: Initial movement speed of patterns and obstacles.
* **Max Speed**: Maximum speed the game will reach.
* **Difficulty Time**: Duration (in seconds) it takes to ramp from Start Speed to Max Speed.

Adjust these values on the **`GameManager`** component in the Demo scene.

---

## 10. Coins & High Score System

Coins are collected during runs to accumulate score and compete for a high score:

* **Coin Prefabs**: Located in `Assets/Prefabs/Coins/`.
* **Coin Data (ScriptableObject)**: Located in `Assets/Scripts/GamePlay/Coin_001.asset`.
  * `Value`: Points awarded when collected.
  * `Animator`: Coin spinning/idle animation controller.
  * `Collect SFX`: Audio played upon collection.
* **High Score**: Automatically saved and loaded from `PlayerPrefs` under the key `"HighScore"`.

### Creating a New Coin Type
1. Right-click in the Project window and select **Create > Game > Coin Data**.
2. Assign the coin value, animator controller, and collection SFX.
3. Create a Prefab Variant of `Coin.prefab`, assign your new `CoinData` asset, and place it in your patterns.

---

## 11. Parallax Background

The infinite parallax background scrolls multiple layers at different speeds:

* **Artwork**: `Assets/Ani/BackGround/`.
* **Prefab**: `Assets/Prefabs/Environments/BackGround.prefab`.
* **Script**: `ParallaxBackground.cs`.

### Customizing Background Layers
1. Open `Assets/Prefabs/Environments/BackGround.prefab`.
2. In the `ParallaxBackground` component, configure the `Layers` list:
   * **Sprite**: Assign the layer Transform.
   * **Speed**: Set the horizontal scrolling speed (distant layers should have lower speeds, foreground layers higher speeds).

---

## 12. Audio System

Audio is managed by `AudioManager.cs` via Unity's `AudioMixer` (`Assets/Settings/Setting.mixer`):

* **Background Music (BGM)**:
  * Playlist configured in `GameManager` (`Bgm Playlist`).
  * Supports two playback modes: **Sequential** or **Random**.
* **Sound Effects (SFX)**:
  * Jump SFX (configured on `GameManager`).
  * Coin Pickup SFX (configured on `CoinData`).
  * Game Over SFX (configured on `GameManager`).
* **Volume Controls**: Master, Music, and SFX volume sliders in the Settings panel save automatically to `PlayerPrefs`.

---

## 13. UI System

The UI is built with TextMesh Pro and Unity UI:

* **Main Menu** (`Scene_Menu.prefab`): Start game, open Settings, quit.
* **Gameplay HUD & Panels** (`Scene_Game.prefab`):
  * Countdown timer (3-second start countdown)
  * Live coin counter and high-score display
  * Pause / Resume modal
  * Game Over screen with smooth pop-in animation, restart button, and return-to-menu button
* **Settings Modal** (`Assets/Prefabs/UI/Setting.prefab`): Accessible from both the Main Menu and Pause Menu.

---

## 14. Persistent Settings (PlayerPrefs)

The template saves configuration persistently between sessions using `PlayerPrefs`:

| Key | Type | Description |
|---|---|---|
| `MasterVolume` | `float` | Master volume level (0.0001 to 1.0) |
| `BGMVolume` | `float` | Background music volume level (0.0001 to 1.0) |
| `SFXVolume` | `float` | Sound effects volume level (0.0001 to 1.0) |
| `HighScore` | `int` | Player's all-time highest coin score |

---

## 15. Input Configuration

The template uses Unity's new Input System (`Assets/Settings/PlayerInput.inputactions`).

### Default Action Bindings

* **Player Map**:
  * `Jump`: `<Keyboard>/space`, `<Mouse>/leftButton`
* **UI Map**:
  * `ESC`: `<Keyboard>/escape` (Toggles Pause / Resume)

To add gamepad or mobile touch bindings, open `PlayerInput.inputactions` in the Unity Editor and add bindings to the `Player/Jump` action.

---

## 16. Game Flow Architecture

```text
               Demo Scene (Assets/Scenes/Demo.unity)
                               │
                      LoadManager Starts
                               │
                               ▼
               Main Menu (Scene_Menu.prefab)
                               │ [Click Start]
                               ▼
                        Loading Screen
                               │ (Initializes Pattern Pool & resets state)
                               ▼
                   Game Scene (Scene_Game.prefab)
                               │
                        3-Second Countdown
                               │
                               ▼
                           Gameplay
                   (Player Jumps, Patterns Spawn)
                     │                      │
           [Press ESC / Pause]       [Hit Obstacle]
                     │                      │
                     ▼                      ▼
                Pause Menu              Game Over
              (Resume / Home)        (Restart / Home)
```

---

## 17. Customization Workflow Checklist

When reskinning or creating a brand new runner game from this template:

1. [ ] **Player Visuals**: Replace sprites in `Assets/Ani/Player/` and update `Assets/Prefabs/Player.prefab`.
2. [ ] **Player Physics & Jumps**: Adjust `Jump Force` and `Max Jump Count` on `GameManager` (`--Systems--` in Demo scene).
3. [ ] **Background Art**: Replace layers in `Assets/Prefabs/Environments/BackGround.prefab`.
4. [ ] **Obstacles**: Create obstacle prefabs in `Assets/Prefabs/Obstacle/` and ensure the tag is set to `"Obstacle"`.
5. [ ] **Patterns**: Create pattern variants in `Assets/Prefabs/Pattern/` and register them in `GameManager`.
6. [ ] **Coins**: Customize `CoinData` ScriptableObjects for custom score values and sounds.
7. [ ] **Difficulty Curve**: Tune `Start Speed`, `Max Speed`, and `Difficulty Time` on `GameManager`.
8. [ ] **Audio & Music**: Assign your tracks to the `Bgm Playlist` and SFX fields in `GameManager`.

---

## 18. Third-Party Notices

All third-party assets (audio, fonts) and their respective licenses are documented in:

* `Third-Party Notices.txt`

---

## 19. AI Content Disclosure

Information regarding AI assistance and generated assets is documented in:

* `AI-Content.md`

---

## 20. Troubleshooting & FAQ

### The game does not start or screen is blank
* Ensure you opened `Assets/Scenes/Demo.unity`.
* Check that the `LoadManager` component in the scene has references to `Scene_Menu.prefab`, `Scene_Game.prefab`, and `Loading`.

### Player does not die when hitting an obstacle
* Verify that your obstacle has a `Collider2D` component (with `Is Trigger` unchecked).
* Ensure the obstacle GameObject has its Tag set to **`Obstacle`**.

### Player does not jump
* Ensure the Jump key is pressed (`Space` or `Left Mouse Button`).
* Check that `Ground Check` on `Player.prefab` is pointing to the ground detection transform and that `Ground Layer` matches your ground collision layer.
* Check that `Jump Force` in `GameManager` is set to a value greater than 0.

### Patterns do not spawn
* Verify that `Pattern Prefabs` in `GameManager` contains at least one assigned prefab and no empty elements.
* Check that each Pattern prefab contains `StartPointOBJ` and `EndPointOBJ` child objects.

---

## 21. License

This project template is distributed under the terms of the project repository license. Third-party assets remain subject to their respective licenses as detailed in `Third-Party Notices.txt`.
