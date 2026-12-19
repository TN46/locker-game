# Mystery Room – Hidden Key & Locker Puzzle (Unity 3D)

A 3D first-person mystery room puzzle game built in **Unity 6 (6000.7.0f1, URP)** and **C#** for **Android** and **iOS**, featuring **100 playable stages**, 10-stages-per-page Stage Select (Pages 1–10), mobile SafeArea HUD & clean top-left stage headers, graduated 3-level Smart Clues on Stages 41–100, touch/swipe + drag-and-drop key insertion mobile controls, custom 3D `.obj` assets, per-theme procedural ambient audio, 50-coin locker rewards / 100-coin Clues, and local + Firebase-ready save progression with per-stage puzzle/key restore.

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
- **Stage 40 – Ultimate Mystery Mansion (`Stage40_Room.unity`)**: Complete all 4 Mansion Wings (`Ancient Key`, `Crystal`, `Golden Symbol`, `Secret Medallion`), place them on the Central Pedestal (`Stage40MansionController.cs`), open the Grand Vault Locker, and unlock **Stage 41**.

### Stages 41–70 (Hard → Legendary Mastery + 3-Level Graduated Hints)
- **Stage 41 – The Forgotten Museum (`Stage41_Room.unity`)**: Record all 5 ancient artifacts in chronological BCE → CE order (`Stage41MuseumController.cs`).
- **Stage 42 – The Puppet Master (`Stage42_Room.unity`)**: Adjust the 3 puppet levers to match the silhouette heights `MID / HIGH / LOW` (`Stage42PuppetController.cs`).
- **Stage 43 – The Clockmaker's Workshop (`Stage43_Room.unity`)**: Collect Large, Medium, and Small gears, mount them on Shafts 1–3, and sync `CW / CCW / CW` rotations (`Stage43ClockworkController.cs`).
- **Stage 44 – The Secret Greenhouse (`Stage44_Room.unity`)**: Collect Rare Bulb Seed and cultivate in order: `Seed → Water → Fertilizer → Sun Lamp` (`Stage44GreenhouseController.cs`).
- **Stage 45 – The Postman's Secret (`Stage45_Room.unity`)**: Match and deliver 3 letters to Clara, Victor, and Elena's mailboxes for passcode `7359` (`Stage45PostmanController.cs`).
- **Stage 46 – The Tailor's Secret (`Stage46_Room.unity`)**: Sew `Red/Horizontal`, `Gold/Diagonal`, `Blue/Vertical` on Slots 1–3 to reveal code `6294` (`Stage46TailorController.cs`).
- **Stage 47 – The Lost Transmission (`Stage47_Room.unity`)**: Tune and lock `88.5 → 102.3 → 144.0 MHz` to decode broadcast PIN `5173` (`Stage47RadioController.cs`).
- **Stage 48 – The Broken Toy Factory (`Stage48_Room.unity`)**: Collect Wind-up Key, Brass Wheel, Crimson Paint, assemble at bench, and run conveyor `RIGHT + FAST` (`Stage48ToyFactoryController.cs`).
- **Stage 49 – The Fake Masterpiece (`Stage49_Room.unity`)**: Inspect all 5 paintings, certify authentic Painting #4 (`V. Moreau / Oak #4`), and crack safe code `4920` (`Stage49GalleryController.cs`).
- **Stage 50 – The Impossible Bank Vault (`Stage50_Room.unity`)**: Disengage Tumbler `38` + Breakers `1 & 3 ON (2 OFF)` before entering Master PIN `7384` (`Stage50BankVaultController.cs`).
- **Stage 51 – The Buried Temple (`Stage51_Room.unity`)**: Collect Excavation Brush, sweep 4 sand mounds, assemble 3 map fragments, and dig Vault Marker #3 (`Stage51TempleSandController.cs`).
- **Stage 52 – The Frozen Secret (`Stage52_Room.unity`)**: Raise Heater to `MELT (HIGH)`, direct Channel `RIGHT`, and melt the Key Ice Block (`Stage52FrozenSecretController.cs`).
- **Stage 53 – The Chessmaster's Room (`Stage53_Room.unity`)**: Deliver forced Mate-in-2 (`Rook H5 → Queen G7#`) within 3 moves (`Stage53ChessmasterController.cs`).
- **Stage 54 – The Aquarium Keeper (`Stage54_Room.unity`)**: Feed all 3 tanks (`Seaweed / Pellets / Brine`) and set Valves `OPEN / OPEN / DIVERT` (`Stage54AquariumController.cs`).
- **Stage 55 – The Endless Elevator (`Stage55_Room.unity`)**: Ride symbol floors `7 → 3 → 12` to unlock Secret Floor `B9` (`Stage55ElevatorController.cs`).
- **Stage 56 – The Last Lighthouse (`Stage56_Room.unity`)**: Install Lens & Amber Filter and transmit beacons `45° → 135° → 180°` (`Stage56LighthouseController.cs`).
- **Stage 57 – The Carnival of Lies (`Stage57_Room.unity`)**: Deduce the always-truthful Gold Ringmaster Booth #3 among Liar/Alternator booths (`Stage57CarnivalController.cs`).
- **Stage 58 – The Blacksmith's Trial (`Stage58_Room.unity`)**: Collect Ore & Mold, raise Furnace Heat `HIGH`, smelt, hammer Anvil `3x`, and quench (`Stage58BlacksmithController.cs`).
- **Stage 59 – The Language of Secrets (`Stage59_Room.unity`)**: Translate tablets in order `SUN → RISES → UNDER MOON` to reveal cipher PIN `8436` (`Stage59LanguageController.cs`).
- **Stage 60 – The Factory Shutdown (`Stage60_Room.unity`)**: Route crate onto plate and shut down `Press → Turbine → Reactor Core` (`Stage60FactoryController.cs`).
- **Stage 61 – The Living Portraits (`Stage61_Room.unity`)**: Pair all 5 gallery keepsakes with Portraits 1–5 to swing open Portrait #3 (`Stage61PortraitsController.cs`).
- **Stage 62 – The Silent Cinema (`Stage62_Room.unity`)**: Collect Acts I–IV reels, splice chronologically on Projector for code `8147` (`Stage62CinemaController.cs`).
- **Stage 63 – The Alchemist's Balance (`Stage63_Room.unity`)**: Balance all 3 elixir scales simultaneously (`A=12g, B=15g, C=9g`; `Stage63AlchemyController.cs`).
- **Stage 64 – The Mechanical Ocean (`Stage64_Room.unity`)**: Adjust Floodgates to `A=100%, B=50%, C=100%` to float the key capsule (`Stage64MechOceanController.cs`).
- **Stage 65 – The Final Verdict (`Stage65_Room.unity`)**: Accuse `Accountant + Forged Receipt + 10:15 Watch` and strike Judge's Gavel (`Stage65VerdictController.cs`).
- **Stage 66 – The Parallel Room (`Stage66_Room.unity`)**: Shift Reality A block + collect Reality Key, shift to Reality B to unlock Chest, and enter `4692` (`Stage66ParallelRoomController.cs`).
- **Stage 67 – The Stained Cathedral (`Stage67_Room.unity`)**: Align Sun Mirror to `Noon` and Prisms `Cross → Chalice → Crown` (`Stage67CathedralController.cs`).
- **Stage 68 – The Grand Estate (`Stage68_Room.unity`)**: Conquer compass alcoves `North → East → South → West` and unite 4 relics (`Stage68CollectorController.cs`).
- **Stage 69 – The Locksmith's Gauntlet (`Stage69_Room.unity`)**: Clear Mechanical (`529`) → Celestial (`Moon-Star-Sun`) → Pins (`2-4-1-3`) (`Stage69LocksmithController.cs`).
- **Stage 70 – The Origin Chamber (`Stage70_Room.unity`)**: Conquer all 4 Ancient Chambers (`Obsidian Seal`, `Celestial Prism`, `Chrono Gear`, `Origin Crown`), activate the Grand Origin Pedestal (`Stage70OriginBossController.cs`), open the Stage 70 Vault, and unlock **Stage 71**.

