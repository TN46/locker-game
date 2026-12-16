# Mystery Room – Hidden Key & Locker Puzzle (Unity 3D)

A 3D first-person mystery room puzzle game built in **Unity 6 (6000.7.0f1, URP)** and **C#** for **Android** and **iOS**, featuring ten handcrafted playable stages, touch/swipe mobile controls, an inventory & inspection system, custom 3D `.obj` assets, audio, and local + Firebase-ready save progression.

---

## Implemented Stages (Stages 1–10)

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
- **Locker Puzzle**: Wrong key-to-keyhole pairings are rejected with feedback. The locker stays closed until **both** keyholes are unlocked with their respective keys, then opens and unlocks Stage 4.

### Stage 4 – Hidden Key / Flower Vase Chamber (`Assets/Scenes/Stage4_Room.unity`)
- **Environment**: Walnut & sandstone chamber featuring a wooden table, a movable ceramic flower vase, cushioned chair, small wall painting, bookshelf, books, teacup, floor lamp, and a locked single-keyhole locker.
- **Hidden Key Mechanism**: One Golden Key (`key_stage4_vase`) is hidden directly **underneath** the flower vase (`MovableVase.cs`) — invisible and uncollectible until the player moves/lifts the vase.
- **Collection & Unlock**: Moving the vase reveals the Golden Key; picking it up triggers `"Golden Key Collected"`. Selecting and inserting it into the locker keyhole opens the locker, saves completion, and unlocks Stage 5.

### Stage 5 – Clock Secret Study (`Assets/Scenes/Stage5_Room.unity`)
- **Environment**: Warm oak & teal study featuring a large wall clock (`WallClockController.cs`), wooden table, chair, bookshelf, and a 4-digit digital password locker.
- **Clock Clue**: Inspecting the wall clock zooms in to clearly show **08:35** (not displayed anywhere on the locker).
- **Locker Puzzle**: Manually entering `0835` opens the locker and unlocks Stage 6; wrong codes show `"Incorrect Password. Try Again."`.

### Stage 6 – Turn The Fan (`Assets/Scenes/Stage6_Room.unity`)
- **Environment**: Ceiling fan starting **OFF** (`CeilingFanSpinner.cs`), wall-mounted fan switch (`FanSwitchController.cs`), wooden table below, chairs, painting, and a single-keyhole locker.
- **Hidden Key Drop**: Turning ON the wall switch spins up the fan and drops a Golden Key (`DroppingKeyController.cs`, `key_stage6_fan`) once onto the wooden table. Manually collecting and inserting the key opens the locker and unlocks Stage 7.

### Stage 7 – Book Order Library (`Assets/Scenes/Stage7_Room.unity`)
- **Environment**: Large wooden bookshelf holding four numbered colorful books (`NumberedBook.cs`: **Red = 4**, **Blue = 7**, **Green = 2**, **Yellow = 9**), wooden table with an interactive clue paper, and a 4-digit digital locker.
- **Puzzle & Unlock**: The clue note instructs `"Yellow → Red → Green → Blue"` (`9247`). Wrong codes display `"Wrong Password. Try Again."`; `9247` opens the locker and unlocks Stage 8.

### Stage 8 – Mirror Password Room (`Assets/Scenes/Stage8_Room.unity`)
- **Environment**: Large wall mirror (`WallMirrorController.cs`) displaying the mirrored sequence **`1385`** beside a reflection hint plaque, wooden table, chair, and a 4-digit digital locker.
- **Puzzle & Unlock**: Reversing the mirrored sequence gives **`5831`**. Incorrect codes display `"Incorrect Password. Try Again."`; `5831` opens the locker and unlocks Stage 9.

### Stage 9 – Wire Connection Lab (`Assets/Scenes/Stage9_Room.unity`)
- **Environment**: Workbench with a 3-terminal wire box (`WirePuzzleController.cs` — Green, Red, Blue wires), battery LED indicator, clue paper, and an electronic digital locker.
- **Two-Step Puzzle**: The locker keypad stays disabled until the wires are connected in exact order **1. Green → 2. Red → 3. Blue** (`"POWER ACTIVATED!"`). Wrong sequences show `"Wrong Connection! Try Again."` with Reset. Activating power unlocks the keypad and reveals the clue `2468`; entering `2468` opens the locker and unlocks Stage 10.

### Stage 10 – Frozen Key Chamber (`Assets/Scenes/Stage10_Room.unity`)
- **Environment**: Cold cyan-lit chamber containing a translucent ice block (`IceBlockController.cs`) with a Golden Key trapped visibly inside, an unlit candle (`CandleController.cs`), a collectible matchbox (`item_stage10_matchbox`), wooden table, chairs, and the Stage 10 Locker revealing a Trophy and 50 Gold Coins.
- **Puzzle Sequence**: Collect the matchbox → light the candle → carry it near the ice block to melt it → collect the freed Golden Key (`key_stage10_final`) → unlock the locker and unlock Stage 11.

