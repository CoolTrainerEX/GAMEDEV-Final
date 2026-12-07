# Technical Design Document: Space Rocks

## 1. Overview

**Space Rocks** is a first-person or ship-centered 3D arcade mining game built in Unity. The player flies through an asteroid field, avoids debris, fires lasers at space rocks, collects mining progress, and spends that progress on ship upgrades.

The objective is to reach the goal configured in `GameSettings`. Reaching the goal loads the win scene. If the player's health reaches zero, the game loads the lose scene.

- **Engine:** Unity 6000.6.9f1
- **Input:** Unity Input System
- **Rendering:** Universal Render Pipeline
- **UI:** Unity UI Toolkit
- **Primary gameplay scene:** `Assets/Scenes/Game.unity`

## 2. Game Flow

The game uses separate scenes for each major state:

1. **Menu:** The player starts or exits the game and adjusts music volume.
2. **Game:** The asteroid field, player ship, HUD, and pause menu are active.
3. **Pause:** Gameplay time is stopped while the player purchases upgrades or returns to the menu. Pause is an UI Toolkit overlay in the Game scene, not a separate scene.
4. **Win:** Loaded when total mining progress reaches the configured goal.
5. **Lose:** Loaded when the player's health reaches zero.

Scene transitions are implemented with `SceneManager.LoadScene` in the relevant menu, game, and result manager scripts.

## 3. Core Architecture

The project uses small, focused MonoBehaviours connected through direct component references and C# events. Configuration is separated from implementation through ScriptableObjects.

### 3.1 Singleton Game State

`GameManager` maintains the live session's progress and pause state.

- Exposes one shared `Instance`.
- Stores the player's mining progress.
- Defines the goal from `GameSettings`.
- Loads the Win scene when progress is greater than or equal to the goal.
- Spawns asteroids.
- Broadcasts pause changes through a `Pause` event.

Other scripts subscribe to this event so that time scale, cursor state, input action maps, and UI panels remain synchronized.

### 3.2 ScriptableObject Configuration

Game behavior and tuning values are stored in assets rather than hard-coded where practical:

- **`GameSettings`:** Goal, asteroid bounds, collision damage, asteroid population, asteroid speed and health ranges, loot multiplier, prefabs, and asteroid meshes.
- **`PlayerSettings`:** Throttle change rate, stabilizer multiplier, laser damage and speed, laser prefab, and laser lifetime.
- **`PlayerUpgrades`:** Upgrade levels, costs, and resulting values.
- **`UISettings`:** Button click sound.

The concrete assets are located in `Assets/Scriptable Objects/`.

### 3.3 Event-Based Communication

The game uses C# events for important state changes:

- `GameManager.Pause` informs input, cursor, UI, and gameplay systems when pause state changes.
- `Health.Died` separates death detection from scene behavior.
- `PlayerStats.LeveledUp` updates movement, health, and UI-dependent systems after an upgrade.

This keeps scene and UI transitions out of the low-level health and upgrade calculations.

## 4. Player Systems

### 4.1 Input

`PlayerInput` reads named actions from the Unity Input System action asset:

- **Move:** Supplies the vertical axis used to adjust throttle.
- **Stabilize:** Enables the velocity-cancellation stabilizer.
- **Attack:** Enables continuous laser fire.

`GameInput` manages the global Pause action and switches between Player and UI action maps. It also locks or unlocks the cursor based on pause state.

Input actions are disabled or enabled with Unity Input Action Maps instead of using separate pause checks in every gameplay script.

### 4.2 Movement

`PlayerMovement` combines throttle acceleration, stabilizer force, and joystick or camera steering.

- Throttle is stored as a normalized value between zero and one.
- W/S input changes throttle using `Time.deltaTime`.
- Forward force is applied with `Rigidbody.AddRelativeForce`.
- The stabilizer calculates `-linearVelocity`, clamps it to the handling upgrade limit, and applies it as a velocity change.
- A `ConfigurableJoint` is configured to provide handling-related camera or ship orientation damping.
- Handling upgrades update both the stabilizer multiplier and the joint Slerp drive spring/damping values.

The stabilizer uses an exponentially increasing or decreasing relation in the thruster visual effect, and the handling upgrade controls its maximum strength.