### Stages 71–100 (Multi-Key Master Lockers: 2, 3 & 4 Keys + Finale)
- **Stages 71–80 (2 Keys Per Stage)**:
  - **Stage 71 – The Detective's Room (`Stage71_Room.unity`)**: Photo magnifying loupe investigation + 4-step case clue chain (`Stage71DetectiveController.cs`).
  - **Stage 72 – The Secret Shooting Room (`Stage72_Room.unity`)**: Electronic moving targets (`4 → 7 → 9`) + storage search (`Stage72ShootingController.cs`).
  - **Stage 73 – The Mad Scientist (`Stage73_Room.unity`)**: 4 blackboard equations (`5837`) + reagent sequence (`Blue → Green → Red`, `Stage73ScientistController.cs`).
  - **Stage 74 – The Temple Trap (`Stage74_Room.unity`)**: 12-tile serpent floor path + rotating statue shadow alignment (`180°`, `Stage74TempleTrapController.cs`).
  - **Stage 75 – The Pirate's Treasure (`Stage75_Room.unity`)**: 4 torn treasure map pieces + deck cannon sequence (`Anchor → Compass → Crown`, `Stage75PirateController.cs`).
  - **Stage 76 – The Magician's Room (`Stage76_Room.unity`)**: 5-card Queen memory shuffle + shell-game magic hat boxes (`Stage76MagicianController.cs`).
  - **Stage 77 – The Last Railway (`Stage77_Room.unity`)**: Signal levers (`GREEN-AMBER-GREEN-RED`) + train pattern (`#30`, `Stage77RailwayController.cs`).
  - **Stage 78 – The Museum Heist (`Stage78_Room.unity`)**: Mirror laser reflection (`45° / 135°`) + authentic Valmont painting check (`Stage78MuseumHeistController.cs`).
  - **Stage 79 – The Submarine Escape (`Stage79_Room.unity`)**: 4 ballast pipes + oxygen/depth calculation (`6524`, `Stage79SubmarineController.cs`).
  - **Stage 80 – The Double Vault (`Stage80_Room.unity`)**: Clock/Calendar/Calculator (`0945`) + 3D glass-covered metal ball maze (`Stage80DoubleVaultController.cs`).