### Stages 11–20
- **Stage 11 – Secret Bookshelf (`Stage11_Room.unity`)**: Arrange 5 numbered colored books (`Blue → Yellow → Red → Purple → Green`) to slide the antique bookshelf sideways and unlock the hidden compartment key (`Stage11BookshelfController.cs`).
- **Stage 12 – Shadow & Light (`Stage12_Room.unity`)**: Collect and toggle ON the Flashlight, align 3 objects against the reference wall silhouettes to reveal `4826` (`Stage12ShadowController.cs`), and unlock the keypad locker.
- **Stage 13 – Water Pipe Utility (`Stage13_Room.unity`)**: Open all 4 pipe valves (`Stage13Valve.cs`) to fill the transparent tank and reveal the Golden Pipe Key (`Stage13PipePuzzleController.cs`).
- **Stage 14 – Laser Mirror Lab (`Stage14_Room.unity`)**: Activate the laser emitter and rotate 4 mirrors using real `Physics.Raycast` + `Vector3.Reflect` bouncing (`Stage14LaserController.cs`) to hit the receiver and unlock the electronic locker.
- **Stage 15 – Chess Puzzle Room (`Stage15_Room.unity`)**: Move the White Knight to `F6`, Rook to `A4`, and Bishop to `C5` (`Stage15ChessController.cs`) to open the secret drawer.
- **Stage 16 – Music Sequence Room (`Stage16_Room.unity`)**: Play `C → E → G → C` on the interactive 7-key piano (`Stage16PianoController.cs`) to open the secret drawer.
- **Stage 17 – Weight Balance Room (`Stage17_Room.unity`)**: Place Iron (`2kg`) + Metal Ball (`5kg`) on Left and Wood (`3kg`) + Stone (`4kg`) on Right (`Stage17BalanceController.cs`) so both sides balance at `7 kg`.
- **Stage 18 – Magnetic Maze (`Stage18_Room.unity`)**: Drive the steel ball manually through the glass maze avoiding hazards to the finish goal (`Stage18MagneticMazeController.cs`).
- **Stage 19 – Ancient Symbol Temple (`Stage19_Room.unity`)**: Rotate the 3 carved stone wheels to `Moon`, `Sun`, and `Eye` (`Stage19TempleController.cs`) to slide open the stone door into the secret locker room.
- **Stage 20 – Security Room Finale (`Stage20_Room.unity`)**: Inspect all 4 CCTV camera feeds (`4, 7, 2, 9`), enter `4729` on the control panel (`Stage20SecurityController.cs`) to open the security door, unlock the Final Reward Locker, and trigger the **20-Stage Final Victory Screen** (`"CONGRATULATIONS! You Have Completed All 20 Stages!"`, 20 stage badges, Master 20 Badge, Total Coins, confetti & victory music).

---

## Controls (Android, iOS & Unity Editor)
- **Move**: Bottom-left virtual touch joystick (`MobileJoystick.cs`) or `WASD` / Arrow keys in Unity Editor.
- **Look Around**: Swipe/drag anywhere outside UI controls (`CameraController.cs` via Unity Input System `EnhancedTouch` + mouse drag fallback).
- **Interact / Inspect**: Aim the center reticle at any interactive object and tap the bottom-right **Interact** button (or press `E` in Editor).

---

## Project Architecture (`Assets/Scripts/MysteryRoom/`)
- `Core/Palette.cs` – Centralized color tokens for materials, lighting, and UI.
- `Core/GameManager.cs` – Game state machine (`MainMenu`, `StageSelect`, `Playing`, `Paused`, `Inspecting`, `Keypad`, `WirePuzzle`, `StageCompleted`) & scene transitions.
- `Core/StageConfig.cs` – Per-stage `ScriptableObject` (`Assets/Resources/StageConfigs/Stage1Config..Stage20Config.asset`).
- `Core/StageManager.cs` – Tracks stage progress, hints, completion timing, and unlocks.
- `Core/CoinManager.cs` – Global reusable 50-coin locker reward & 100-coin clue spending manager (tracks claim flags across stages 1–20).
- `Core/ClueManager.cs` – Progress-aware Smart Clue evaluator that inspects missing keys, passwords, and multi-step puzzle state before revealing only the next incomplete step.
- `Core/AudioManager.cs` – Mystery background music + SFX playback (including coin rewards & clue reveals) & saved volume controls.
- `Player/PlayerController.cs` – `CharacterController` movement with joystick + keyboard support.
- `Player/CameraController.cs` – Multi-touch look swipe + smooth camera zoom for Object Inspection.
- `Interaction/InteractiveObject.cs` & `InteractionManager.cs` – Raycasting, highlight feedback, and close-up inspection.
- `Inventory/InventoryManager.cs` – Key collection, selection state, icon/name display, and used-key tracking.
- `Puzzle/KeyItem.cs`, `KeyholeController.cs`, `PasswordLockController.cs`, `LockerController.cs`, `CoinRewardController.cs`, `CeilingFanSpinner.cs`, `ClueObject.cs`, `MovableVase.cs`, `WallClockController.cs`, `DroppingKeyController.cs`, `FanSwitchController.cs`, `NumberedBook.cs`, `WallMirrorController.cs`, `WirePuzzleController.cs`, `CandleController.cs`, `IceBlockController.cs`.
- `Save/SaveManager.cs`, `Save/StageRewardData.cs`, `Save/FirebaseSyncService.cs` – Local JSON + `PlayerPrefs` persistence for stages, coin balance, claimed stage rewards (`stageRewardsClaimed[20]`), clue history, and Firebase Auth + Firestore integration hook.
- `UI/UIManager.cs`, `UI/CoinCounterUI.cs`, `UI/CluePurchaseUI.cs`, `UI/MobileJoystick.cs`, `UI/MenuCameraOrbit.cs`.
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
   - Confirm `MainMenu` and `Stage1_Room` through `Stage20_Room` (21 scenes total) are in the Scene List.
   - Select **Android** (or **iOS** on macOS) and click **Switch Platform**.
   - Configure **Package Name** (e.g., `com.studio.mysteryroomlocker`) and **Minimum API Level** (Android 8.0 / API 26+ recommended).
4. Click **Build** (or **Build And Run** with a USB-connected device).
