# TomatoCatcher (2D Arcade Game in Unity)

## About The Project
A fast-paced 2D arcade catcher game built from scratch in Unity 6 and C#. Set in a stylized kitchen environment, players control a frying basket to catch falling tomatoes for points while avoiding bombs.

The game features bounded procedural spawning, tag-based collision scoring with real-time UI updates, and automated object lifecycle cleanup packaged inside modular C# scripts.

## Core Gameplay Mechanics
1. **Player Basket Movement:** Responsive horizontal movement bounded by left and right screen walls (`LeftWall` / `RightWall`) to keep the frying basket within the kitchen play area.
2. **Bounded Procedural Spawning (`ItemSpawn.cs`):** Uses `InvokeRepeating` (`startDelay` and `repeatRate`) to periodically select a random prefab from a `GameObject[] items` array (tomatoes or bombs) and instantiate it at a randomized X-coordinate between the `Spawner` and `RightSide` boundary markers.
3. **Tag-Based Scoring & UI System (`ItemChecker.cs`):** Uses `OnTriggerEnter2D` to inspect colliding object tags—awarding **+10 points** (`score + 10`) for catching `"Good"` tomatoes, deducting **-10 points** (`score - 10`) for hitting `"Bad"` bombs, and dynamically updating the on-screen `UnityEngine.UI.Text` score counter.
4. **Automated Memory Cleanup (`timeDestroyer.cs`):** Automatically destroys missed or expired objects after a set duration to maintain smooth frame rates and prevent memory leaks.

## Gameplay Demonstration (Screen Recording)



https://github.com/user-attachments/assets/221bdbeb-e66f-466a-a630-44f82e4dcff0



## Gameplay Walkthrough & Screenshots

### 1. Unity Editor & Scene Setup (Pre-Play State)

<img width="1917" height="1078" alt="Screenshot 2026-12-21 144906" src="https://github.com/user-attachments/assets/dc4f1a15-4ea4-4887-b4db-b2b1154a9539" />


### 2. Reward Mechanic: Catching a Tomato (+10 Points)

<img width="1916" height="1076" alt="Screenshot 2026-12-21 145326" src="https://github.com/user-attachments/assets/d5885a5d-53b3-4ff7-9336-738264b93785" />


### 3. Hazard Mechanic: Catching a Bomb (-10 Points)

<img width="1917" height="1078" alt="Screenshot 2026-12-21 145812" src="https://github.com/user-attachments/assets/ef8305d2-fe83-4ab8-8e0b-d1528da1b718" />


## Built With
* C#
* Unity 6 (2D Core / Universal Render Pipeline)
* Unity UI (`UnityEngine.UI`) & Input System
* Visual Studio

## Technical Highlights
* **Bounded Randomization:** Calculates spawn positions dynamically using `Random.Range(Spawner.x, RightSide.x)` so spawned items stay aligned with the playable kitchen area across scene layouts.
* **Tag-Driven Collision Logic:** Uses Unity's Tag system (`"Good"` vs. `"Bad"`) inside `OnTriggerEnter2D` to cleanly separate reward and penalty logic without hardcoding prefab names.
* **Real-Time UI Binding:** Connects the `ItemChecker` script directly to a Canvas `Text` component (`ScoreObject`) with null-safe checks (`scoreText != null`) to update the player's score immediately upon collision.
* **Automated Object Lifecycle Management:** Combines instant destruction on catch (`Destroy(other.gameObject)`) with time-based cleanup (`timeDestroyer.cs`) for missed items.

