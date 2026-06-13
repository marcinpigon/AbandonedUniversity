# Abandoned University - Project Architecture

## Core Concept

A Resident Evil-style survival horror game set in an abandoned university. The game features a "True First Person" perspective, realistic flashlight physics, an RE2 Remake-style grid inventory, and physical interactions.

## Player Hierarchy & Setup

The player is constructed using a "Capsule Parent -> Visual Child" architecture to cleanly separate physics from animation.

- 🎮 **Player (Parent Object)**
  - **Components:**
    - `Transform` (Scale is exactly 1, 1, 1 to prevent physics bugs).
    - `CharacterController` (Height ~2, represents the physical collision bounds).
    - `PlayerMovement.cs` (Handles horizontal WASD movement and vertical gravity in a single `Move()` pass. Speed is tuned for horror pacing: `2.5f`).
  - _Note: The Mesh Renderer is removed so the physics capsule itself is invisible._
  - 🎥 **Main Camera (Child of Player)**
    - **Components:**
      - `Camera`
      - `MouseLook.cs` (Handles vertical looking and rotating the parent Player body. Features separate `mouseSensitivityX` and `mouseSensitivityY` to balance horizontal vs vertical look speed. Uses `lookSmoothness` to add drag/inertia to mouse inputs, making the player character feel physically heavier while turning. **Updated with `maxTurnSpeed`** clamping to prevent unrealistic camera flicking and ensure a consistent, slow turning maximum speed).
      - `FirstPersonHeadHider.cs` (Shrinks the `headBone` locally scale to 0 so the camera doesn't clip inside the 3D model's skull).
      - `PlayerInteract.cs` (Casts a ray forward to detect `IInteractable` objects).
    - 🔦 **Flashlight (Child of Camera)**
      - **Components:**
        - `FlashlightController.cs` (Adds Sway/lagging rotation and Figure-8 Bob positional movement).
        - `Light` (Dual-beam setup with Spill and Hotspot). Uses a Culling Mask that ignores the `PlayerBody` layer to prevent the First-Person model from casting shadows onto walls.
  - 🧍 **Character_Model (Child of Player)**
    - **Components:**
      - `Animator` (Mixamo Humanoid Rig. Uses a `Speed` float parameter to transition from Idle -> Walk. Root motion baking enabled/synced).
      - `PlayerAnimator.cs` (Reads `CharacterController.velocity` from the parent and passes it to the Animator's `Speed` parameter. Uses `accelerationSpeed` and `decelerationSpeed` to blend between walk and idle, balanced with Unity's Animator Transition Durations, to prevent both 'walking in place' and 'instant snapping' visual bugs).
      - `FootstepManager.cs` (Listens for `StepEvent()` Animation Events baked into the walking animation to play randomized footstep audio).
    - _Note: Skinned Mesh Renderers are placed on the `PlayerBody` layer._

## Systems & Mechanics

### Interaction & UI (`UIManager`)

- **Interaction:** Uses the `IInteractable` interface (e.g., used for physical Door hinges). Raycasts check for objects with this interface.
- **UI Canvas:**
  - Uses `TextMeshPro` for Interaction Prompts ("Press E to Open").
  - Dynamic Crosshair that only fades in/appears when aiming a weapon or looking at an interactable object.

### Inventory System (`InventoryManager`, `InventoryUI`)

- **Design:** RE2 Remake style UI utilizing `Grid Layout Group`.
- **Data Structure:** Data-driven using `ScriptableObject` assets:
  - `ItemData.asset` (Base class for all items).
  - `WeaponData.asset` (Inherits from ItemData, adds weapon-specific stats like damage and ammo).
- **Functionality:**
  - 8-slot maximum array.
  - Opening the inventory pauses the game (`Time.timeScale = 0`) and locks `PlayerMovement`.
  - Clicking an item in the slot triggers the `EquipmentManager` to physically spawn/equip the item in the player's hand (e.g., Handgun).