- **Stages 81–90 (3 Keys Per Stage)**:
  - **Stage 81 – Three Haunted Doors (`Stage81_Room.unity`)**: 5 candles + reversed mirror door `317` + timed ghost shadow seal (`Stage81HauntedController.cs`).
  - **Stage 82 – The Target Master (`Stage82_Room.unity`)**: Symbol shooting (`STAR`), math shooting (`3 → 6 → 8`), and laser mirrors (`Stage82TargetMasterController.cs`).
  - **Stage 83 – Four Ancient Clues (`Stage83_Room.unity`)**: Scroll `725` → Book #4 → Statue → 3 keys + final combination `8392` (`Stage83ArchiveController.cs`).
  - **Stage 84 – The Key Maker (`Stage84_Room.unity`)**: Metal fragments (`0°`) + `950°C` molten mold + anvil hammering (`Tip → Blade → Bow`, `Stage84KeyMakerController.cs`).
  - **Stage 85 – The Mathematics Lab (`Stage85_Room.unity`)**: 3-step equation (`z=28`), Fibonacci (`8`), and 18kg mechanical balance (`Stage85MathLabController.cs`).
  - **Stage 86 – Mechanical Nightmare (`Stage86_Room.unity`)**: Install missing gears, sort conveyor bins, and timed levers (`Stage86MechanicalController.cs`).
  - **Stage 87 – The Crazy Carnival (`Stage87_Room.unity`)**: Red/Gold balloon shooting, Star/Crown ring toss, and spinning Jackpot wheel (`Stage87CarnivalController.cs`).
  - **Stage 88 – The Space Mission (`Stage88_Room.unity`)**: Planetary order (`Earth → Mars → Saturn`), Zero-G dock, and circuit grid (`Stage88SpaceController.cs`).
  - **Stage 89 – The Crystal Mystery (`Stage89_Room.unity`)**: Color crystal order, light prism reflection, and musical crystal pattern (`Stage89CrystalController.cs`).
  - **Stage 90 – The Ultimate Prison (`Stage90_Room.unity`)**: CCTV blind spot (`#2`), 4-clue security drawer (`9042`), and moving laser maze (`Stage90PrisonController.cs`).
- **Stages 91–100 (3–4 Keys Per Stage + Legendary Escape Finale)**:
  - **Stage 91 – King's Secret Castle (`Stage91_Room.unity`, 4 Keys)**: Royal chess, portrait crest, stone blocks, and 4 crown jewels (`Stage91CastleController.cs`).
  - **Stage 92 – Cyber Security Vault (`Stage92_Room.unity`, 3 Keys)**: Workstation PIN (`4815`), cyber circuit grid, and CCTV override (`Stage92CyberController.cs`).
  - **Stage 93 – Ghost Ship Mystery (`Stage93_Room.unity`, 4 Keys)**: Coordinates (`42°N, 19°W`), ship helm (`270°`), engine valves, and sea notes (`Stage93GhostShipController.cs`).
  - **Stage 94 – Pharaoh's Revenge (`Stage94_Room.unity`, 3 Keys)**: Sand excavation (`#2`), hieroglyph decoder, and tomb stone blocks (`Stage94PharaohController.cs`).
  - **Stage 95 – The Clone Experiment (`Stage95_Room.unity`, 4 Keys)**: Shadow moves, clone switches, dual pod sync, and cryo search (`Stage95CloneController.cs`).
  - **Stage 96 – Four Master Locks (`Stage96_Room.unity`, 4 Keys)**: Math screen (`52`), targets (`10 → 20 → 30`), storage search, and 4-clue chain (`Stage96MasterLocksController.cs`).
  - **Stage 97 – The Deadly Maze (`Stage97_Room.unity`, 3 Keys)**: Shifting maze walls, pressure tiles, and mirror route (`Stage97MazeController.cs`).
  - **Stage 98 – Alchemist's Final Test (`Stage98_Room.unity`, 4 Keys)**: 24g scale balance, 4-elixir sequence, wall runes, and 4 rings (`Stage98AlchemistController.cs`).
  - **Stage 99 – The AI Mastermind (`Stage99_Room.unity`, 4 Keys)**: Number memory (`6-2-9-4`), holo shooting, digital circuit, and 4 AI terminals (`Stage99AIMastermindController.cs`).
  - **Stage 100 – The Ultimate Escape (`Stage100_Room.unity`, 4 Keys + Final Master Code `1947`)**: Secret floor search, 4-step clue chain, targets + laser mirrors, and combined master cipher (`Stage100UltimateController.cs`) unlocking the 4-key Vault + Final Code `1947` + Secret Exit Door + **LEGENDARY ESCAPE!** 100-Stage Victory Screen (`MasterBadge100`, 100 stage stars, confetti & epic finale soundtrack).

