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
        private static StageObjectiveHUD AttachObjectiveHud(int stageNum, string title, string intro, params string[] steps)
        {
            var go = new GameObject("StageObjectiveHUD");
            var hud = go.AddComponent<StageObjectiveHUD>();
            hud.ConfigureObjectiveHud(stageNum, title, intro, steps);
            return hud;
        }

        private static LockerController CreateExternalLocker(int stageId, string lockerName, Vector3 pos, float yaw, Dictionary<string, Material> mats, bool finalReward = false)
        {
            var locker = CreateKeyholeLocker(stageId, lockerName, pos, yaw, mats, "top_keyhole", "Vault Mechanism", "", finalReward);
            foreach (KeyholeController kh in locker.GetComponentsInChildren<KeyholeController>(true))
                Object.DestroyImmediate(kh);
            return locker;
        }

        private static GameObject SpawnTextPlaque(Vector3 pos, Quaternion rot, string objName, string worldTxt, Dictionary<string, Material> mats, Color textCol, Vector2 size, float fontSize = 0.24f)
        {
            var plaque = SpawnModel("ClueNote", pos, rot, new Vector3(size.x, 1f, size.y), mats);
            plaque.name = objName;
            AddBoxColliderToBounds(plaque, false, 0.05f);
            var tGo = new GameObject("Txt");
            tGo.transform.SetParent(plaque.transform, false);
            tGo.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            tGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var tmp = tGo.AddComponent<TextMeshPro>();
            tmp.text = worldTxt;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = textCol;
            tmp.rectTransform.sizeDelta = new Vector2(0.18f, 0.18f);
            plaque.AddComponent<ClueObject>().ConfigureClue(objName, worldTxt, worldTxt, tmp);
            return plaque;
        }

        private static KeyItem SpawnStageKey(string keyId, string dispName, string desc, Vector3 pos, Dictionary<string, Material> mats, string matName = "KeyMetal", bool revealed = true)
        {
            Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject keyGo = SpawnModel("MysteryKey", pos, Quaternion.Euler(0f, 35f, 0f), Vector3.one * 1.35f, mats,
                new Dictionary<string, string> { { "KeyMetal", matName } });
            keyGo.name = $"Key_{keyId}";
            AddBoxColliderToBounds(keyGo, false, 0.08f);
            KeyItem item = keyGo.AddComponent<KeyItem>();
            item.ConfigureKey(keyId, dispName, desc, spr, Palette.KeyGold, 3.4f, revealed, $"{dispName} Collected");
            return item;
        }

        // -------------------------------------------------------------------
        // STAGE 21 – MOVING FLOOR TRAP
        // -------------------------------------------------------------------
        private static void BuildStage21Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(21, new Color(0.95f, 0.85f, 0.72f), 1.15f, 45f, -30f,
                "Stage21_Floor", "Stage21_Wall", "Stage21_Ceiling", "Stage21_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(21, "Moving Floor Trap",
                "An abandoned underground vault with rigged floor tiles. Study the wall sequence and cross safely.",
                "Step on tile: Crescent", "Step on tile: Trident", "Step on tile: Serpent", "Step on final Crown tile & open Locker");

            var ctrlGo = new GameObject("Stage21_FloorTrapController");
            var ctrl = ctrlGo.AddComponent<Stage21FloorTrapController>();

            SpawnTextPlaque(new Vector3(-1.8f, 1.95f, 3.42f), Quaternion.Euler(90f, 180f, 0f), "WallSequenceClue",
                "SAFE PATH:\n1. Crescent\n2. Trident\n3. Serpent\n4. Crown", mats, Palette.ObsidianBg, new Vector2(2.6f, 2.2f), 0.14f);

            string[] symbols = { "Crescent", "Skull", "Trident", "Spike", "Serpent", "Void", "Crown", "Fang" };
            Stage21FloorTrapTile[] tiles = new Stage21FloorTrapTile[8];
            for (int i = 0; i < 8; i++)
            {
                int col = i % 2;
                int row = i / 2;
                Vector3 pos = new Vector3(col == 0 ? -0.75f : 0.75f, 0.02f, -0.6f + row * 1.1f);
                GameObject tileGo = SpawnModel("FloorTile", pos, Quaternion.identity, Vector3.one, mats);
                tileGo.name = $"TrapTile_{i + 1}_{symbols[i]}";
                AddBoxColliderToBounds(tileGo, false, 0.04f);

                var lblGo = new GameObject("TileSym");
                lblGo.transform.SetParent(tileGo.transform, false);
                lblGo.transform.localPosition = new Vector3(0f, 0.08f, 0f);
                lblGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                var tmp = lblGo.AddComponent<TextMeshPro>();
                tmp.text = symbols[i]; tmp.fontSize = 0.28f; tmp.fontStyle = FontStyles.Bold;
                tmp.color = Palette.IvoryText; tmp.alignment = TextAlignmentOptions.Center;

                Renderer rend = tileGo.GetComponentInChildren<Renderer>();
                tiles[i] = tileGo.AddComponent<Stage21FloorTrapTile>();
                tiles[i].ConfigureTile(ctrl, i, symbols[i], rend);
            }

            KeyItem rewardKey = SpawnStageKey("key_stage21_trap", "Vault Trap Key", "Golden key revealed after crossing the safe floor sequence.",
                new Vector3(-0.75f, 0.25f, 2.85f), mats, "KeyMetal", false);
            ctrl.ConfigureTrapFloor(tiles, rewardKey);

            var locker = CreateKeyholeLocker(21, "Stage21_Locker", new Vector3(2.25f, 0f, 2.40f), 195f, mats, "top_keyhole", "Vault Lock", "key_stage21_trap");
            GameObject lamp = SpawnModel("FloorLamp", new Vector3(-2.5f, 0f, 2.4f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(lamp);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage21_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 22 – TIME BOMB PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage22Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(22, new Color(0.95f, 0.55f, 0.52f), 1.15f, 42f, 25f,
                "Stage22_Floor", "Stage22_Wall", "Stage22_Ceiling", "Stage22_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(22, "Time Bomb Lab",
                "A high-yield countdown bomb ticks on the laboratory table. Inspect the manual and cut the wires before zero!",
                "Inspect Defusal Manual", "Cut Wires: Blue -> Yellow -> Green -> Red", "Collect Compartment Key & Unlock Locker");

            GameObject table = SpawnModel("WoodenTable", new Vector3(0f, 0f, 0.9f), Quaternion.identity, new Vector3(1.38f, 1.0f, 1.15f), mats);
            AddBoxColliderToBounds(table);

            GameObject bombGo = SpawnModel("TimeBomb", new Vector3(-0.48f, 0.79f, 0.92f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(bombGo, false, 0.04f);
            var ctrl = bombGo.AddComponent<Stage22TimeBombController>();
            var tGo = new GameObject("BombClock");
            tGo.transform.SetParent(bombGo.transform, false);
            tGo.transform.localPosition = new Vector3(0f, 0.17f, -0.15f);
            tGo.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
            TextMeshPro worldTimer = tGo.AddComponent<TextMeshPro>();
            worldTimer.text = "03:00"; worldTimer.fontSize = 0.42f; worldTimer.color = Palette.DangerRed; worldTimer.alignment = TextAlignmentOptions.Center;

            string[] colors = { "Blue", "Yellow", "Green", "Red" };
            string[] matNames = { "WireBlue", "ChemSulfur", "WireGreen", "WireRed" };
            var btns = new Stage22BombWireButton[4];
            for (int i = 0; i < 4; i++)
            {
                string matKey = matNames[i];
                var matOverrides = new Dictionary<string, string>
                {
                    { "LockerTrim", matKey },
                    { "LockerSteel", matKey },
                    { "BrassAccent", matKey },
                    { "WireGreen", matKey },
                    { "WireRed", matKey },
                    { "WireBlue", matKey },
                    { "LedIndicator", matKey }
                };
                GameObject wGo = SpawnModel("WireTerminalBox", new Vector3(0.02f + i * 0.30f, 0.79f, 0.90f),
                    Quaternion.identity, new Vector3(0.22f, 0.55f, 0.42f), mats, matOverrides);
                wGo.name = $"BombWire_{colors[i]}";
                AddBoxColliderToBounds(wGo, false, 0.01f);

                var lblGo = new GameObject("WireLabel");
                lblGo.transform.SetParent(wGo.transform, false);
                lblGo.transform.localPosition = new Vector3(0f, 0.34f, 0f);
                lblGo.transform.localRotation = Quaternion.identity;
                var lblTmp = lblGo.AddComponent<TextMeshPro>();
                lblTmp.text = colors[i].ToUpperInvariant();
                lblTmp.fontSize = 0.42f;
                lblTmp.fontStyle = FontStyles.Bold;
                lblTmp.color = Palette.IvoryText;
                lblTmp.alignment = TextAlignmentOptions.Center;
                lblTmp.rectTransform.sizeDelta = new Vector2(0.55f, 0.25f);

                btns[i] = wGo.AddComponent<Stage22BombWireButton>();
                btns[i].ConfigureWire(ctrl, colors[i], lblTmp);
            }

            SpawnNoteClue(new Vector3(-1.05f, 0.80f, 0.90f), Quaternion.Euler(0f, 15f, 0f), "DefusalManual",
                "Defusal Protocol", "DEFUSE ORDER:\n1. BLUE\n2. YELLOW\n3. GREEN\n4. RED",
                "Bomb Manual: Cut wires strictly in order: Blue -> Yellow -> Green -> Red. Wrong cut subtracts 25 seconds!", mats);

            GameObject drawerCab = CreateSimpleDrawerCabinet(new Vector3(-2.1f, 0f, 2.3f), 150f, mats, out Transform drawer);
            KeyItem rewardKey = SpawnStageKey("key_stage22_bomb", "Bomb Vault Key", "Defusal reward key.",
                new Vector3(-2.1f, 0.72f, 2.15f), mats, "KeyMetal", false);
            ctrl.ConfigureBomb(drawer, rewardKey, bombGo.GetComponentInChildren<Renderer>(), btns);

            var locker = CreateKeyholeLocker(22, "Stage22_Locker", new Vector3(2.2f, 0f, 2.3f), 195f, mats, "top_keyhole", "Lab Lock", "key_stage22_bomb");
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage22_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 23 – INVISIBLE INK MYSTERY
        // -------------------------------------------------------------------
        private static void BuildStage23Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(23, new Color(0.75f, 0.65f, 0.95f), 1.05f, 44f, -30f,
                "Stage23_Floor", "Stage23_Wall", "Stage23_Ceiling", "Stage23_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(23, "Invisible Ink Mystery",
                "Hidden cipher numbers written in ultraviolet ink lie across the detective office. Ignore red-herring decoys!",
                "Collect UV Flashlight", "Turn ON UV & Scan Real Evidence (ignore Decoy)", "Enter 4-Digit Password (7391)");

            var ctrlGo = new GameObject("Stage23_InvisibleInkController");
            var ctrl = ctrlGo.AddComponent<Stage23InvisibleInkController>();

            GameObject desk = SpawnModel("WoodenTable", new Vector3(-0.6f, 0f, 0.9f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(desk);

            Sprite uvSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_flashlight.png");
            GameObject uvGo = SpawnModel("Flashlight", new Vector3(-1.15f, 0.82f, 0.7f), Quaternion.Euler(0f, 25f, 0f), Vector3.one * 1.25f, mats,
                new Dictionary<string, string> { { "BrassAccent", "UvGlow" } });
            AddBoxColliderToBounds(uvGo, false, 0.08f);
            uvGo.AddComponent<KeyItem>().ConfigureKey(Stage23InvisibleInkController.UvFlashlightKeyId, "UV Flashlight", "Ultraviolet inspection lamp.", uvSpr, Palette.UvViolet, 3.2f, true, "UV Flashlight Collected");

            var specs = new (string name, Vector3 pos, Quaternion rot, string digit, bool decoy)[]
            {
                ("Detective Letter", new Vector3(-0.4f, 0.80f, 0.95f), Quaternion.identity, "DIGIT 1: 7", false),
                ("Wall Blueprint", new Vector3(-1.4f, 1.80f, 3.42f), Quaternion.Euler(90f, 180f, 0f), "DIGIT 2: 3", false),
                ("Case Ledger", new Vector3(0.05f, 0.80f, 0.85f), Quaternion.Euler(0f, -20f, 0f), "DIGITS 3-4: 91", false),
                ("Coffee Coaster (Decoy)", new Vector3(-0.85f, 0.80f, 1.05f), Quaternion.identity, "DECOY: 0000", true)
            };
            var surfaces = new Stage23UvSurface[specs.Length];
            for (int i = 0; i < specs.Length; i++)
            {
                var sp = specs[i];
                GameObject sGo = SpawnModel("ClueNote", sp.pos, sp.rot, Vector3.one * 1.4f, mats);
                sGo.name = sp.name;
                AddBoxColliderToBounds(sGo, false, 0.06f);
                var tGo = new GameObject("UvTxt");
                tGo.transform.SetParent(sGo.transform, false);
                tGo.transform.localPosition = new Vector3(0f, 0.02f, 0f);
                tGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                var tmp = tGo.AddComponent<TextMeshPro>();
                tmp.fontSize = 0.16f; tmp.alignment = TextAlignmentOptions.Center; tmp.rectTransform.sizeDelta = new Vector2(0.18f, 0.18f);
                surfaces[i] = sGo.AddComponent<Stage23UvSurface>();
                surfaces[i].ConfigureUvSurface(ctrl, sp.name, sp.digit, sp.decoy, tmp);
            }
            ctrl.ConfigureUvPuzzle(surfaces);

            var locker = CreatePasswordLocker(23, new Vector3(2.2f, 0f, 2.3f), 195f, mats, "7391", "_ _ _ _",
                "DETECTIVE CYPHER", "Incorrect Password. Scan UV evidence carefully!");
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage23_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 24 – ROTATING ROOM
        // -------------------------------------------------------------------
        private static void BuildStage24Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(24, new Color(0.85f, 0.92f, 1.0f), 1.18f, 45f, 35f,
                "Stage24_Floor", "Stage24_Wall", "Stage24_Ceiling", "Stage24_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(24, "Rotating Room",
                "Rotate the chamber in 90-degree shifts following the wall sequence to roll the steel sphere into the target dock.",
                "Inspect Wall Rotation Sequence", "Rotate Room: 90° -> 180° -> 270° -> 180°", "Collect Key & Unlock Locker");

            GameObject pivot = new GameObject("GravityMazeRig");
            pivot.transform.position = new Vector3(-0.3f, 0.6f, 1.2f);
            GameObject tray = SpawnModel("MazeBox", Vector3.zero, Quaternion.identity, Vector3.one * 1.4f, mats, null, pivot.transform);
            AddBoxColliderToBounds(tray, false, 0.04f);
            var ctrl = tray.AddComponent<Stage24RotatingRoomController>();

            GameObject ball = SpawnModel("WeightMetalBall", new Vector3(-0.35f, 0.15f, -0.25f), Quaternion.identity, Vector3.one * 1.6f, mats, null, pivot.transform);
            SpawnTextPlaque(new Vector3(-1.5f, 1.85f, 3.42f), Quaternion.Euler(90f, 180f, 0f), "RotationSequenceClue",
                "GYRO SEQUENCE:\n90° -> 180° -> 270° -> 180°", mats, Palette.ObsidianBg, new Vector2(2.4f, 1.6f), 0.14f);

            GameObject holeMarker = SpawnModel("FloorTile", new Vector3(0.3f, 0.12f, 0.3f), Quaternion.identity, Vector3.one * 0.35f, mats, null, pivot.transform);
            CreateSimpleDrawerCabinet(new Vector3(-2.1f, 0f, 1.2f), 90f, mats, out Transform rotCompDoor);
            KeyItem rewardKey = SpawnStageKey("key_stage24_rot", "Gyro Vault Key", "Key unlocked after guiding the steel ball into the dock.",
                new Vector3(-2.1f, 0.72f, 1.2f), mats, "KeyMetal", false);
            ctrl.ConfigureRotatingRoom(pivot.transform, ball.transform, holeMarker.transform, rotCompDoor, rewardKey);

            var locker = CreateKeyholeLocker(24, "Stage24_Locker", new Vector3(2.2f, 0f, 2.3f), 195f, mats, "top_keyhole", "Gyro Lock", "key_stage24_rot");
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage24_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 25 – MIRROR CLONE MYSTERY
        // -------------------------------------------------------------------
        private static void BuildStage25Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(25, new Color(0.80f, 0.90f, 1.0f), 1.15f, 44f, -35f,
                "Stage25_Floor", "Stage25_Wall", "Stage25_Ceiling", "Stage25_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(25, "Mirror Clone Mystery",
                "Rotate the three true clone mirrors to reveal the secret alcove code (ignore the decoy mirror!).",
                "Align 3 Clone Mirrors to Target Angles", "Enter Code (6419) to Open Secret Door", "Collect Mirror Key & Open Locker");

            var ctrlGo = new GameObject("Stage25_MirrorCloneController");
            var ctrl = ctrlGo.AddComponent<Stage25MirrorCloneController>();

            SpawnTextPlaque(new Vector3(0f, 2.25f, 3.42f), Quaternion.Euler(90f, 180f, 0f), "MirrorClueBanner",
                "TRUE MIRRORS SHOW GREEN DIGITS.\nIGNORE DECOY MIRROR #4.", mats, Palette.ObsidianBg, new Vector2(2.8f, 1.4f), 0.13f);

            int[] tgtAngles = { 90, 180, 270, 0 };
            string[] digits = { "64", "1", "9", "99" };
            var mirrors = new Stage25CloneMirror[4];
            for (int i = 0; i < 4; i++)
            {
                Vector3 pos = new Vector3(-2.1f + i * 1.25f, 1.35f, 2.6f);
                GameObject mGo = SpawnModel("WallMirror", pos, Quaternion.identity, Vector3.one * 0.72f, mats);
                mGo.name = $"CloneMirror_{i + 1}";
                AddBoxColliderToBounds(mGo, false, 0.08f);
                var tGo = new GameObject("RefTxt");
                tGo.transform.SetParent(mGo.transform, false);
                tGo.transform.localPosition = new Vector3(0f, 0.05f, 0.08f);
                var tmp = tGo.AddComponent<TextMeshPro>();
                tmp.fontSize = 0.65f; tmp.alignment = TextAlignmentOptions.Center; tmp.rectTransform.sizeDelta = new Vector2(0.8f, 0.4f);
                mirrors[i] = mGo.AddComponent<Stage25CloneMirror>();
                mirrors[i].ConfigureMirror(ctrl, i, i == 3, tgtAngles[i], digits[i], tmp, 0);
            }

            // Secret Door with keypad + key behind
            GameObject secretDoorPivot = new GameObject("SecretDoorPivot");
            secretDoorPivot.transform.position = new Vector3(-2.4f, 0f, 1.2f);
            GameObject doorPanel = SpawnModel("StoneArchDoor", Vector3.zero, Quaternion.Euler(0f, 90f, 0f), new Vector3(0.8f, 0.9f, 0.8f), mats, null, secretDoorPivot.transform);
            AddBoxColliderToBounds(doorPanel, false, 0.05f);

            GameObject kpGo = SpawnModel("KeypadUnit", new Vector3(-2.25f, 1.25f, 0.4f), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 1.25f, mats);
            kpGo.AddComponent<BoxCollider>().size = new Vector3(0.30f, 0.38f, 0.14f);
            var doorPass = kpGo.AddComponent<PasswordLockController>();
            doorPass.ConfigurePasswordLock(Stage25MirrorCloneController.DoorCode, "_ _ _ _", null, null, "SECRET DOOR CODE", "Wrong Code! Align true mirrors.");

            KeyItem secretKey = SpawnStageKey(Stage25MirrorCloneController.KeyId, "Silver Mirror Key", "Found behind the mirror room secret door.",
                new Vector3(-2.55f, 0.95f, 1.2f), mats, "KeySilver", false);
            ctrl.ConfigureMirrorClone(mirrors, doorPass, secretDoorPivot.transform, secretKey);

            var locker = CreateKeyholeLocker(25, "Stage25_Locker", new Vector3(2.25f, 0f, 2.35f), 195f, mats, "top_keyhole", "Vault Lock", Stage25MirrorCloneController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage25_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 26 – SOUND DETECTIVE
        // -------------------------------------------------------------------
        private static void BuildStage26Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(26, new Color(0.95f, 0.84f, 0.72f), 1.15f, 44f, 20f,
                "Stage26_Floor", "Stage26_Wall", "Stage26_Ceiling", "Stage26_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(26, "Sound Detective",
                "Listen carefully to the reel recording and repeat both audio speaker patterns to unlock the drawer.",
                "Repeat Round 1 Sequence (S1 -> S3 -> S2)", "Repeat Round 2 Sequence (S4 -> S2 -> S1 -> S3 -> S4)", "Collect Key & Unlock Locker");

            var ctrlGo = new GameObject("Stage26_SoundDetectiveController");
            var ctrl = ctrlGo.AddComponent<Stage26SoundDetectiveController>();

            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.2f, 0f, 0.8f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table);
            GameObject recorder = SpawnModel("KeypadUnit", new Vector3(-0.6f, 0.80f, 0.75f), Quaternion.Euler(-90f, 0f, 0f), Vector3.one * 1.4f, mats);
            AddBoxColliderToBounds(recorder, false, 0.05f);
            recorder.AddComponent<Stage26SpeakerPad>().ConfigureSpeaker(ctrl, -1, null);

            var pads = new Stage26SpeakerPad[4];
            for (int i = 0; i < 4; i++)
            {
                GameObject sp = SpawnModel("SpeakerCabinet", new Vector3(-1.5f + i * 1.0f, 0f, 2.4f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, mats);
                sp.name = $"Speaker_{i + 1}";
                AddBoxColliderToBounds(sp, false, 0.06f);
                pads[i] = sp.AddComponent<Stage26SpeakerPad>();
                pads[i].ConfigureSpeaker(ctrl, i, sp.GetComponentInChildren<Renderer>());
            }

            CreateSimpleDrawerCabinet(new Vector3(-2.1f, 0f, 0.8f), 90f, mats, out Transform drawer);
            KeyItem rewardKey = SpawnStageKey("key_stage26_sound", "Golden Tuning Key", "Retrieved from the acoustic drawer.",
                new Vector3(-2.1f, 0.72f, 0.8f), mats, "KeyMetal", false);
            ctrl.ConfigureSoundPuzzle(pads, drawer, rewardKey);

            var locker = CreateKeyholeLocker(26, "Stage26_Locker", new Vector3(2.25f, 0f, 2.3f), 195f, mats, "top_keyhole", "Vault Lock", "key_stage26_sound");
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage26_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 27 – SHADOW MAN
        // -------------------------------------------------------------------
        private static void BuildStage27Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(27, new Color(0.85f, 0.45f, 0.45f), 0.75f, 44f, -25f,
                "Stage27_Floor", "Stage27_Wall", "Stage27_Ceiling", "Stage27_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(27, "Shadow Man",
                "A dark entity stalks the corridors. Hide in storage cabinets when danger spikes and flip all 3 emergency breakers!",
                "Flip Emergency Breaker #1", "Flip Emergency Breaker #2", "Flip Breaker #3 & Open Final Locker");

            var ctrlGo = new GameObject("Stage27_ShadowManController");
            var ctrl = ctrlGo.AddComponent<Stage27ShadowManController>();

            GameObject flashLightGo = new GameObject("PlayerHorrorFlashlight");
            Camera mainCam = Camera.main;
            if (mainCam != null) flashLightGo.transform.SetParent(mainCam.transform, false);
            Light flash = flashLightGo.AddComponent<Light>();
            flash.type = LightType.Spot; flash.range = 10f; flash.spotAngle = 48f; flash.intensity = 2.6f; flash.color = new Color(1f, 0.94f, 0.82f);

            GameObject creature = SpawnModel("ShadowCreature", new Vector3(0.5f, 0f, 1.8f), Quaternion.identity, Vector3.one, mats,
                new Dictionary<string, string> { { "LockerSteel", "ShadowMat" }, { "LedIndicator", "DangerEmissive" } });

            Vector3[] switchPos = { new Vector3(-2.65f, 1.35f, -0.5f), new Vector3(0f, 1.35f, 3.38f), new Vector3(2.65f, 1.35f, -0.5f) };
            float[] switchYaw = { 90f, 180f, -90f };
            var swArr = new Stage27PowerSwitch[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject swGo = SpawnModel("WallSwitch", switchPos[i], Quaternion.Euler(0f, switchYaw[i], 0f), Vector3.one * 1.3f, mats);
                swGo.name = $"BreakerSwitch_{i + 1}";
                AddBoxColliderToBounds(swGo, false, 0.08f);
                swArr[i] = swGo.AddComponent<Stage27PowerSwitch>();
                swArr[i].ConfigureSwitch(ctrl, i, swGo.GetComponentInChildren<Renderer>());
            }

            // Hiding Spots
            Vector3[] hidePos = { new Vector3(-2.2f, 0f, 2.2f), new Vector3(2.2f, 0f, -1.8f) };
            for (int i = 0; i < hidePos.Length; i++)
            {
                GameObject hGo = SpawnModel("Bookshelf", hidePos[i], Quaternion.Euler(0f, i == 0 ? 90f : -90f, 0f), Vector3.one, mats);
                hGo.name = $"HidingCabinet_{i + 1}";
                AddBoxColliderToBounds(hGo, false, 0.05f);
                hGo.AddComponent<Stage27HidingSpot>().ConfigureHidingSpot(ctrl, $"Storage Cabinet #{i + 1}");
            }

            var locker = CreateExternalLocker(27, "Stage27_Locker", new Vector3(2.25f, 0f, 2.35f), 195f, mats);
            ctrl.ConfigureShadowMan(swArr, locker, creature.transform,
                new[] { new Vector3(-1.5f, 0f, 1.5f), new Vector3(1.5f, 0f, 1.5f), new Vector3(1.5f, 0f, -0.5f), new Vector3(-1.5f, 0f, -0.5f) },
                new Vector3(0f, 0.05f, -2.5f), flash);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage27_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 28 – CHEMICAL LAB
        // -------------------------------------------------------------------
        private static void BuildStage28Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(28, new Color(0.82f, 0.98f, 0.90f), 1.18f, 44f, 30f,
                "Stage28_Floor", "Stage28_Wall", "Stage28_Ceiling", "Stage28_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(28, "Chemical Lab",
                "Examine the synthesis notebook and mix four colored reagents into the central beaker in exact order.",
                "Mix Sulfur -> Cobalt -> Emerald -> Violet", "Collect Golden Lab Key", "Unlock Lab Locker");

            var ctrlGo = new GameObject("Stage28_ChemicalLabController");
            var ctrl = ctrlGo.AddComponent<Stage28ChemicalLabController>();

            GameObject workbench = SpawnModel("WoodenTable", new Vector3(0f, 0f, 1.0f), Quaternion.identity, Vector3.one * 1.15f, mats);
            AddBoxColliderToBounds(workbench);

            GameObject beaker = SpawnModel("MixingBeaker", new Vector3(0f, 0.90f, 1.05f), Quaternion.identity, Vector3.one, mats);
            Transform liq = beaker.transform.Find("MixingBeaker_WaterBlue") ?? beaker.transform.GetChild(beaker.transform.childCount - 1);

            SpawnNoteClue(new Vector3(-1.05f, 0.92f, 0.95f), Quaternion.identity, "LabNotebook",
                "Synthesis Formula", "MIX ORDER:\n1. Sulfur (Yellow)\n2. Cobalt (Blue)\n3. Emerald (Green)\n4. Violet (Purple)\nAVOID CRIMSON!",
                "Lab Notebook Formula: Sulfur -> Cobalt -> Emerald -> Violet. Crimson is unstable!", mats);

            var chemSpecs = new (string name, string matName, Color col, float x)[]
            {
                ("Sulfur", "ChemSulfur", Color.yellow, -0.65f),
                ("Cobalt", "ChemCobalt", new Color(0.2f, 0.45f, 0.9f), -0.32f),
                ("Emerald", "ChemEmerald", new Color(0.2f, 0.78f, 0.42f), 0.32f),
                ("Violet", "ChemViolet", new Color(0.6f, 0.3f, 0.9f), 0.65f),
                ("Crimson", "ChemCrimson", Color.red, 0.95f)
            };
            for (int i = 0; i < chemSpecs.Length; i++)
            {
                var c = chemSpecs[i];
                GameObject bGo = SpawnModel("ChemBottle", new Vector3(c.x, 0.90f, 1.0f), Quaternion.identity, Vector3.one, mats,
                    new Dictionary<string, string> { { "Glass", c.matName }, { "WaterBlue", c.matName } });
                bGo.name = $"Bottle_{c.name}";
                AddBoxColliderToBounds(bGo, false, 0.06f);
                bGo.AddComponent<Stage28ChemicalBottle>().ConfigureBottle(ctrl, c.name, c.col, $"Reagent Vial: {c.name}");
            }

            KeyItem rewardKey = SpawnStageKey(Stage28ChemicalLabController.KeyId, "Golden Lab Key", "Precipitated from the stabilized chemical mixture.",
                new Vector3(0f, 0.96f, 0.68f), mats, "KeyMetal", false);
            ctrl.ConfigureChemLab(liq, liq != null ? liq.GetComponent<Renderer>() : null, rewardKey);

            var locker = CreateKeyholeLocker(28, "Stage28_Locker", new Vector3(2.25f, 0f, 2.35f), 195f, mats, "top_keyhole", "Vault Lock", Stage28ChemicalLabController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage28_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 29 – TRAIN ESCAPE
        // -------------------------------------------------------------------
        private static void BuildStage29Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(29, new Color(1.0f, 0.88f, 0.72f), 1.15f, 44f, -30f,
                "Stage29_Floor", "Stage29_Wall", "Stage29_Ceiling", "Stage29_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(29, "Train Escape",
                "Inspect the ticket, clock, and map to unlock the suitcase, claim the Brake Key, and halt the runaway train!",
                "Unlock Suitcase (Code 529) & Take Brake Key", "Activate Emergency Train Brake", "Open Compartment Exit Locker");

            var ctrlGo = new GameObject("Stage29_TrainController");
            var ctrl = ctrlGo.AddComponent<Stage29TrainController>();

            GameObject cabinRig = new GameObject("MovingCabinRig");
            SpawnModel("TrainSeat", new Vector3(-2.1f, 0f, -0.5f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats, null, cabinRig.transform);
            SpawnModel("TrainSeat", new Vector3(-2.1f, 0f, 1.4f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats, null, cabinRig.transform);

            GameObject table = SpawnModel("WoodenTable", new Vector3(-1.2f, 0f, 0.4f), Quaternion.identity, Vector3.one * 0.85f, mats);
            AddBoxColliderToBounds(table);
            SpawnNoteClue(new Vector3(-1.45f, 0.68f, 0.35f), Quaternion.identity, "TrainTicket", "Train Ticket", "CAR 5", "Ticket Stub: Car #5 (Digit 1 = 5)", mats);
            SpawnNoteClue(new Vector3(-1.15f, 0.68f, 0.45f), Quaternion.Euler(0f, 20f, 0f), "PocketClock", "Pocket Watch", "02:00", "Pocket Watch set to Hour 2 (Digit 2 = 2)", mats);
            SpawnNoteClue(new Vector3(-0.90f, 0.68f, 0.32f), Quaternion.Euler(0f, -15f, 0f), "RouteMap", "Station Map", "PLAT 9", "Destination Platform 9 (Digit 3 = 9)", mats);

            GameObject suitcase = SpawnModel("SuitcaseLuggage", new Vector3(1.5f, 0f, -0.4f), Quaternion.Euler(0f, -25f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(suitcase, false, 0.06f);
            suitcase.AddComponent<Stage29TrainLuggage>().ConfigureTrainObject(ctrl, false);

            GameObject brake = SpawnModel("BrakeConsole", new Vector3(-0.3f, 0f, 2.3f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(brake, false, 0.06f);
            brake.AddComponent<Stage29TrainLuggage>().ConfigureTrainObject(ctrl, true);

            GameObject door = SpawnModel("StoneArchDoor", new Vector3(2.2f, 0f, 1.5f), Quaternion.identity, Vector3.one * 0.85f, mats);
            AddBoxColliderToBounds(door);

            KeyItem brakeKey = SpawnStageKey(Stage29TrainController.BrakeKeyId, "Brake Control Key", "Found in unlocked suitcase.",
                new Vector3(1.5f, 0.45f, -0.4f), mats, "KeyBrass", false);
            var locker = CreateExternalLocker(29, "Stage29_Locker", new Vector3(2.2f, 0f, 2.65f), 190f, mats);
            ctrl.ConfigureTrain(brakeKey, door.transform, locker, cabinRig.transform);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage29_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 30 – ANCIENT GUARDIAN
        // -------------------------------------------------------------------
        private static void BuildStage30Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(30, new Color(1.0f, 0.88f, 0.64f), 1.22f, 44f, 35f,
                "Stage30_Floor", "Stage30_Wall", "Stage30_Ceiling", "Stage30_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(30, "Ancient Guardian",
                "Find the 4 Elemental Symbol Relics, insert them onto the Giant Guardian Statue, and repeat its glowing memory pattern.",
                "Discover & Socket 4 Elemental Relics", "Complete Guardian Memory Round 1 & 2", "Open Secret Treasure Locker");

            var ctrlGo = new GameObject("Stage30_GuardianController");
            var ctrl = ctrlGo.AddComponent<Stage30GuardianController>();

            GameObject statueGo = SpawnModel("GuardianStatue", new Vector3(0f, 0f, 2.2f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 1.15f, mats);
            AddBoxColliderToBounds(statueGo);

            var runes = new Stage30SymbolRelic[4];
            Vector3[] relicSpots = { new Vector3(-2.5f, 0.85f, -0.8f), new Vector3(2.5f, 0.85f, -0.8f), new Vector3(-2.4f, 0.85f, 1.8f), new Vector3(2.4f, 0.85f, 1.2f) };
            for (int i = 0; i < 4; i++)
            {
                // World collectible relic
                GameObject ped = SpawnModel("ArtifactPedestal", relicSpots[i] - new Vector3(0f, 0.85f, 0f), Quaternion.identity, Vector3.one * 0.85f, mats);
                AddBoxColliderToBounds(ped);
                GameObject rel = SpawnModel("HoloCrystal", relicSpots[i], Quaternion.identity, Vector3.one * 1.3f, mats);
                AddBoxColliderToBounds(rel, false, 0.08f);
                rel.AddComponent<Stage30SymbolRelic>().ConfigureSymbol(ctrl, i, Stage30GuardianController.RelicNames[i], false, rel.GetComponentInChildren<Renderer>());

                // Statue rune socket placed clear in front of statue collider
                GameObject sock = SpawnModel("StoneWheel", new Vector3(-0.75f + i * 0.50f, 1.15f, 1.55f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 0.45f, mats, null, statueGo.transform);
                sock.transform.position = new Vector3(-0.75f + i * 0.50f, 1.15f, 1.55f);
                AddBoxColliderToBounds(sock, false, 0.06f);
                runes[i] = sock.AddComponent<Stage30SymbolRelic>();
                runes[i].ConfigureSymbol(ctrl, i, Stage30GuardianController.RelicNames[i], true, sock.GetComponentInChildren<Renderer>());
            }

            var locker = CreateExternalLocker(30, "Stage30_Locker", new Vector3(0f, 0f, 3.0f), 180f, mats);
            ctrl.ConfigureGuardian(runes, statueGo.transform, locker);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage30_Room.unity");
        }
    }
}
