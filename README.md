# Mystery Room – Hidden Key & Locker Puzzle (Unity 3D)

A 3D first-person mystery room puzzle game built in **Unity 6 (6000.7.0f1, URP)** and **C#** for **Android** and **iOS**, featuring three handcrafted playable stages, touch/swipe mobile controls, an inventory & inspection system, custom 3D `.obj` assets, audio, and local + Firebase-ready save progression.

---

## Implemented Stages (Stages 1–3 Only)

### Stage 1 – Single Key Parlor (`Assets/Scenes/Stage1_Room.unity`)
- **Environment**: Warm oak & cream plaster parlor with a wooden table, glazed flower vase, armchair, floor lamp, framed painting, area rug, and a steel locker.
- **Hidden Key**: Brass Parlor Key (`key_stage1_vase`) hidden behind the flower vase on the table (must be discovered and manually collected).
- **Locker Puzzle**: Locker with **1 keyhole on its top section** (`top_keyhole`). Selecting and inserting the Brass Parlor Key plays the key insertion + door opening animation, saves completion, and unlocks Stage 2.

### Stage 2 – Password Vault (`Assets/Scenes/Stage2_Room.unity`)
- **Environment**: Moody slate-and-teal vault room with a dark study desk, ceramic coffee cup, clue note, blueprint frame, floor lamp, and a digital/mechanical password locker.
- **Clue & Display**: The locker visually displays `123_56`. A folded clue note next to the ceramic cup reveals the missing digit (`_ = 4`).
- **Locker Puzzle**: Interactive 0–9 numeric keypad modal. Incorrect entries show an error message and keep the locker closed. Manually entering `123456` unlocks and opens the locker, saves completion, and unlocks Stage 3.

### Stage 3 – Twin-Key Study (`Assets/Scenes/Stage3_Room.unity`)
- **Environment**: Mahogany & olive study featuring a wooden bookshelf with inspectable books, a rotating ceiling fan, step stool, study desk, floor lamp, and a twin-keyhole locker.
- **Hidden Keys & Strict Mapping**:
  - **Ceiling Fan Brass Key** (`key_stage3_fan`, found near the ceiling fan) → unlocks the **TOP keyhole** (`top_keyhole`).
  - **Bookshelf Silver Key** (`key_stage3_bookshelf`, found on the bookshelf) → unlocks the **BOTTOM keyhole** (`bottom_keyhole`).
- **Locker Puzzle**: Wrong key-to-keyhole pairings are rejected with feedback. The locker stays closed until **both** keyholes are unlocked with their respective keys, then opens and announces that all three currently available stages are completed.

---

## Controls (Android, iOS & Unity Editor)
- **Move**: Bottom-left virtual touch joystick (`MobileJoystick.cs`) or `WASD` / Arrow keys in Unity Editor.
- **Look Around**: Swipe/drag anywhere outside UI controls (`CameraController.cs` via Unity Input System `EnhancedTouch` + mouse drag fallback).
- **Interact / Inspect**: Aim the center reticle at any interactive object and tap the bottom-right **Interact** button (or press `E` in Editor).

---

## Project Architecture (`Assets/Scripts/MysteryRoom/`)
- `Core/Palette.cs` – Centralized color tokens for materials, lighting, and UI.
- `Core/GameManager.cs` – Game state machine (`MainMenu`, `StageSelect`, `Playing`, `Paused`, `Inspecting`, `Keypad`, `StageCompleted`) & scene transitions.
- `Core/StageConfig.cs` – Per-stage `ScriptableObject` (`Assets/Resources/StageConfigs/Stage1Config..Stage3Config.asset`).
- `Core/StageManager.cs` – Tracks stage progress, hints, completion timing, and unlocks.
- `Core/AudioManager.cs` – Mystery background music + SFX playback & saved volume controls.
- `Player/PlayerController.cs` – `CharacterController` movement with joystick + keyboard support.
- `Player/CameraController.cs` – Multi-touch look swipe + smooth camera zoom for Object Inspection.
- `Interaction/InteractiveObject.cs` & `InteractionManager.cs` – Raycasting, highlight feedback, and close-up inspection.
- `Inventory/InventoryManager.cs` – Key collection, selection state, icon/name display, and used-key tracking.
- `Puzzle/KeyItem.cs`, `KeyholeController.cs`, `PasswordLockController.cs`, `LockerController.cs`, `CeilingFanSpinner.cs`, `ClueObject.cs`.
- `Save/SaveManager.cs` & `Save/FirebaseSyncService.cs` – Local JSON + `PlayerPrefs` persistence with monotonic stage unlock protection and Firebase Auth + Firestore integration hook.
- `UI/UIManager.cs`, `UI/MobileJoystick.cs`, `UI/MenuCameraOrbit.cs`.
- `Editor/MysteryRoomSceneBuilder.cs` – Menu items under `MysteryRoom/` to rebuild materials, configs, UI, and scenes.

---

## Firebase Cloud Save & Auth Setup
The project uses local saving out of the box and includes `FirebaseSyncService.cs` ready for Firebase:
1. Create a project in the [Firebase Console](https://console.firebase.google.com/) with **Authentication** (Anonymous) and **Cloud Firestore**.
2. Register your Android (`google-services.json`) and/or iOS (`GoogleService-Info.plist`) app and place the config files in `Assets/`.
3. Import `FirebaseAuth.unitypackage` and `FirebaseFirestore.unitypackage` from the Firebase Unity SDK.
4. Add `FIREBASE_ENABLED` to **Project Settings → Player → Scripting Define Symbols** for Android/iOS.

---

## Building for Android & iOS
1. Open this project in **Unity 6000.7.0f1** (Unity Hub → `C:\Users\ADMIN\Desktop\locker game\My project`).
2. Ensure **Android Build Support** (OpenJDK + SDK/NDK) and/or **iOS Build Support** modules are installed in Unity Hub.
3. Open **File → Build Profiles**:
   - Confirm `MainMenu`, `Stage1_Room`, `Stage2_Room`, and `Stage3_Room` are in the Scene List.
   - Select **Android** (or **iOS** on macOS) and click **Switch Platform**.
   - Configure **Package Name** (e.g., `com.studio.mysteryroomlocker`) and **Minimum API Level** (Android 8.0 / API 26+ recommended).
4. Click **Build** (or **Build And Run** with a USB-connected device).
