# Mystery Room – Hidden Key & Locker Puzzle (Unity 3D)

A 3D first-person mystery room puzzle game built in **Unity 6 (6000.7.0f1, URP)** and **C#** for **Android** and **iOS**, featuring **40 playable stages**, paginated Stage Select (Pages 1–20 & 21–40), mobile SafeArea HUD & cinematic Stage Objective overlays on Stages 21–40, touch/swipe mobile controls, an inventory & inspection system, custom 3D `.obj` assets, audio, 50-coin locker rewards / 100-coin Smart Clues, and local + Firebase-ready save progression.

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
- **Stage 20 – Security Room Finale (`Stage20_Room.unity`)**: Inspect all 4 CCTV camera feeds (`4, 7, 2, 9`), enter `4729` on the control panel (`Stage20SecurityController.cs`) to open the security door, unlock the locker, and unlock Stage 21.

### Stages 21–40 & Upgraded UI/UX
- **Stage 21 – Moving Floor Trap (`Stage21_Room.unity`)**: Cross the safe floor tile sequence (`Crescent → Trident → Serpent → Crown`; `Stage21FloorTrapController.cs`) without tripping trap tiles.
- **Stage 22 – Time Bomb Puzzle (`Stage22_Room.unity`)**: Cut wires in document order (`Blue → Yellow → Green → Red`; `Stage22TimeBombController.cs`) within the 3-minute countdown (`-25s` penalty on wrong cut).
- **Stage 23 – Invisible Ink Mystery (`Stage23_Room.unity`)**: Collect and toggle ON the UV Flashlight to scan cipher clues (`7391`; `Stage23InvisibleInkController.cs`) while ignoring red-herring decoys.
- **Stage 24 – Rotating Room (`Stage24_Room.unity`)**: Rotate the gyro chamber (`90° → 180° → 270° → 180°`; `Stage24RotatingRoomController.cs`) to guide the steel ball into the target dock.
- **Stage 25 – Mirror Clone Mystery (`Stage25_Room.unity`)**: Align the 3 real reflection mirrors (`6419`; ignore decoy) to unlock the secret door (`Stage25MirrorCloneController.cs`).
- **Stage 26 – Sound Detective (`Stage26_Room.unity`)**: Play back and repeat both multi-speaker tone rounds (`Stage26SoundDetectiveController.cs`).
- **Stage 27 – Shadow Man (`Stage27_Room.unity`)**: Manage flashlight battery, hide in storage cabinets from the patrolling/chasing Shadow Man (`Stage27ShadowManController.cs`), and flip all 3 emergency breakers.
- **Stage 28 – Chemical Lab (`Stage28_Room.unity`)**: Pour `Sulfur → Cobalt → Emerald → Violet` into the mixing beaker (`Stage28ChemicalLabController.cs`).
- **Stage 29 – Train Escape (`Stage29_Room.unity`)**: Unlock the suitcase (`529`) before arrival countdown expiry, claim the Brake Key, and halt the runaway train (`Stage29TrainController.cs`).
- **Stage 30 – Ancient Guardian (`Stage30_Room.unity`)**: Socket the 4 Elemental Relics on the Guardian Statue and repeat both glowing rune memory sequences (`Stage30GuardianController.cs`).
- **Stage 31 – Time Loop Room (`Stage31_Room.unity`)**: Gather clues across 60s Time Loops (`38`, `5`, `2` persisted via `SaveManager`) and enter `3852` (`Stage31TimeLoopController.cs`).
- **Stage 32 – Laser Security Maze (`Stage32_Room.unity`)**: Toggle paired security switches to bypass laser banks (`Stage32LaserCorridorController.cs`) and seize the Security Keycard.
- **Stage 33 – Magnetic Crane (`Stage33_Room.unity`)**: Operate gantry crane HUD controls to magnet-stack all 3 crates onto the target platform (`Stage33CraneController.cs`).
- **Stage 34 – Prison Escape (`Stage34_Room.unity`)**: Collect the Metal Spoon, pry the loose cell panel open, evade the patrolling guard (`Stage34GuardPatrol.cs`, `Stage34PrisonController.cs`), and grab the Security Key.
- **Stage 35 – Underwater Mystery (`Stage35_Room.unity`)**: Manage oxygen & refill station while sealing valves `B → D → A → C` (`Stage35UnderwaterController.cs`).
- **Stage 36 – Hologram Puzzle (`Stage36_Room.unity`)**: Align the 3 hologram shards (`90°`, `180°`, `270°`) to project code `6184` (`Stage36HologramController.cs`).
- **Stage 37 – Detective Crime Scene (`Stage37_Room.unity`)**: Catalog evidence and connect `Dr. Vance + Clocktower + 11:45 PM` on the interactive Evidence Board (`Stage37CrimeBoardController.cs`).
- **Stage 38 – Gravity Switch Room (`Stage38_Room.unity`)**: Shift directional gravity (`Left → Ceiling → Right → Floor`; `Stage38GravityController.cs`).
- **Stage 39 – Multi-Room Mystery (`Stage39_Room.unity`)**: Clear Room 1 Symbols (`"39"`), Room 2 Mirrors (`"74"`), and Room 3 Master Lock (`"3974"`) sequentially (`Stage39MultiRoomController.cs`).
- **Stage 40 – Ultimate Mystery Mansion (`Stage40_Room.unity`)**: Complete all 4 Mansion Wings (`Ancient Key`, `Crystal`, `Golden Symbol`, `Secret Medallion`), place them on the Central Pedestal (`Stage40MansionController.cs`), open the Grand Vault Locker, and trigger the **40-Stage Final Victory Screen** (`"CONGRATULATIONS! You Have Completed All 40 Stages!"`, 40 stage stars, `MasterBadge40`, coin balance, confetti & victory music).

