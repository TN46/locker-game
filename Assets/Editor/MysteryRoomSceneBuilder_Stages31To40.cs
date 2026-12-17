using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MysteryRoomPuzzle.Editor
{
    public static partial class MysteryRoomSceneBuilder
    {
        // -------------------------------------------------------------------
        // STAGE 31 – TIME LOOP ROOM
        // -------------------------------------------------------------------
        private static void BuildStage31Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(31, new Color(0.75f, 0.85f, 1.0f), 1.15f, 44f, 35f,
                "Stage31_Floor", "Stage31_Wall", "Stage31_Ceiling", "Stage31_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(31, "Time Loop Room",
                "Time resets every 60 seconds, yet your discovered clues endure across loops. Combine clues from Loop 1, 2, and 3!",
                "Discover Loop Phase 1 Clue ('38')", "Discover Loop Phase 2 Clue ('5')", "Discover Loop Phase 3 Clue ('2') & Enter 3852");

            var ctrlGo = new GameObject("Stage31_TimeLoopController");
            var ctrl = ctrlGo.AddComponent<Stage31TimeLoopController>();

            GameObject table = SpawnModel("WoodenTable", new Vector3(-1.2f, 0f, 0.8f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table);

            string[] digits = { "38", "5", "2" };
            Vector3[] pos = { new Vector3(-1.5f, 0.85f, 0.7f), new Vector3(0.1f, 0.85f, 1.8f), new Vector3(-1.1f, 0.85f, 2.2f) };
            var clues = new Stage31LoopClueObject[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject orb = SpawnModel("HoloCrystal", pos[i], Quaternion.identity, Vector3.one, mats,
                    new Dictionary<string, string> { { "HoloCyan", "HoloGlow" } });
                orb.name = $"TemporalRelic_{i + 1}";
                AddBoxColliderToBounds(orb, false, 0.08f);
                var tGo = new GameObject("Txt");
                tGo.transform.SetParent(orb.transform, false);
                tGo.transform.localPosition = new Vector3(0f, 0.45f, 0f);
                var tmp = tGo.AddComponent<TextMeshPro>();
                tmp.fontSize = 0.45f; tmp.color = Palette.HoloCyan; tmp.alignment = TextAlignmentOptions.Center;
                clues[i] = orb.AddComponent<Stage31LoopClueObject>();
                clues[i].ConfigureLoopClue(ctrl, i + 1, i, digits[i], tmp);
            }

            var locker = CreatePasswordLocker(31, new Vector3(2.2f, 0f, 2.3f), 195f, mats,
                Stage31TimeLoopController.FinalPassword, "_ _ _ _", "CHRONO VAULT CODE", "Wrong Code. Check Loop Phases 1-3!");
            ctrl.ConfigureTimeLoop(clues, locker.GetComponentInChildren<PasswordLockController>());

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage31_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 32 – LASER SECURITY MAZE
        // -------------------------------------------------------------------
        private static void BuildStage32Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(32, new Color(1.0f, 0.55f, 0.58f), 1.10f, 44f, -35f,
                "Stage32_Floor", "Stage32_Wall", "Stage32_Ceiling", "Stage32_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(32, "Laser Security Maze",
                "Toggle paired security switches to route safely through the active red laser banks and seize the Keycard.",
                "Flip Security Switch #1 (Disable Bank A)", "Flip Security Switch #2 (Disable Banks B & C)", "Collect Keycard & Open Locker");

            var ctrlGo = new GameObject("Stage32_LaserCorridorController");
            var ctrl = ctrlGo.AddComponent<Stage32LaserCorridorController>();

            GameObject MakeBeam(Vector3 pos)
            {
                GameObject b = SpawnModel("LaserMirrorStand", pos, Quaternion.Euler(0f, 0f, 90f), new Vector3(0.25f, 3.8f, 0.25f), mats,
                    new Dictionary<string, string> { { "LockerSteel", "DangerEmissive" } });
                b.name = "LaserBeam";
                return b;
            }
            var bankA = new[] { MakeBeam(new Vector3(0f, 1.1f, -0.4f)) };
            var bankB = new[] { MakeBeam(new Vector3(0f, 1.1f, 0.8f)) };
            var bankC = new[] { MakeBeam(new Vector3(0f, 1.1f, 1.8f)) };

            var sws = new Stage32LaserSwitch[2];
            Vector3[] swPos = { new Vector3(-2.45f, 1.35f, -1.2f), new Vector3(2.45f, 1.35f, 0.2f) };
            float[] swYaw = { 90f, -90f };
            for (int i = 0; i < 2; i++)
            {
                GameObject sw = SpawnModel("WallSwitch", swPos[i], Quaternion.Euler(0f, swYaw[i], 0f), Vector3.one * 1.35f, mats);
                AddBoxColliderToBounds(sw, false, 0.08f);
                sws[i] = sw.AddComponent<Stage32LaserSwitch>();
                sws[i].ConfigureLaserSwitch(ctrl, i, sw.GetComponentInChildren<Renderer>());
            }

            ctrl.ConfigureCorridor(bankA, bankB, bankC, sws, new Vector3(0f, 0.05f, -2.2f), new Vector3(0f, 0.05f, 0.1f));

            Sprite cardSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_keycard.png");
            GameObject cardGo = SpawnModel("ClueNote", new Vector3(-1.4f, 0.85f, 2.55f), Quaternion.identity, Vector3.one * 1.3f, mats);
            cardGo.name = "SecurityKeycard";
            AddBoxColliderToBounds(cardGo, false, 0.08f);
            cardGo.AddComponent<KeyItem>().ConfigureKey(Stage32LaserCorridorController.KeycardId, "Security Keycard",
                "High-clearance security keycard.", cardSpr, Palette.HoloCyan, 3.5f, true, "Security Keycard Collected");

            var locker = CreateKeyholeLocker(32, "Stage32_Locker", new Vector3(2.2f, 0f, 2.5f), 195f, mats,
                "top_keyhole", "Keycard Reader", Stage32LaserCorridorController.KeycardId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage32_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 33 – MAGNETIC CRANE
        // -------------------------------------------------------------------
        private static void BuildStage33Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(33, new Color(1.0f, 0.90f, 0.68f), 1.18f, 44f, 25f,
                "Stage33_Floor", "Stage33_Wall", "Stage33_Ceiling", "Stage33_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(33, "Magnetic Crane",
                "Operate the overhead warehouse gantry crane using HUD controls to stack Crates #1 -> #2 -> #3 onto the Yellow Platform.",
                "Place Large Crate #1 on Zone 1", "Stack Medium Crate #2", "Stack Small Crate #3 & Collect Key");

            var ctrlGo = new GameObject("Stage33_CraneController");
            var ctrl = ctrlGo.AddComponent<Stage33CraneController>();

            GameObject gantry = SpawnModel("CraneGantry", new Vector3(0f, 0f, 1.2f), Quaternion.identity, Vector3.one, mats);
            Transform trolley = gantry.transform.Find("CraneGantry_GoldAccent") ?? gantry.transform;

            var crates = new Transform[3];
            Vector3[] startPos = { new Vector3(-2.1f, 0.45f, 0.2f), new Vector3(-1.1f, 0.45f, 1.6f), new Vector3(0.4f, 0.45f, 0.1f) };
            float[] scales = { 1.15f, 0.92f, 0.72f };
            for (int i = 0; i < 3; i++)
            {
                GameObject cGo = SpawnModel("MetalCrate", startPos[i], Quaternion.identity, Vector3.one * scales[i], mats);
                cGo.name = $"WarehouseCrate_{i + 1}";
                AddBoxColliderToBounds(cGo);
                crates[i] = cGo.transform;
            }

            Vector3[] slotPos = { new Vector3(1.5f, 0.42f, 0.8f), new Vector3(1.5f, 1.15f, 0.8f), new Vector3(1.5f, 1.75f, 0.8f) };
            SpawnModel("FloorTile", new Vector3(1.5f, 0.03f, 0.8f), Quaternion.identity, new Vector3(1.6f, 1f, 1.6f), mats,
                new Dictionary<string, string> { { "BrassAccent", "MansionGoldMat" } });

            KeyItem rewardKey = SpawnStageKey(Stage33CraneController.KeyId, "Warehouse Key", "Lowered after completing the crane stack.",
                new Vector3(1.5f, 0.95f, 1.75f), mats, "KeyMetal", false);
            ctrl.ConfigureCrane(trolley, crates, slotPos, rewardKey);

            var locker = CreateKeyholeLocker(33, "Stage33_Locker", new Vector3(2.25f, 0f, 2.5f), 195f, mats,
                "top_keyhole", "Warehouse Lock", Stage33CraneController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage33_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 34 – PRISON ESCAPE
        // -------------------------------------------------------------------
        private static void BuildStage34Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(34, new Color(0.88f, 0.92f, 0.98f), 1.05f, 44f, -35f,
                "Stage34_Floor", "Stage34_Wall", "Stage34_Ceiling", "Stage34_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(34, "Prison Escape",
                "You are locked in Cell Block D. Find a tool to pry the loose wall panel, slip past the patrolling guard, and grab the Security Key.",
                "Collect Metal Spoon from Cell Cot", "Pry Loose Wall Panel & Escape Cell", "Evade Guard, Grab Key & Open Locker");

            var ctrlGo = new GameObject("Stage34_PrisonController");
            var ctrl = ctrlGo.AddComponent<Stage34PrisonController>();

            GameObject bed = SpawnModel("PrisonBed", new Vector3(-2.1f, 0f, -1.6f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(bed);
            GameObject bars = SpawnModel("PrisonBars", new Vector3(-0.2f, 0f, -0.4f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(bars);

            GameObject spoonGo = SpawnModel("MysteryKey", new Vector3(-2.0f, 0.62f, -1.5f), Quaternion.identity, Vector3.one, mats,
                new Dictionary<string, string> { { "KeyMetal", "KeySilver" } });
            spoonGo.name = "PrisonSpoon";
            AddBoxColliderToBounds(spoonGo, false, 0.08f);
            spoonGo.AddComponent<Stage34PrisonProp>().ConfigureProp(ctrl, PrisonObjectType.Spoon, "Metal Spoon");

            GameObject loosePanel = SpawnModel("FloorTile", new Vector3(-2.65f, 1.0f, -0.4f), Quaternion.Euler(0f, 0f, 90f), Vector3.one * 0.95f, mats);
            loosePanel.name = "LooseWallPanel";
            AddBoxColliderToBounds(loosePanel, false, 0.08f);
            loosePanel.AddComponent<Stage34PrisonProp>().ConfigureProp(ctrl, PrisonObjectType.LooseWallPanel, "Loose Wall Panel");

            GameObject hideAlcove = SpawnModel("Bookshelf", new Vector3(-2.3f, 0f, 1.5f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats);
            hideAlcove.name = "CorridorHidingLocker";
            AddBoxColliderToBounds(hideAlcove);
            hideAlcove.AddComponent<Stage34PrisonProp>().ConfigureProp(ctrl, PrisonObjectType.HidingSpot, "Dark Alcove");

            GameObject guardGo = SpawnModel("ShadowCreature", new Vector3(1.5f, 0f, 1.4f), Quaternion.identity, Vector3.one, mats);
            guardGo.name = "PrisonGuard";
            guardGo.AddComponent<Stage34GuardPatrol>().ConfigureGuard(ctrl, new[]
            {
                new Vector3(1.6f, 0f, 1.5f), new Vector3(-1.4f, 0f, 1.5f),
                new Vector3(-1.4f, 0f, 0.4f), new Vector3(1.6f, 0f, 0.4f)
            });

            SpawnStageKey(Stage34PrisonController.SecurityKeyId, "Security Guard Key", "Stashed on the guard desk.",
                new Vector3(0.4f, 0.85f, 2.5f), mats, "KeyGold", true);
            ctrl.ConfigurePrison(bars, loosePanel.transform, new Vector3(0f, 0.05f, -2.2f));

            var locker = CreateKeyholeLocker(34, "Stage34_Locker", new Vector3(2.25f, 0f, 2.4f), 195f, mats,
                "top_keyhole", "Security Lock", Stage34PrisonController.SecurityKeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage34_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 35 – UNDERWATER MYSTERY
        // -------------------------------------------------------------------
        private static void BuildStage35Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(35, new Color(0.45f, 0.88f, 1.0f), 1.15f, 44f, 30f,
                "Stage35_Floor", "Stage35_Wall", "Stage35_Ceiling", "Stage35_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(35, "Underwater Mystery",
                "Watch your oxygen gauge while configuring pressure valves B -> D -> A -> C to breach the submerged vault.",
                "Configure Pressure Valves (B -> D -> A -> C)", "Collect Submersible Key", "Unlock Deep-Sea Locker");

            var ctrlGo = new GameObject("Stage35_UnderwaterController");
            var ctrl = ctrlGo.AddComponent<Stage35UnderwaterController>();

            GameObject o2Tank = SpawnModel("WaterTank", new Vector3(-2.1f, 0f, 0.2f), Quaternion.identity, Vector3.one * 0.7f, mats);
            o2Tank.name = "OxygenRefillStation";
            AddBoxColliderToBounds(o2Tank);
            o2Tank.AddComponent<Stage35OxygenPipeValve>().ConfigureUnderwaterObject(ctrl, -1, "O2", true);

            string[] vNames = { "A", "B", "C", "D" };
            for (int i = 0; i < 4; i++)
            {
                GameObject vGo = SpawnModel("PipeValve", new Vector3(-1.35f + i * 0.90f, 1.25f, 2.6f), Quaternion.identity, Vector3.one * 1.3f, mats);
                vGo.name = $"PressureValve_{vNames[i]}";
                AddBoxColliderToBounds(vGo, false, 0.08f);
                vGo.AddComponent<Stage35OxygenPipeValve>().ConfigureUnderwaterObject(ctrl, i, vNames[i], false);
            }

            SpawnNoteClue(new Vector3(-1.3f, 0.85f, 0.9f), Quaternion.identity, "DivingLog", "Pressure Chart",
                "PRESSURE ORDER:\nB -> D -> A -> C", "Emergency Seal Manual: Turn valves in exact order B -> D -> A -> C.", mats);

            GameObject hatchDoor = SpawnModel("StoneArchDoor", new Vector3(1.8f, 0f, 1.4f), Quaternion.identity, Vector3.one * 0.75f, mats);
            KeyItem rewardKey = SpawnStageKey(Stage35UnderwaterController.KeyId, "Submersible Key", "Retrieved from submerged vault.",
                new Vector3(1.8f, 0.85f, 1.9f), mats, "KeyBrass", false);
            ctrl.ConfigureUnderwater(hatchDoor.transform, rewardKey, new Vector3(0f, 0.05f, -2.2f));

            var locker = CreateKeyholeLocker(35, "Stage35_Locker", new Vector3(2.25f, 0f, 2.4f), 195f, mats,
                "top_keyhole", "Airlock Vault", Stage35UnderwaterController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage35_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 36 – HOLOGRAM PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage36Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(36, new Color(0.55f, 0.92f, 1.0f), 1.20f, 44f, -30f,
                "Stage36_Floor", "Stage36_Wall", "Stage36_Ceiling", "Stage36_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(36, "Hologram Puzzle",
                "Rotate all 3 floating Hologram Shards onto their target orientations (90, 180, 270) to project the locker code.",
                "Align 3 Hologram Shards", "Read Projected Code & Unlock Locker");

            var ctrlGo = new GameObject("Stage36_HologramController");
            var ctrl = ctrlGo.AddComponent<Stage36HologramController>();

            var cores = new Stage36HoloCore[3];
            int[] tgts = { 90, 180, 270 };
            for (int i = 0; i < 3; i++)
            {
                GameObject ped = SpawnModel("ArtifactPedestal", new Vector3(-1.3f + i * 1.3f, 0f, 1.3f), Quaternion.identity, Vector3.one * 0.85f, mats);
                AddBoxColliderToBounds(ped);
                GameObject shard = SpawnModel("HoloCrystal", new Vector3(-1.3f + i * 1.3f, 1.15f, 1.3f), Quaternion.identity, Vector3.one * 1.4f, mats,
                    new Dictionary<string, string> { { "HoloCyan", "HoloGlow" } });
                shard.name = $"HoloShard_{i + 1}";
                AddBoxColliderToBounds(shard, false, 0.08f);
                cores[i] = shard.AddComponent<Stage36HoloCore>();
                cores[i].ConfigureHoloCore(ctrl, i, tgts[i], shard.GetComponentInChildren<Renderer>(), 0);
            }

            var dispGo = new GameObject("HoloProjectionText");
            dispGo.transform.position = new Vector3(0f, 2.35f, 2.6f);
            dispGo.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            var tmp = dispGo.AddComponent<TextMeshPro>();
            tmp.fontSize = 0.65f; tmp.color = Palette.HoloCyan; tmp.alignment = TextAlignmentOptions.Center;

            var locker = CreatePasswordLocker(36, new Vector3(2.25f, 0f, 2.4f), 195f, mats,
                Stage36HologramController.SecurityCode, "_ _ _ _", "HOLO-LOCK KEYPAD", "Incorrect Code! Align all 3 shards.");
            ctrl.ConfigureHologram(cores, tmp, locker.GetComponentInChildren<PasswordLockController>());

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage36_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 37 – DETECTIVE CRIME SCENE
        // -------------------------------------------------------------------
        private static void BuildStage37Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(37, new Color(0.95f, 0.86f, 0.72f), 1.15f, 44f, 30f,
                "Stage37_Floor", "Stage37_Wall", "Stage37_Ceiling", "Stage37_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(37, "Detective Crime Scene",
                "Inspect crime scene exhibits on the desk and connect Suspect, Location, and Time on the Evidence Board.",
                "Catalog Real Crime Scene Evidence", "Link True Evidence on Board -> Open Safe & Locker");

            var ctrlGo = new GameObject("Stage37_CrimeBoardController");
            var ctrl = ctrlGo.AddComponent<Stage37CrimeBoardController>();

            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.6f, 0f, 0.8f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table);

            var exhibits = new (string id, string name, string desc, Vector3 pos, bool decoy)[]
            {
                (Stage37CrimeBoardController.CorrectSuspect, "Fingerprints Dossier", "Dr. Vance — Lab prints matched Muddy Clocktower boots.", new Vector3(-1.05f, 0.82f, 0.75f), false),
                (Stage37CrimeBoardController.CorrectLocation, "City Precinct Map", "Pinned Crime Site: Old Clocktower.", new Vector3(-0.60f, 0.82f, 0.85f), false),
                (Stage37CrimeBoardController.CorrectTime, "Newspaper Cutting", "Time of Theft: 11:45 PM.", new Vector3(-0.15f, 0.82f, 0.75f), false),
                ("suspect_harlan", "Alibi Letter (Decoy)", "Forged note pointing away from Mr. Harlan.", new Vector3(-1.05f, 0.82f, 1.05f), true)
            };
            foreach (var ex in exhibits)
            {
                GameObject n = SpawnModel("ClueNote", ex.pos, Quaternion.identity, Vector3.one * 1.2f, mats);
                n.name = ex.name;
                AddBoxColliderToBounds(n, false, 0.06f);
                n.AddComponent<Stage37EvidenceItem>().ConfigureEvidence(ctrl, false, ex.id, ex.name, ex.desc, ex.decoy);
            }

            GameObject board = SpawnModel("EvidenceBoard", new Vector3(-0.8f, 1.65f, 3.35f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(board, false, 0.08f);
            board.AddComponent<Stage37EvidenceItem>().ConfigureEvidence(ctrl, true, "board", "Crime Evidence Board", "Pin suspect, site & time.", false);

            GameObject safeDoor = SpawnModel("StoneArchDoor", new Vector3(1.35f, 0f, 2.75f), Quaternion.identity, Vector3.one * 0.65f, mats);
            KeyItem safeKey = SpawnStageKey(Stage37CrimeBoardController.KeyId, "Detective Safe Key", "Found in hidden detective safe.",
                new Vector3(1.35f, 0.90f, 2.95f), mats, "KeyMetal", false);
            ctrl.ConfigureCrimeScene(safeDoor.transform, safeKey);

            var locker = CreateKeyholeLocker(37, "Stage37_Locker", new Vector3(2.25f, 0f, 2.4f), 195f, mats,
                "top_keyhole", "Vault Lock", Stage37CrimeBoardController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage37_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 38 – GRAVITY SWITCH ROOM
        // -------------------------------------------------------------------
        private static void BuildStage38Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(38, new Color(0.70f, 0.84f, 1.0f), 1.18f, 44f, -35f,
                "Stage38_Floor", "Stage38_Wall", "Stage38_Ceiling", "Stage38_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(38, "Gravity Switch Room",
                "Use the Gravity Control Panel (HUD) to guide the hovering Gravity Core along Left Wall -> Ceiling -> Right Wall -> Floor.",
                "Shift Gravity: Left -> Ceiling -> Right -> Floor", "Collect Gravity Key & Open Locker");

            var ctrlGo = new GameObject("Stage38_GravityController");
            var ctrl = ctrlGo.AddComponent<Stage38GravityController>();

            GameObject core = SpawnModel("WeightMetalBall", new Vector3(0f, 0.55f, 0.8f), Quaternion.identity, Vector3.one * 2.5f, mats,
                new Dictionary<string, string> { { "LockerSteel", "HoloGlow" } });
            SpawnTextPlaque(new Vector3(-1.5f, 1.85f, 3.42f), Quaternion.Euler(90f, 180f, 0f), "GravitySequenceClue",
                "GRAVITY ORDER:\nLEFT -> CEILING\n-> RIGHT -> FLOOR", mats, Palette.ObsidianBg, new Vector2(2.4f, 1.6f), 0.14f);

            KeyItem rewardKey = SpawnStageKey(Stage38GravityController.KeyId, "Gravity Core Key", "Unlocked by aligning directional gravity.",
                new Vector3(0f, 0.65f, 1.3f), mats, "KeySilver", false);
            ctrl.ConfigureGravityPuzzle(core.transform, rewardKey);

            var locker = CreateKeyholeLocker(38, "Stage38_Locker", new Vector3(2.25f, 0f, 2.4f), 195f, mats,
                "top_keyhole", "Vault Lock", Stage38GravityController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage38_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 39 – MULTI-ROOM MYSTERY (3 CONNECTED ROOMS)
        // -------------------------------------------------------------------
        private static void BuildStage39Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(39, new Color(0.92f, 0.86f, 0.98f), 1.15f, 44f, 25f,
                "Stage39_Floor", "Stage39_Wall", "Stage39_Ceiling", "Stage39_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(39, "Multi-Room Mystery",
                "Three sequential trial zones: Room 1 Symbols (Star->Sun->Moon->Key), Room 2 Mirrors, Room 3 Master Code (3974).",
                "Solve Room 1 Symbol Sequence (Clue '39')", "Align Room 2 Mirrors (Clue '74')", "Unlock Room 3 Code (3974) & Locker");

            var ctrlGo = new GameObject("Stage39_MultiRoomController");
            var ctrl = ctrlGo.AddComponent<Stage39MultiRoomController>();

            // Zone 1 (South, z ~ -1.5): 4 Symbol Stones
            string[] syms = Stage39MultiRoomController.Room1Order;
            for (int i = 0; i < 4; i++)
            {
                GameObject sGo = SpawnModel("StoneWheel", new Vector3(-1.8f + i * 0.65f, 1.0f, -0.6f), Quaternion.identity, Vector3.one * 0.55f, mats);
                AddBoxColliderToBounds(sGo, false, 0.06f);
                sGo.AddComponent<Stage39RoomInteractable>().ConfigureMultiRoomItem(ctrl, false, i, syms[i]);
            }
            GameObject door1 = SpawnModel("StoneArchDoor", new Vector3(0f, 0f, 0.25f), Quaternion.identity, Vector3.one * 0.85f, mats);

            // Zone 2 (Middle, z ~ 1.0): 2 Relay Mirrors
            var mirrors = new Stage39RoomInteractable[2];
            int[] tgtAngs = { 90, 180 };
            for (int i = 0; i < 2; i++)
            {
                GameObject mGo = SpawnModel("LaserMirrorStand", new Vector3(-1.3f + i * 2.2f, 1.0f, 1.0f), Quaternion.identity, Vector3.one, mats);
                AddBoxColliderToBounds(mGo, false, 0.08f);
                mirrors[i] = mGo.AddComponent<Stage39RoomInteractable>();
                mirrors[i].ConfigureMultiRoomItem(ctrl, true, i, $"Mirror{i + 1}", tgtAngs[i]);
            }
            GameObject door2 = SpawnModel("StoneArchDoor", new Vector3(0f, 0f, 1.85f), Quaternion.identity, Vector3.one * 0.85f, mats);

            // Zone 3 (North, z ~ 2.6): Password Keypad + Master Locker
            var locker = CreateExternalLocker(39, "Stage39_MasterLocker", new Vector3(2.2f, 0f, 2.55f), 195f, mats);
            GameObject kpGo = SpawnModel("KeypadUnit", new Vector3(0.4f, 1.25f, 2.85f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 1.3f, mats);
            kpGo.AddComponent<BoxCollider>().size = new Vector3(0.30f, 0.38f, 0.14f);
            var kpCtrl = kpGo.AddComponent<PasswordLockController>();
            kpCtrl.ConfigurePasswordLock(Stage39MultiRoomController.FinalRoom3Code, "_ _ _ _", null, null, "ROOM 3 MASTER LOCK", "Wrong Code! Combine Room 1 + Room 2.", false);
            ctrl.ConfigureMultiRoom(door1.transform, door2.transform, mirrors, kpCtrl, locker);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage39_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 40 – ULTIMATE MYSTERY MANSION (FINAL STAGE)
        // -------------------------------------------------------------------
        private static void BuildStage40Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(40, new Color(1.0f, 0.88f, 0.58f), 1.25f, 44f, 35f,
                "Stage40_Floor", "Stage40_Wall", "Stage40_Ceiling", "Stage40_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(40, "Ultimate Mystery Mansion",
                "Explore all 4 Wings of the Grand Mansion to earn the 4 Relics, place them on the Central Pedestal, and open the Ultimate Vault!",
                "Earn Wing 1 Ancient Key & Wing 2 Crystal", "Earn Wing 3 Golden Symbol & Wing 4 Medallion", "Activate Central Pedestal & Claim Grand Treasure");

            var ctrlGo = new GameObject("Stage40_MansionController");
            var ctrl = ctrlGo.AddComponent<Stage40MansionController>();

            Sprite artSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_artifact.png");
            KeyItem MakeArt(string id, string title, Vector3 pos)
            {
                GameObject g = SpawnModel("ArtifactPedestal", pos - new Vector3(0f, 0.78f, 0f), Quaternion.identity, Vector3.one * 0.78f, mats);
                AddBoxColliderToBounds(g);
                GameObject kGo = SpawnModel("HoloCrystal", pos, Quaternion.identity, Vector3.one * 1.25f, mats,
                    new Dictionary<string, string> { { "HoloCyan", "MansionGoldMat" } });
                kGo.name = $"Artifact_{id}";
                AddBoxColliderToBounds(kGo, false, 0.08f);
                KeyItem k = kGo.AddComponent<KeyItem>();
                k.ConfigureKey(id, title, $"Mansion Artifact: {title}", artSpr, Palette.MansionGold, 3.6f, false, $"{title} Acquired!");
                return k;
            }

            // Wing 1 (North-West): 3 Ancient Seals
            KeyItem a1 = MakeArt(Stage40MansionController.Art1KeyId, "Ancient Key", new Vector3(-2.3f, 0.9f, 2.2f));
            for (int i = 0; i < 3; i++)
            {
                GameObject w1 = SpawnModel("StoneWheel", new Vector3(-2.6f, 1.1f + i * 0.35f, 1.3f), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.35f, mats);
                AddBoxColliderToBounds(w1, false, 0.06f);
                w1.AddComponent<Stage40MansionNode>().ConfigureNode(ctrl, MansionNodeType.Wing1AncientRune, i, $"Wing 1 Seal #{i + 1}");
            }

            // Wing 2 (North-East): Crystal Reflection Prism
            KeyItem a2 = MakeArt(Stage40MansionController.Art2CrystalId, "Crystal", new Vector3(2.3f, 0.9f, 1.4f));
            GameObject prism = SpawnModel("HoloCrystal", new Vector3(2.2f, 1.0f, 0.5f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(prism, false, 0.08f);
            prism.AddComponent<Stage40MansionNode>().ConfigureNode(ctrl, MansionNodeType.Wing2CrystalPrism, 0, "Crystal Reflection Prism");

            // Wing 3 (South-West): Clockwork Gear Dial
            KeyItem a3 = MakeArt(Stage40MansionController.Art3SymbolId, "Golden Symbol", new Vector3(-2.2f, 0.9f, -1.6f));
            GameObject gear = SpawnModel("PipeValve", new Vector3(-2.2f, 1.2f, -0.7f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(gear, false, 0.08f);
            gear.AddComponent<Stage40MansionNode>().ConfigureNode(ctrl, MansionNodeType.Wing3GearDial, 0, "Clockwork Gear Dial");

            // Wing 4 (South-East): Vault Password 4080
            KeyItem a4 = MakeArt(Stage40MansionController.Art4MedallionId, "Secret Medallion", new Vector3(2.1f, 0.9f, -1.5f));
            SpawnNoteClue(new Vector3(1.7f, 0.85f, -0.5f), Quaternion.identity, "Wing4Manifest", "Mansion Ledger", "VAULT CODE: 4080", "Wing 4 Ledger reads: Enter 4080 for Secret Medallion.", mats);
            GameObject kp4 = SpawnModel("KeypadUnit", new Vector3(2.55f, 1.25f, -0.5f), Quaternion.Euler(0f, -90f, 0f), Vector3.one * 1.25f, mats);
            kp4.AddComponent<BoxCollider>().size = new Vector3(0.30f, 0.38f, 0.14f);
            var kpCtrl = kp4.AddComponent<PasswordLockController>();
            kpCtrl.ConfigurePasswordLock(Stage40MansionController.Wing4Password, "_ _ _ _", null, null, "WING 4 MEDALLION LOCK", "Check Mansion Ledger!");

            // Central Hall Pedestal & Secret Vault Door + Ultimate Locker
            GameObject centralPed = SpawnModel("ArtifactPedestal", new Vector3(0f, 0f, 0.4f), Quaternion.identity, Vector3.one * 1.15f, mats);
            AddBoxColliderToBounds(centralPed, false, 0.08f);
            centralPed.AddComponent<Stage40MansionNode>().ConfigureNode(ctrl, MansionNodeType.CentralVaultPedestal, 0, "Grand Mansion Pedestal");

            GameObject vaultGate = SpawnModel("StoneArchDoor", new Vector3(0f, 0f, 2.05f), Quaternion.identity, Vector3.one, mats);
            var locker = CreateExternalLocker(40, "Stage40_UltimateLocker", new Vector3(0f, 0f, 2.85f), 180f, mats, finalReward: true);
            SpawnModel("FinalReward", new Vector3(-0.14f, 0.96f, 0.0f), Quaternion.identity, Vector3.one, mats, null, locker.transform);

            ctrl.ConfigureMansion(a1, a2, a3, a4, kpCtrl, vaultGate.transform, locker);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage40_Room.unity");
        }
    }
}
