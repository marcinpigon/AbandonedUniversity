# Abandoned University: Next Puzzle Implementation Plan

This plan is designed to be highly atmospheric but **easy to code**, reusing your existing `IInteractable`, `ItemPickup.cs`, and `InventoryManager.cs` systems as much as possible.

## 1. The Library Encounter (Bait & Lock)

**Concept:** A high-tension panic sequence. The player enters the library looking for a specific clue hidden inside one of the books, but is aggressively hunted by a zombie. Reading takes time, so the player must bait the zombie out into the main hall, sprint back inside, and manually lock the heavy library doors from within.

- **The Goal:** Trap the zombie outside to safely read the books and find the **Lab Code** or a hollowed-out book containing the **Lab Key**.
- **The Setup:**
  - Create a functional, manually locking door for the Library using `IInteractable`.
  - Place several readable Book objects scattered on reading desks (using your `Books_03` prefabs).
  - Place your `EnemyZombie.cs` inside.
- **The Logic:**
  - Update your Door script so it has an "Inside Lock" interactable. If closed and locked, the zombie cannot open it.
  - Create a simple `ReadableBook.cs` script that brings up some UI text on screen when interacted with.
- **Why it's great:** It creates incredibly dynamic gameplay. Hearing the zombie banging on the locked door while you desperately read books looking for the clue is peak survival horror!

## 2. The Dead Scanner (Main Hall / Lab Entrance)

**Concept:** The Lab door needs the fuse from the Library to restore power.

- **The Goal:** Unlock the Lab.
- **The Setup:**
  - Place a Fusebox object on the wall next to the Lab door.
  - Create a simple script (`FuseboxInteract.cs`) using your `IInteractable` interface.
- **The Logic:**
  - When the player presses 'E', the script checks if `InventoryManager` contains the "Lab Power Fuse".
  - If _Yes_: Remove the fuse from inventory, play a "power up" sound, change the fusebox material to "green", and unlock the Lab Door.
  - If _No_: Show UI text: _"Missing Power Fuse."_
- **Why it's easy:** It's a basic "lock and key" script that is much simpler than the UI keypad we just built.

## 3. The Centrifuge Mix (Inside the Lab)

**Concept:** A classic Resident Evil "find the crests/gems" puzzle, re-themed for a biology lab. Uncovers the final truth about the player's father.

- **The Goal:** Open a containment chamber holding the final story reveal and the Exit Keycard.
- **The Setup:**
  - Hide two items in the Lab: **Red Chemical Specimen** and **Blue Chemical Specimen**.
  - Place a Centrifuge machine on a desk next to the locked containment chamber.
- **The Logic:**
  - Create a `CentrifugeInteract.cs` script.
  - When clicked, if the player has the Red or Blue Chemical, it asks to insert them.
  - Once an internal integer reaches `2` (both inserted), the script triggers an animation or just disables the chamber's glass collider and plays an unlock sound.
- **Why it's easy:** Avoids complex inventory combining logic. You just grab the items and interact with the machine twice.

---

### Implementation Order

1. **Level Design:** Build the Library bookshelf maze and place the Fuse pickup at the end.
2. **Scripting:** Write `FuseboxInteract.cs` and place it by the Lab door.
3. **Level Design:** Decorate the Lab and place the two chemical vials.
4. **Scripting:** Write `CentrifugeInteract.cs` to unlock the final reward.