---

## Controls (Android, iOS & Unity Editor)
- **Move**: Bottom-left virtual touch joystick (`MobileJoystick.cs`) or `WASD` / Arrow keys in Unity Editor.
- **Look Around**: Swipe/drag anywhere outside UI controls (`CameraController.cs` via Unity Input System `EnhancedTouch` + mouse drag fallback).
- **Interact / Inspect**: Aim the center reticle at any interactive object and tap the bottom-right **Interact** button (or press `E` in Editor).

---

## Project Architecture (`Assets/Scripts/MysteryRoom/`)
- `Core/Palette.cs` – Centralized color tokens for materials, lighting, and UI.
- `Core/GameManager.cs` – Game state machine (`MainMenu`, `StageSelect`, `Playing`, `Paused`, `Inspecting`, `Keypad`, `WirePuzzle`, `StageCompleted`) & scene transitions.
- `Core/StageConfig.cs` – Per-stage `ScriptableObject` (`Assets/Resources/StageConfigs/Stage1Config..Stage40Config.asset`).
- `Core/StageManager.cs` – Tracks stage progress, hints, completion timing, and unlocks.
- `Core/CoinManager.cs` – Global reusable 50-coin locker reward & 100-coin clue spending manager (tracks claim flags across stages 1–40).
- `Core/ClueManager.cs` – Progress-aware Smart Clue evaluator that inspects missing keys, passwords, and multi-step puzzle state before revealing only the next incomplete step.
- `Core/AudioManager.cs` – Mystery background music + SFX playback (including coin rewards & clue reveals) & saved volume controls.
- `Player/PlayerController.cs` – `CharacterController` movement with joystick + keyboard support.
- `Player/CameraController.cs` – Multi-touch look swipe + smooth camera zoom for Object Inspection.
- `Interaction/InteractiveObject.cs` & `InteractionManager.cs` – Raycasting, highlight feedback, and close-up inspection.
- `Inventory/InventoryManager.cs` – Key collection, selection state, icon/name/description display, and used-key tracking.
- `Puzzle/*` – Modular stage controllers for Stages 1–40 plus reusable `KeyItem`, `KeyholeController`, `PasswordLockController`, `LockerController`, `CoinRewardController`, `ClueObject`.
- `Save/SaveManager.cs`, `Save/StageRewardData.cs`, `Save/FirebaseSyncService.cs` – Local JSON + `PlayerPrefs` persistence for stages 1–40, coin balance, claimed stage rewards (`stageRewardsClaimed[40]`), persistent Time Loop clue notes, clue history, and Firebase Auth + Firestore integration hook.
- `UI/UIManager.cs`, `UI/SafeAreaFitter.cs`, `UI/StageObjectiveHUD.cs`, `UI/CoinCounterUI.cs`, `UI/CluePurchaseUI.cs`, `UI/MobileJoystick.cs`, `UI/MenuCameraOrbit.cs`.
- `Editor/MysteryRoomSceneBuilder*.cs` – Menu items under `MysteryRoom/` to rebuild materials, configs, UI, and all 40 scenes + APK (`BuildAll`, `BuildAndroidApk`).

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
   - Confirm `MainMenu` and `Stage1_Room` through `Stage40_Room` (41 scenes total) are in the Scene List.
   - Select **Android** (or **iOS** on macOS) and click **Switch Platform**.
   - Configure **Package Name** (e.g., `com.studio.mysteryroomlocker`) and **Minimum API Level** (Android 8.0 / API 26+ recommended).
4. Click **Build** (or **Build And Run** with a USB-connected device).