### 4.3 Thruster Effects

`Thruster` is a shared base class for engine and stabilizer particle/audio effects.

It dynamically adjusts:

- Particle start speed
- Particle emission rate
- Audio volume

`Engine` uses `PlayerMovement.Throttle` as the current thruster strength.

`Stabilizer` uses the magnitude of the current stabilizer vector. It also rotates the stabilizer effect to point opposite the ship's velocity cancellation direction.

### 4.4 Attack System

`PlayerAtk` controls weapon timing.

- Reads the current attack-rate level from `PlayerStats`.
- Uses a cooldown represented by an accumulated `time` value.
- Instantiates a laser prefab at the weapon spawn transform.
- Preserves the player's current velocity, then lets `Laser` add projectile speed in the laser's forward direction.

The attack cadence is calculated as `1 / attackRate`, ensuring the configured upgrade value directly determines shots per second.

### 4.5 Laser Projectiles

`Laser` is instantiated during each successful attack.

- Adds forward velocity to the player's inherited velocity.
- Automatically destroys itself after its configured lifetime.
- Uses trigger collision detection.
- Checks for a `Health` component on the target.
- Applies the configured attack damage.
- Is destroyed after a valid hit.

## 5. Health and Damage

### 5.1 Shared Health Component

`Health` provides a reusable health model for the player and asteroids.

- Stores maximum and current health.
- Exposes a `Died` event.
- Plays a damage sound when health remains positive.
- Computes collision damage from the collision impulse magnitude.
- Multiplies collision damage using `GameSettings.collisionDamageMultiplier`.
- Ignores objects on the Wall collision layer to prevent wall impact damage.

### 5.2 Player Death

`PlayerHealth` extends `Health`.

- Reads the HEALTH upgrade value from `PlayerStats`.
- Replaces maximum health and resets health when that upgrade changes.
- Subscribes to `Health.Died`.
- Loads the Lose scene when the player dies.

### 5.3 Asteroid Health and Destruction

Each asteroid has an independent `Health` component. On start, its random mesh and initial linear/angular velocities are selected.

When an asteroid dies:

1. An explosion prefab is instantiated.
2. Mining progress is increased by asteroid health multiplied by the loot multiplier.
3. A replacement asteroid is spawned.
4. The explosion is destroyed after its audio clip finishes.
5. The asteroid GameObject is destroyed.

The asteroid's configured maximum health also determines its visual scale and Rigidbody mass, making larger rocks tougher and more substantial.

## 6. Asteroid Spawning

`GameManager.SpawnRock` randomly creates asteroids inside a configured `Bounds`.

The spawn process:

1. Chooses random health from the minimum and maximum health values.
2. Chooses a random position inside the game bounds.
3. Gets the asteroid prefab's `SphereCollider`.
4. Repeatedly searches for a position until `Physics.CheckSphere` reports no overlap.
5. Instantiates the asteroid with random rotation.
6. Calls `Rock.SetHealth` during setup.

The overlap check accounts for both collider position and asteroid scale. `Rock.Start` then assigns a random mesh and random movement/rotation speeds.

## 7. Upgrade System

`PlayerUpgrades` defines the upgrade levels available to the player. The supported upgrades are:

- **THROTTLE:** Increases maximum forward acceleration.
- **HANDLING:** Increases steering/spring response and stabilizer power.
- **ATK_RATE:** Increases laser fire rate.
- **HEALTH:** Increases maximum health and resets current health.

Each upgrade level contains:

- A progress cost
- A value applied to gameplay

`PlayerStats` provides:

- The current level of every upgrade
- The maximum level
- The current value
- The next available upgrade

An upgrade is purchased only if a next level exists, the next cost is valid, and the player has enough progress. The purchase:

1. Deducts the upgrade cost from `GameManager.Progress`.
2. Increments the upgrade level.
3. Invokes `LeveledUp`.

Purchasing upgrades spends mining progress and can therefore prevent the player from immediately reaching the goal.

## 8. UI and Menus

Unity UI Toolkit is used with UXML layouts and USS styles.

### 8.1 Game HUD

`GameUIManager` updates:

- Throttle percentage
- Current and maximum health
- Mining progress
- Upgrade level, current value, next value, and next cost