---

## Controls (Android, iOS & Unity Editor)
- **Move**: Bottom-left virtual touch joystick (`MobileJoystick.cs`) or `WASD` / Arrow keys in Unity Editor.
- **Look Around**: Swipe/drag anywhere outside UI controls (`CameraController.cs` via Unity Input System `EnhancedTouch` + mouse drag fallback).
- **Interact / Inspect**: Aim the center reticle at any interactive object and tap the bottom-right **Interact** button (or press `E` in Editor).

---

## Project Architecture (`Assets/Scripts/MysteryRoom/`)
- `Core/Palette.cs` – Centralized color tokens for materials, lighting, and UI.
- `Core/GameManager.cs` – Game state machine (`MainMenu`, `StageSelect`, `Playing`, `Paused`, `Inspecting`, `Keypad`, `WirePuzzle`, `StageCompleted`) & scene transitions.
- `Core/StageConfig.cs` – Per-stage `ScriptableObject` (`Assets/Resources/StageConfigs/Stage1Config..Stage100Config.asset`).
- `Core/StageManager.cs` – Tracks stage progress, hints, completion timing, and unlocks.
- `Core/CoinManager.cs` – Global reusable 50-coin locker reward & 100-coin clue spending manager (tracks claim flags across stages 1–100).
- `Core/ClueManager.cs` – Progress-aware Smart Clue evaluator with 3-level graduated hints (`IThreeLevelHintProvider`) across Stages 41–100.
- `Core/AudioManager.cs` – Stage-themed procedural background music + SFX playback & saved volume controls.
- `Player/PlayerController.cs` – `CharacterController` movement with joystick + keyboard support.
- `Player/CameraController.cs` – Multi-touch look swipe + smooth camera zoom for Object Inspection.
- `Interaction/InteractiveObject.cs` & `InteractionManager.cs` – Raycasting, highlight feedback, and close-up inspection.
- `Inventory/InventoryManager.cs` – Key collection, selection state, icon/name/description display, tap & drag-to-insert keyholes, and used-key tracking.
- `Puzzle/*` – Modular stage controllers for Stages 1–100 plus reusable `KeyItem`, `KeyholeController`, `PasswordLockController`, `LockerController`, `CoinRewardController`, `ClueObject`.
- `Save/SaveManager.cs`, `Save/StageRewardData.cs`, `Save/FirebaseSyncService.cs` – Local JSON + `PlayerPrefs` persistence for stages 1–100, coin balance, claimed stage rewards (`stageRewardsClaimed[100]`), per-stage puzzle/key/keyhole snapshots (`stageSnapshots`), persistent Time Loop clue notes, clue history, and Firebase Auth + Firestore integration hook.
- `UI/UIManager.cs`, `UI/SafeAreaFitter.cs`, `UI/StageObjectiveHUD.cs`, `UI/CoinCounterUI.cs`, `UI/CluePurchaseUI.cs`, `UI/MobileJoystick.cs`, `UI/MenuCameraOrbit.cs`.
- `Editor/MysteryRoomSceneBuilder*.cs` – Menu items under `MysteryRoom/` to rebuild materials, configs, UI, and all 100 scenes + APK (`BuildAll`, `BuildAndroidApk`).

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
   - Confirm `MainMenu` and `Stage1_Room` through `Stage100_Room` (101 scenes total) are in the Scene List.
   - Select **Android** (or **iOS** on macOS) and click **Switch Platform**.
   - Configure **Package Name** (e.g., `com.studio.mysteryroomlocker`) and **Minimum API Level** (Android 8.0 / API 26+ recommended).
4. Click **Build** (or **Build And Run** with a USB-connected device).