It connects upgrade progress bars to purchase buttons. It also toggles the HUD and pause panel in response to `GameManager.Pause`.

### 8.2 Main Menu

`MenuManager` handles:

- Loading the Game scene
- Opening settings and exit confirmation modals
- Closing modal panels
- Quitting the application
- Converting the music slider to logarithmic decibel values for `AudioMixer`

### 8.3 Result Screens

`OverManager` is shared by win/lose-style screen layouts. It provides:

- Restarting the game
- Returning to the main menu
- Releasing and showing the cursor

### 8.4 Button Feedback

`ButtonClick` reload-safe callback registration attaches a UI click sound to every button in a panel.

The UI managers track a reload `version` before registering callback listeners. This prevents duplicate button handlers when UI Toolkit reloads or recreates elements.

## 9. Physics and Time Techniques

- **Fixed physics update:** Stabilization and thrust forces are applied in `FixedUpdate`.
- **Normalized throttle:** Player acceleration is controlled with a 0-1 throttle value.
- **Velocity-change force:** Stabilization applies `ForceMode.VelocityChange` for direct velocity cancellation.
- **Relative force:** Forward thrust is applied relative to ship orientation.
- **Impulse-based damage:** Collision damage uses Unity's collision impulse magnitude.
- **Overlap spawning:** `Physics.CheckSphere` prevents overlapping initial asteroid placements.
- **Paused time:** Pause sets `Time.timeScale` to zero or one.
- **Random transforms and meshes:** Asteroids use randomized rotation, velocity, angular velocity, and selected mesh assets.

## 10. Pause and Cursor Management

When the game is paused:

1. `GameManager.TogglePause` toggles the pause state.
2. `Time.timeScale` is set to zero.
3. Player input is disabled and UI input is enabled.
4. The cursor becomes visible and unlocked.
5. The HUD is hidden and the pause panel is displayed.

When gameplay resumes:

- Time scale returns to one.
- Player input is enabled.
- UI input is disabled.
- The cursor is hidden and locked.
- The pause panel is hidden.

## 11. Scene and Asset Summary

| Asset or location | Purpose |
| --- | --- |
| `Assets/Scenes/Menu.unity` | Main menu |
| `Assets/Scenes/Game.unity` | Core gameplay |
| `Assets/Scenes/Win.unity` | Victory screen |
| `Assets/Scenes/Lose.unity` | Defeat screen |
| `Assets/Scripts/` | Gameplay, UI, health, upgrade, and input scripts |
| `Assets/UI Toolkit/` | UXML and USS interface layouts |
| `Assets/Scriptable Objects/` | Tunable game, player, upgrade, and UI configuration |
| `Assets/Prefabs/Rock.prefab` | Asteroid prefab |
| `Assets/Prefabs/Laser.prefab` | Projectile prefab |
| `Assets/Prefabs/BigExplosion.prefab` | Asteroid destruction effect |

## 12. Script Reference

| Script | Responsibility |
| --- | --- |
| `GameManager` | Global state, progress, pause state, asteroid population, scene goal |
| `GameInput` | Pause action and Player/UI action map switching |
| `PlayerInput` | Reads movement, stabilizer, and attack actions |
| `PlayerMovement` | Throttle, stabilizing force, handling upgrades |
| `PlayerAtk` | Laser cooldown and firing |
| `PlayerStats` | Upgrade levels, values, costs, and purchases |
| `PlayerUpgrades` | Upgrade definitions and scriptable upgrade data |
| `PlayerHealth` | Player health upgrade and death behavior |
| `Health` | Shared health, damage, and death event |
| `Rock` | Asteroid visuals, movement, loot, and destruction |
| `Laser` | Projectile movement, damage, lifetime |
| `Thruster` | Shared particle and audio thruster controls |
| `Engine` | Engine effect strength from throttle |
| `Stabilizer` | Stabilizer effect strength and direction |
| `GameSettings` | Asteroid and game configuration |
| `PlayerSettings` | Player and weapon tuning |
| `UISettings` | UI audio configuration |
| `GameUIManager` | HUD and gameplay pause interface |
| `MenuManager` | Main menu, settings, and exit behavior |
| `OverManager` | Win/lose screen actions |
| `ButtonClick` | Shared button click audio |
