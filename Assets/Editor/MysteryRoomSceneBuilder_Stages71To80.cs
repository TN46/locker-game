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
        private static KeyItem SpawnThemedKey(string keyId, string dispName, string desc, Vector3 pos,
            Dictionary<string, Material> mats, string keyMatName, Color tintCol, float scaleMul = 1.28f, bool revealed = false)
        {
            Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject keyGo = SpawnModel("MysteryKey", pos, Quaternion.Euler(0f, 32f, 0f), Vector3.one * scaleMul, mats,
                new Dictionary<string, string> { { "KeyMetal", keyMatName } });
            keyGo.name = $"Key_{keyId}";
            AddBoxColliderToBounds(keyGo, false, 0.08f);
            KeyItem item = keyGo.AddComponent<KeyItem>();
            item.ConfigureKey(keyId, dispName, desc, spr, tintCol, 3.6f, revealed, $"{dispName} Collected");
            return item;
        }

        private static LockerController CreateMultiKeyholeLocker(int stageId, string lockerName, Vector3 pos, float yaw,
            Dictionary<string, Material> mats, string bodyMat, string trimMat, PuzzleType pType,
            string[] reqKeyIds, string[] holeLabels, bool hasPostPassword = false, string finalPwd = "",
            string pwdPrompt = "", Transform secretExit = null, bool isFinal100 = false)
        {
            var matOverrides = new Dictionary<string, string>
            {
                { "LockerSteel", bodyMat },
                { "LockerTrim", trimMat }
            };
            GameObject lockerRoot = new GameObject(lockerName);
            lockerRoot.transform.position = pos;
            lockerRoot.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            SpawnModel("LockerBody", Vector3.zero, Quaternion.identity, Vector3.one, mats, matOverrides, lockerRoot.transform);
            BoxCollider col = lockerRoot.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.94f, -0.02f);
            col.size = new Vector3(0.76f, 1.88f, 0.52f);

            GameObject doorPivot = new GameObject("DoorPivot");
            doorPivot.transform.SetParent(lockerRoot.transform, false);
            doorPivot.transform.localPosition = new Vector3(-0.35f, 0f, 0.275f);
            SpawnModel("LockerDoor", Vector3.zero, Quaternion.identity, Vector3.one, mats, matOverrides, doorPivot.transform);

            LockerController lockerCtrl = lockerRoot.AddComponent<LockerController>();
            GameObject keyModelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelsRoot}/MysteryKey.obj");

            var holes = new List<KeyholeController>();
            var indicators = new Renderer[reqKeyIds.Length];
            int count = reqKeyIds.Length;
            for (int i = 0; i < count; i++)
            {
                float x = count == 4 ? ((i % 2 == 0) ? 0.34f : 0.56f) : 0.52f;
                float y = count == 4 ? (i < 2 ? 1.50f : 1.18f) : (1.58f - i * 0.26f);
                GameObject khGo = SpawnModel("KeyholePlate", new Vector3(x, y, 0.038f), Quaternion.identity, Vector3.one * 1.12f, mats, null, doorPivot.transform);
                khGo.name = $"Keyhole_{i + 1}";
                khGo.AddComponent<BoxCollider>().size = new Vector3(0.22f, 0.26f, 0.14f);

                GameObject ind = SpawnModel("CandleFlame", new Vector3(x - 0.14f, y, 0.042f), Quaternion.identity, Vector3.one * 0.42f, mats,
                    new Dictionary<string, string> { { "FlameGlow", "LedIndicator" } }, doorPivot.transform);
                indicators[i] = ind.GetComponentInChildren<Renderer>();

                Transform insertAnchor = new GameObject("KeyInsertAnchor").transform;
                insertAnchor.SetParent(khGo.transform, false);
                insertAnchor.localPosition = new Vector3(0f, 0.012f, 0.012f);

                KeyholeController khCtrl = khGo.AddComponent<KeyholeController>();
                string lbl = (holeLabels != null && i < holeLabels.Length) ? holeLabels[i] : $"Keyhole #{i + 1}";
                khCtrl.ConfigureKeyhole($"hole_s{stageId}_{i + 1}", lbl, reqKeyIds[i], lockerCtrl, insertAnchor, keyModelPrefab);
                holes.Add(khCtrl);
            }

            PasswordLockController passCtrl = null;
            if (hasPostPassword)
            {
                GameObject keypadGo = SpawnModel("KeypadUnit", new Vector3(0.45f, 0.84f, 0.044f), Quaternion.identity, Vector3.one * 1.15f, mats, null, doorPivot.transform);
                keypadGo.AddComponent<BoxCollider>().size = new Vector3(0.28f, 0.34f, 0.14f);
                GameObject lcdGo = new GameObject("KeypadWorldDisplay");
                lcdGo.transform.SetParent(keypadGo.transform, false);
                lcdGo.transform.localPosition = new Vector3(0f, 0.095f, 0.027f);
                lcdGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                TextMeshPro lcdTmp = lcdGo.AddComponent<TextMeshPro>();
                lcdTmp.fontSize = 0.28f; lcdTmp.alignment = TextAlignmentOptions.Center;
                lcdTmp.rectTransform.sizeDelta = new Vector2(0.18f, 0.06f);
                passCtrl = keypadGo.AddComponent<PasswordLockController>();
                passCtrl.ConfigurePasswordLock(finalPwd, "____", lockerCtrl, lcdTmp, pwdPrompt, "Incorrect Combination!", false,
                    $"Insert all {count} keys first!");
            }

            lockerCtrl.ConfigureLocker(pType, doorPivot.transform, holes, passCtrl);
            lockerCtrl.ConfigurePostKeyCombination(hasPostPassword, secretExit, indicators);
            AttachLockerCoinReward(stageId, lockerCtrl, mats, isFinal100);
            return lockerCtrl;
        }

        // -------------------------------------------------------------------
        // STAGE 71 – THE DETECTIVE'S ROOM
        // -------------------------------------------------------------------
        private static void BuildStage71Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(71, Palette.DetectiveAmber, 1.25f, 44f, -25f,
                "Stage71_Floor", "Stage71_Wall", "Stage71_Ceiling", "Stage71_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(71, "The Detective's Room", "Use the magnifying loupe on the photo and follow the 4 case clues.");

            AddBoxColliderToBounds(SpawnModel("DetectiveDesk", new Vector3(-1.35f, 0f, 0.85f), Quaternion.identity, Vector3.one, mats));
            AddBoxColliderToBounds(SpawnModel("Armchair", new Vector3(-1.35f, 0f, 1.75f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, mats));
            AddBoxColliderToBounds(SpawnModel("Bookshelf", new Vector3(-2.75f, 0f, 2.55f), Quaternion.identity, Vector3.one, mats));
            AddBoxColliderToBounds(SpawnModel("EvidenceBoard", new Vector3(0.25f, 1.45f, 3.35f), Quaternion.identity, Vector3.one * 1.15f, mats));
            SpawnModel("WallClock", new Vector3(-1.8f, 2.15f, 3.38f), Quaternion.identity, Vector3.one, mats);
            SpawnModel("FramedPicture", new Vector3(3.38f, 1.55f, 0.5f), Quaternion.Euler(0f, -90f, 0f), Vector3.one, mats);
            SpawnModel("FloorLamp", new Vector3(-2.55f, 0f, 0.25f), Quaternion.identity, Vector3.one, mats);

            var ctrl = new GameObject("Stage71_DetectiveController").AddComponent<Stage71DetectiveController>();

            GameObject loupe = SpawnModel("MagnifyingLoupe", new Vector3(-1.15f, 0.79f, 0.75f), Quaternion.identity, Vector3.one * 1.5f, mats);
            loupe.name = "DetectiveLoupe"; AddBoxColliderToBounds(loupe, false, 0.08f);
            loupe.AddComponent<Stage71DetectiveNode>().ConfigureNode(ctrl, DetectiveNodeRole.MagnifyingGlass, 0,
                "Magnifying Glass", "Inspect the suspicious photograph on the desk closely.");

            GameObject drawer = SpawnModel("SecretDrawer", new Vector3(-2.15f, 0f, 0.85f), Quaternion.identity, Vector3.one * 0.8f, mats);
            drawer.name = "DeskCaseDrawer"; AddBoxColliderToBounds(drawer, false, 0.08f);
            drawer.AddComponent<Stage71DetectiveNode>().ConfigureNode(ctrl, DetectiveNodeRole.DeskDrawer, 0,
                "Locked Desk Drawer", "Case File #1 inside.");

            for (int b = 1; b <= 3; b++)
            {
                GameObject bk = SpawnModel("Book", new Vector3(-3.0f + (b - 1) * 0.28f, 1.25f, 2.45f), Quaternion.identity, Vector3.one * 1.2f, mats);
                bk.name = $"CaseBook_{b}"; AddBoxColliderToBounds(bk, false, 0.06f);
                bk.AddComponent<Stage71DetectiveNode>().ConfigureNode(ctrl, DetectiveNodeRole.BookshelfBook, b,
                    $"Investigation Book #{b}", $"Case Tome #{b}");
            }

            for (int s = 0; s < 3; s++)
            {
                GameObject pin = SpawnModel("WallSwitch", new Vector3(-0.25f + s * 0.5f, 1.15f, 3.15f), Quaternion.identity, Vector3.one, mats);
                pin.name = $"BoardSymbol_{s + 1}"; AddBoxColliderToBounds(pin, false, 0.08f);
                pin.AddComponent<Stage71DetectiveNode>().ConfigureNode(ctrl, DetectiveNodeRole.InvestigationBoard, s,
                    $"Board Cipher Pin #{s + 1}", "Set Moon -> Eye -> Key.");
            }

            GameObject boardDoor = SpawnModel("FramedPicture", new Vector3(1.1f, 1.4f, 3.25f), Quaternion.identity, Vector3.one * 0.8f, mats);
            KeyItem k1 = SpawnThemedKey(Stage71DetectiveController.Key1Id, "Tiny Case Key", "Silver key spotted through the magnifying glass.",
                new Vector3(-1.45f, 0.86f, 0.65f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k2 = SpawnThemedKey(Stage71DetectiveController.Key2Id, "Board Vault Key", "Brass key hidden behind the investigation board.",
                new Vector3(1.1f, 1.35f, 3.05f), mats, "KeyMetal", Palette.KeyGold);
            ctrl.ConfigureDetective(k1, k2, boardDoor.transform);

            var locker = CreateMultiKeyholeLocker(71, "Stage71_MasterLocker", new Vector3(2.45f, 0f, 2.15f), -145f, mats,
                "WoodDark", "BrassAccent", PuzzleType.TwoKeys, new[] { Stage71DetectiveController.Key1Id, Stage71DetectiveController.Key2Id },
                new[] { "Top Brass Lock", "Bottom Brass Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage71_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 72 – THE SECRET SHOOTING ROOM
        // -------------------------------------------------------------------
        private static void BuildStage72Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(72, Palette.RangeSteel, 1.25f, 45f, 20f,
                "Stage72_Floor", "Stage72_Wall", "Stage72_Ceiling", "Stage72_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(72, "The Secret Shooting Room", "Hit moving targets 4 -> 7 -> 9 and search the range crates.");

            var ctrl = new GameObject("Stage72_ShootingController").AddComponent<Stage72ShootingController>();
            AddBoxColliderToBounds(SpawnModel("BrakeConsole", new Vector3(-2.15f, 0f, 0.7f), Quaternion.identity, Vector3.one, mats));
            GameObject panel = SpawnModel("WallSwitch", new Vector3(-2.15f, 1.05f, 0.7f), Quaternion.identity, Vector3.one, mats);
            panel.name = "RangeControlPanel"; AddBoxColliderToBounds(panel, false, 0.08f);
            panel.AddComponent<Stage72ShootingNode>().ConfigureNode(ctrl, ShootingRole.ControlPanel, 0, "Range Control Panel", "Target Sequence: 4 -> 7 -> 9.");

            int[] nums = { 4, 7, 9 };
            var targetTrs = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject tg = SpawnModel("ShootingTarget", new Vector3(-1.2f + i * 1.2f, 0f, 2.9f), Quaternion.identity, Vector3.one, mats);
                tg.name = $"MovingTarget_{nums[i]}"; AddBoxColliderToBounds(tg, false, 0.08f);
                tg.AddComponent<Stage72ShootingNode>().ConfigureNode(ctrl, ShootingRole.MovingTarget, nums[i], $"Target #{nums[i]}", $"Electronic Target #{nums[i]}");
                targetTrs[i] = tg.transform;
            }

            Vector3[] boxPos = { new(-2.55f, 0f, -1.4f), new(-1.85f, 0f, -1.4f), new(1.85f, 0f, -1.4f), new(2.45f, 0f, 0.4f) };
            string[] bNames = { "Cardboard Box #1", "Cardboard Box #2", "Ammo Box #3", "Metal Equipment Cabinet" };
            for (int i = 0; i < 4; i++)
            {
                GameObject bx = SpawnModel(i == 3 ? "Bookshelf" : "MetalCrate", boxPos[i], Quaternion.identity, Vector3.one * 0.75f, mats);
                bx.name = $"RangeStorage_{i + 1}"; AddBoxColliderToBounds(bx, false, 0.08f);
                bx.AddComponent<Stage72ShootingNode>().ConfigureNode(ctrl, ShootingRole.SearchBox, i, bNames[i], bNames[i]);
            }

            KeyItem k1 = SpawnThemedKey(Stage72ShootingController.Key1Id, "Range Panel Key", "Dropped from Control Panel drawer.",
                new Vector3(-1.75f, 0.85f, 0.75f), mats, "KeyMetal", Palette.KeyGold);
            KeyItem k2 = SpawnThemedKey(Stage72ShootingController.Key2Id, "Equipment Steel Key", "Found inside Metal Equipment Cabinet.",
                new Vector3(2.15f, 0.95f, 0.4f), mats, "SilverChrome", Palette.KeySilver);
            ctrl.ConfigureRange(targetTrs, k1, k2);

            var locker = CreateMultiKeyholeLocker(72, "Stage72_MasterLocker", new Vector3(2.45f, 0f, 2.0f), -135f, mats,
                "LockerSteel", "BookRed", PuzzleType.TwoKeys, new[] { Stage72ShootingController.Key1Id, Stage72ShootingController.Key2Id },
                new[] { "Upper Steel Lock", "Lower Steel Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage72_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 73 – THE MAD SCIENTIST
        // -------------------------------------------------------------------
        private static void BuildStage73Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(73, Palette.LabEmerald, 1.3f, 45f, -25f,
                "Stage73_Floor", "Stage73_Wall", "Stage73_Ceiling", "Stage73_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(73, "The Mad Scientist", "Solve blackboard code 5837 and mix Blue -> Green -> Red bottles.");

            var ctrl = new GameObject("Stage73_ScientistController").AddComponent<Stage73ScientistController>();
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(0f, 0f, 1.25f), Quaternion.identity, new Vector3(1.5f, 1f, 0.9f), mats));

            GameObject board = SpawnModel("BlackboardFrame", new Vector3(-0.95f, 0f, 3.28f), Quaternion.identity, Vector3.one, mats);
            board.name = "MathBlackboard"; AddBoxColliderToBounds(board, false, 0.08f);
            board.AddComponent<Stage73ScientistNode>().ConfigureSciNode(ctrl, ScientistRole.BlackboardEquations,
                "Math Equations Board", "A=2+3 | B=4x2 | C=9-6 | D=7+0 -> 5837");

            GameObject rack = SpawnModel("LabBeakerRack", new Vector3(0.45f, 0.80f, 1.25f), Quaternion.identity, Vector3.one, mats);
            rack.name = "ExperimentBeaker"; AddBoxColliderToBounds(rack, false, 0.08f);
            rack.AddComponent<Stage73ScientistNode>().ConfigureSciNode(ctrl, ScientistRole.ExperimentBeaker,
                "Bio-Experiment Chamber", "Mix Cobalt Blue -> Emerald Green -> Crimson Red.");

            Color[] bCols = { Palette.LabEmerald, Palette.BookRed, Palette.WireBlue };
            for (int i = 0; i < 3; i++)
            {
                SpawnCollectibleItem("ChemBottle", Stage73ScientistController.BottleIds[i], Stage73ScientistController.BottleNames[i],
                    $"Lab Reagent ({i + 1}/3)", new Vector3(-0.55f + i * 0.35f, 0.84f, 1.15f), mats, bCols[i]);
            }

            KeyItem k1 = SpawnThemedKey(Stage73ScientistController.Key1Id, "Bio-Lab Key #1", "Equation compartment key.",
                new Vector3(-1.3f, 0.95f, 2.75f), mats, "HoloCyan", Palette.HoloCyan);
            KeyItem k2 = SpawnThemedKey(Stage73ScientistController.Key2Id, "Chemical Elixir Key #2", "Synthesized inside experiment chamber.",
                new Vector3(0.45f, 1.05f, 1.45f), mats, "KeyMetal", Palette.KeyGold);
            ctrl.ConfigureLab(k1, k2, rack.GetComponentInChildren<Renderer>());

            var locker = CreateMultiKeyholeLocker(73, "Stage73_MasterLocker", new Vector3(2.45f, 0f, 2.1f), -135f, mats,
                "VaultSteel", "HoloCyan", PuzzleType.TwoKeys, new[] { Stage73ScientistController.Key1Id, Stage73ScientistController.Key2Id },
                new[] { "Cryo Keyhole #1", "Bio Keyhole #2" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage73_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 74 – THE TEMPLE TRAP
        // -------------------------------------------------------------------
        private static void BuildStage74Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(74, Palette.TempleGold, 1.25f, 45f, 20f,
                "Stage74_Floor", "Stage74_Wall", "Stage74_Ceiling", "Stage74_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(74, "The Temple Trap", "Walk all 12 engraved floor tiles in serpent order and rotate the statue to 180°.");

            var ctrl = new GameObject("Stage74_TempleTrapController").AddComponent<Stage74TempleTrapController>();
            SpawnNoteClue(new Vector3(-2.3f, 1.55f, 3.32f), Quaternion.Euler(90f, 180f, 0f), "TempleWallCarving",
                "Serpent Tile Carving", "WALK: 1-2-3 -> 6-5-4 -> 7-8-9 -> 12-11-10", "Carved Wall Path: Walk 1->2->3->6->5->4->7->8->9->12->11->10.", mats);

            var tileNodes = new Stage74TempleTrapNode[12];
            for (int i = 0; i < 12; i++)
            {
                int col = i % 3;
                int row = i / 3;
                GameObject tile = SpawnModel("FloorTile", new Vector3(-0.9f + col * 0.9f, 0.02f, -0.5f + row * 0.9f), Quaternion.identity, Vector3.one * 0.85f, mats);
                tile.name = $"TempleTile_{i + 1}"; AddBoxColliderToBounds(tile, false, 0.04f);
                tileNodes[i] = tile.AddComponent<Stage74TempleTrapNode>();
                tileNodes[i].ConfigureTempleNode(ctrl, TempleTrapRole.FloorTile, i, $"Sacred Tile #{i + 1}", $"Engraved Tile #{i + 1}", tile.GetComponentInChildren<Renderer>());
            }

            GameObject statue = SpawnModel("GuardianStatue", new Vector3(-2.25f, 0f, 2.15f), Quaternion.identity, Vector3.one, mats);
            statue.name = "ShadowStoneStatue"; AddBoxColliderToBounds(statue, false, 0.08f);
            statue.AddComponent<Stage74TempleTrapNode>().ConfigureTempleNode(ctrl, TempleTrapRole.RotatingStatue, 0,
                "Ancient Stone Statue", "Rotate until shadow matches 180°.");

            KeyItem k1 = SpawnThemedKey(Stage74TempleTrapController.Key1Id, "Sun Tile Key", "Raised from center temple stone.",
                new Vector3(0f, 0.65f, 2.8f), mats, "GoldAccent", Palette.KeyGold);
            KeyItem k2 = SpawnThemedKey(Stage74TempleTrapController.Key2Id, "Shadow Statue Key", "Unlocked behind rotating statue.",
                new Vector3(-2.25f, 0.85f, 2.6f), mats, "MuseumSandstone", Palette.KeyBrass);
            ctrl.ConfigureTemple(tileNodes, statue.transform, k1, k2);

            var locker = CreateMultiKeyholeLocker(74, "Stage74_MasterLocker", new Vector3(2.45f, 0f, 2.0f), -135f, mats,
                "MuseumSandstone", "GoldAccent", PuzzleType.TwoKeys, new[] { Stage74TempleTrapController.Key1Id, Stage74TempleTrapController.Key2Id },
                new[] { "Left Stone Keyhole", "Right Stone Keyhole" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage74_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 75 – THE PIRATE'S TREASURE
        // -------------------------------------------------------------------
        private static void BuildStage75Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(75, Palette.PirateRum, 1.3f, 44f, -25f,
                "Stage75_Floor", "Stage75_Wall", "Stage75_Ceiling", "Stage75_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(75, "The Pirate's Treasure", "Collect 4 torn map scraps, lift the loose plank, and fire cannon Anchor -> Compass -> Crown.");

            var ctrl = new GameObject("Stage75_PirateController").AddComponent<Stage75PirateController>();

            GameObject chest = SpawnModel("TreasureChest", new Vector3(-2.45f, 0f, 1.9f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(chest);
            GameObject navTbl = SpawnModel("WoodenTable", new Vector3(-1.35f, 0f, 0.7f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(navTbl);
            GameObject mapTbl = SpawnModel("ClueNote", new Vector3(-1.35f, 0.80f, 0.7f), Quaternion.identity, Vector3.one * 1.4f, mats);
            mapTbl.name = "NavigationMapTable"; AddBoxColliderToBounds(mapTbl, false, 0.08f);
            mapTbl.AddComponent<Stage75PirateNode>().ConfigurePirateNode(ctrl, PirateRole.MapTable, 0, "Navigation Table", "Assemble the 4 torn map pieces.");

            Vector3[] piecePos = { new(-2.45f, 0.65f, 1.9f), new(-1.7f, 0.82f, 0.7f), new(-2.55f, 0.35f, -1.5f), new(1.85f, 0.35f, -1.4f) };
            for (int i = 0; i < 4; i++)
                SpawnCollectibleItem("ClueNote", Stage75PirateController.MapPieceIds[i], $"Map Scrap #{i + 1}", "Torn treasure chart scrap.", piecePos[i], mats, Palette.BrassHighlight);

            GameObject plank = SpawnModel("FloorTile", new Vector3(-0.3f, 0.03f, 1.55f), Quaternion.identity, Vector3.one, mats);
            plank.name = "LooseFloorPlank"; AddBoxColliderToBounds(plank, false, 0.06f);
            plank.AddComponent<Stage75PirateNode>().ConfigurePirateNode(ctrl, PirateRole.SecretFloorPlank, 0, "Loose Floorboard", "Lifts once map is assembled.");

            GameObject cannon = SpawnModel("PirateCannon", new Vector3(0.45f, 0f, 0.25f), Quaternion.identity, Vector3.one, mats);
            cannon.name = "DeckCannon"; AddBoxColliderToBounds(cannon, false, 0.08f);
            cannon.AddComponent<Stage75PirateNode>().ConfigurePirateNode(ctrl, PirateRole.PirateCannon, 0, "Pirate Cannon", "Aim & Fire!");

            for (int t = 0; t < 3; t++)
            {
                GameObject tg = SpawnModel("ShootingTarget", new Vector3(-0.4f + t * 0.9f, 0.3f, 3.0f), Quaternion.identity, Vector3.one * 0.85f, mats);
                tg.name = $"PirateTarget_{Stage75PirateController.TargetNames[t]}"; AddBoxColliderToBounds(tg, false, 0.08f);
                tg.AddComponent<Stage75PirateNode>().ConfigurePirateNode(ctrl, PirateRole.HangingTarget, t, Stage75PirateController.TargetNames[t], $"Shoot {Stage75PirateController.TargetNames[t]} target.");
            }

            KeyItem k1 = SpawnThemedKey(Stage75PirateController.Key1Id, "Captain Plank Key", "Beneath the loose cabin plank.",
                new Vector3(-0.3f, 0.28f, 1.55f), mats, "GoldAccent", Palette.KeyGold);
            KeyItem k2 = SpawnThemedKey(Stage75PirateController.Key2Id, "Cannonball Treasury Key", "Reward from sinking all 3 targets.",
                new Vector3(0.5f, 0.85f, 2.75f), mats, "BrassAccent", Palette.KeyBrass);
            ctrl.ConfigurePirate(cannon.transform, k1, k2);

            var locker = CreateMultiKeyholeLocker(75, "Stage75_MasterLocker", new Vector3(2.45f, 0f, 2.0f), -135f, mats,
                "WoodPrimary", "GoldAccent", PuzzleType.TwoKeys, new[] { Stage75PirateController.Key1Id, Stage75PirateController.Key2Id },
                new[] { "Port Gold Keyhole", "Starboard Gold Keyhole" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage75_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 76 – THE MAGICIAN'S ROOM
        // -------------------------------------------------------------------
        private static void BuildStage76Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(76, Palette.MagicianPlum, 1.25f, 45f, 20f,
                "Stage76_Floor", "Stage76_Wall", "Stage76_Ceiling", "Stage76_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(76, "The Magician's Room", "Find the Queen after card shuffle and track the key across 3 magic hat boxes.");

            var ctrl = new GameObject("Stage76_MagicianController").AddComponent<Stage76MagicianController>();
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-1.55f, 0f, 0.75f), Quaternion.identity, Vector3.one, mats));
            GameObject cardTbl = SpawnModel("ClueNote", new Vector3(-1.55f, 0.80f, 0.75f), Quaternion.identity, Vector3.one * 1.3f, mats);
            cardTbl.name = "CardTrickDeck"; AddBoxColliderToBounds(cardTbl, false, 0.08f);
            cardTbl.AddComponent<Stage76MagicianNode>().ConfigureMagicNode(ctrl, MagicianRole.CardTable, 0, "5-Card Deck", "Play Card Memory Challenge.");

            var boxes = new Transform[3];
            for (int b = 0; b < 3; b++)
            {
                GameObject bx = SpawnModel("MagicianHatBox", new Vector3(-0.9f + b * 0.9f, 0f, 2.55f), Quaternion.identity, Vector3.one, mats);
                bx.name = $"MagicHatBox_{b + 1}"; AddBoxColliderToBounds(bx, false, 0.08f);
                bx.AddComponent<Stage76MagicianNode>().ConfigureMagicNode(ctrl, MagicianRole.MagicBox, b, $"Magic Box #{b + 1}", $"Shell Game Box #{b + 1}");
                boxes[b] = bx.transform;
            }

            KeyItem k1 = SpawnThemedKey(Stage76MagicianController.Key1Id, "Velvet Card Key", "Revealed in velvet drawer after Queen trick.",
                new Vector3(-1.55f, 0.95f, 1.1f), mats, "VelvetCurtain", Palette.CrystalMagenta);
            KeyItem k2 = SpawnThemedKey(Stage76MagicianController.Key2Id, "Top-Hat Magic Key", "Found inside winning Box #3.",
                new Vector3(0.9f, 0.75f, 2.55f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureMagician(boxes, k1, k2);

            var locker = CreateMultiKeyholeLocker(76, "Stage76_MasterLocker", new Vector3(2.45f, 0f, 2.0f), -135f, mats,
                "VelvetCurtain", "GoldAccent", PuzzleType.TwoKeys, new[] { Stage76MagicianController.Key1Id, Stage76MagicianController.Key2Id },
                new[] { "Top Magic Lock", "Lower Magic Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage76_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 77 – THE LAST RAILWAY
        // -------------------------------------------------------------------
        private static void BuildStage77Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(77, Palette.RailwayRust, 1.25f, 45f, -20f,
                "Stage77_Floor", "Stage77_Wall", "Stage77_Ceiling", "Stage77_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(77, "The Last Railway", "Align signals GREEN-AMBER-GREEN-RED and open missing Express Carriage #30.");

            var ctrl = new GameObject("Stage77_RailwayController").AddComponent<Stage77RailwayController>();
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.7f), Quaternion.identity, Vector3.one, mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.7f), Quaternion.identity, "RailwayTimetable",
                "Station Timetable", "SIGNALS: G - A - G - R\nTRAIN NUMBERS: 2, 6, 12, 20, ?, 42", "Signal Chart: GREEN-AMBER-GREEN-RED; Next Car = 30.", mats);

            for (int s = 0; s < 4; s++)
            {
                GameObject sw = SpawnModel("WallSwitch", new Vector3(-1.35f + s * 0.48f, 1.1f, 2.65f), Quaternion.identity, Vector3.one, mats);
                sw.name = $"SignalSwitch_{s + 1}"; AddBoxColliderToBounds(sw, false, 0.08f);
                sw.AddComponent<Stage77RailwayNode>().ConfigureRailNode(ctrl, RailwayRole.SignalSwitch, s, $"Signal Lever #{s + 1}", "Cycles RED -> AMBER -> GREEN");
            }

            int[] cars = { 24, 28, 30, 36 };
            for (int c = 0; c < cars.Length; c++)
            {
                GameObject tr = SpawnModel("TrainLocomotive", new Vector3(-0.3f + c * 0.68f, 0f, 1.65f), Quaternion.identity, Vector3.one, mats);
                tr.name = $"TrainCar_{cars[c]}"; AddBoxColliderToBounds(tr, false, 0.08f);
                tr.AddComponent<Stage77RailwayNode>().ConfigureRailNode(ctrl, RailwayRole.TrainCarriage, cars[c], $"Train Car #{cars[c]}", $"Express Compartment #{cars[c]}");
            }

            KeyItem k1 = SpawnThemedKey(Stage77RailwayController.Key1Id, "Signalman Brass Key", "Released by signal gantry.",
                new Vector3(-0.6f, 0.95f, 2.4f), mats, "BrassAccent", Palette.KeyBrass);
            KeyItem k2 = SpawnThemedKey(Stage77RailwayController.Key2Id, "Carriage #30 Key", "Found inside Express Carriage #30.",
                new Vector3(1.06f, 0.55f, 1.65f), mats, "SilverChrome", Palette.KeySilver);
            ctrl.ConfigureRailway(k1, k2);

            var locker = CreateMultiKeyholeLocker(77, "Stage77_MasterLocker", new Vector3(2.45f, 0f, 2.0f), -135f, mats,
                "LockerSteel", "BrassAccent", PuzzleType.TwoKeys, new[] { Stage77RailwayController.Key1Id, Stage77RailwayController.Key2Id },
                new[] { "Signal Keyhole", "Carriage Keyhole" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage77_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 78 – THE MUSEUM HEIST
        // -------------------------------------------------------------------
        private static void BuildStage78Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(78, Palette.MuseumSandstone, 1.3f, 45f, 25f,
                "Stage78_Floor", "Stage78_Wall", "Stage78_Ceiling", "Stage78_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(78, "The Museum Heist", "Bounce the security laser to open the glass case and certify original Painting #2.");

            var ctrl = new GameObject("Stage78_MuseumHeistController").AddComponent<Stage78MuseumHeistController>();
            AddBoxColliderToBounds(SpawnModel("LaserEmitter", new Vector3(-2.1f, 1.0f, 2.2f), Quaternion.identity, Vector3.one, mats));
            AddBoxColliderToBounds(SpawnModel("LaserReceiver", new Vector3(2.0f, 1.0f, 2.2f), Quaternion.identity, Vector3.one, mats));

            var mirrors = new Transform[2];
            for (int m = 0; m < 2; m++)
            {
                GameObject mir = SpawnModel("LaserMirrorStand", new Vector3(-0.6f + m * 1.2f, 0f, 2.2f), Quaternion.identity, Vector3.one, mats);
                mir.name = $"LaserMirror_{m + 1}"; AddBoxColliderToBounds(mir, false, 0.08f);
                mir.AddComponent<Stage78MuseumHeistNode>().ConfigureHeistNode(ctrl, HeistRole.LaserMirror, m, $"Security Mirror #{m + 1}", "Rotate +45°");
                mirrors[m] = mir.transform;
            }

            var lr = new GameObject("HeistLaserBeam").AddComponent<LineRenderer>();
            lr.startWidth = 0.04f; lr.endWidth = 0.04f;
            lr.sharedMaterial = mats["FlameGlow"];

            Transform authFrame = null;
            for (int p = 0; p < 5; p++)
            {
                GameObject fr = SpawnModel("FramedPicture", new Vector3(-2.0f + p * 1.0f, 1.65f, 3.28f), Quaternion.identity, Vector3.one * 0.85f, mats);
                fr.name = $"MuseumPainting_{p + 1}"; AddBoxColliderToBounds(fr, false, 0.08f);
                fr.AddComponent<Stage78MuseumHeistNode>().ConfigureHeistNode(ctrl, HeistRole.GalleryPainting, p,
                    p == 1 ? "Painting #2 (A. Valmont 1907)" : $"Painting #{p + 1}", p == 1 ? "Authentic Oil Stamp: A. Valmont 1907" : "Suspected copy.");
                if (p == 1) authFrame = fr.transform;
            }

            KeyItem k1 = SpawnThemedKey(Stage78MuseumHeistController.Key1Id, "Glass Case Key", "Inside deactivated museum glass display.",
                new Vector3(2.0f, 1.15f, 1.95f), mats, "HoloCyan", Palette.HoloCyan);
            KeyItem k2 = SpawnThemedKey(Stage78MuseumHeistController.Key2Id, "Curator Vault Key", "Behind authentic Painting #2.",
                new Vector3(-1.0f, 1.45f, 3.05f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureHeist(mirrors, authFrame, k1, k2, lr);

            var locker = CreateMultiKeyholeLocker(78, "Stage78_MasterLocker", new Vector3(2.55f, 0f, 1.35f), -130f, mats,
                "VaultSteel", "GoldAccent", PuzzleType.TwoKeys, new[] { Stage78MuseumHeistController.Key1Id, Stage78MuseumHeistController.Key2Id },
                new[] { "Security Keyhole #1", "Curator Keyhole #2" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage78_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 79 – THE SUBMARINE ESCAPE
        // -------------------------------------------------------------------
        private static void BuildStage79Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(79, Palette.SubmarineNavy, 1.25f, 45f, -20f,
                "Stage79_Floor", "Stage79_Wall", "Stage79_Ceiling", "Stage79_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(79, "The Submarine Escape", "Align all 4 ballast pipes and enter O2/Timer emergency code 6524.");

            var ctrl = new GameObject("Stage79_SubmarineController").AddComponent<Stage79SubmarineController>();
            AddBoxColliderToBounds(SpawnModel("SubmarinePeriscope", new Vector3(-2.3f, 0f, 2.25f), Quaternion.identity, Vector3.one, mats));
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.7f), Quaternion.identity, Vector3.one, mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.7f), Quaternion.identity, "SubMaintenanceNote",
                "Submarine Log", "O2: 84 - 19 = 65\nDEPTH: 12 x 2 = 24\nCODE: 6524", "Emergency Code = 6524.", mats);

            var pipes = new Transform[4];
            for (int p = 0; p < 4; p++)
            {
                GameObject pp = SpawnModel("PipeValve", new Vector3(-1.05f + p * 0.7f, 1.05f, 2.65f), Quaternion.identity, Vector3.one, mats);
                pp.name = $"SubPipe_{p + 1}"; AddBoxColliderToBounds(pp, false, 0.08f);
                pp.AddComponent<Stage79SubmarineNode>().ConfigureSubNode(ctrl, SubmarineRole.PipeSegment, p, $"Ballast Pipe #{p + 1}", "Rotates 0° / 90°");
                pipes[p] = pp.transform;
            }

            GameObject em = SpawnModel("BrakeConsole", new Vector3(-1.2f, 0f, 1.55f), Quaternion.identity, Vector3.one, mats);
            em.name = "O2EmergencyPanel"; AddBoxColliderToBounds(em, false, 0.08f);
            em.AddComponent<Stage79SubmarineNode>().ConfigureSubNode(ctrl, SubmarineRole.EmergencyConsole, 0, "Oxygen Emergency Panel", "Enter 4-digit O2/Depth code.");

            KeyItem k1 = SpawnThemedKey(Stage79SubmarineController.Key1Id, "Bilge Hatch Key", "Ejected after ballast pipe link.",
                new Vector3(0.4f, 0.85f, 2.35f), mats, "WireBlue", Palette.CyberNeon);
            KeyItem k2 = SpawnThemedKey(Stage79SubmarineController.Key2Id, "Emergency Control Key", "Released by O2 emergency console.",
                new Vector3(-1.2f, 0.95f, 1.55f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureSubmarine(pipes, k1, k2);

            var locker = CreateMultiKeyholeLocker(79, "Stage79_MasterLocker", new Vector3(2.45f, 0f, 1.95f), -135f, mats,
                "VaultSteel", "HoloCyan", PuzzleType.TwoKeys, new[] { Stage79SubmarineController.Key1Id, Stage79SubmarineController.Key2Id },
                new[] { "Port Hatch Lock", "Starboard Hatch Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage79_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 80 – THE DOUBLE VAULT
        // -------------------------------------------------------------------
        private static void BuildStage80Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(80, Palette.VaultSteel, 1.3f, 45f, 20f,
                "Stage80_Floor", "Stage80_Wall", "Stage80_Ceiling", "Stage80_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(80, "The Double Vault", "Combine Clock (09) & Calendar (18) formula = 0945, and guide the ball across the maze.");

            var ctrl = new GameObject("Stage80_DoubleVaultController").AddComponent<Stage80DoubleVaultController>();
            SpawnModel("WallClock", new Vector3(-1.55f, 2.15f, 3.35f), Quaternion.identity, Vector3.one * 1.15f, mats);
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, Vector3.one, mats));
            GameObject calc = SpawnModel("BrakeConsole", new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, Vector3.one * 0.75f, mats);
            calc.name = "VaultCalculator"; AddBoxColliderToBounds(calc, false, 0.08f);
            calc.AddComponent<Stage80DoubleVaultNode>().ConfigureDoubleNode(ctrl, DoubleVaultRole.CalculatorPanel, "Vault Calculator", "Clock(09) | Formula:(9x3)+18 = 45 -> 0945");

            GameObject mazeBox = SpawnModel("MazeBox", new Vector3(0f, 0.75f, 2.15f), Quaternion.identity, Vector3.one, mats);
            mazeBox.name = "GlassBallMaze"; AddBoxColliderToBounds(mazeBox, false, 0.08f);
            mazeBox.AddComponent<Stage80DoubleVaultNode>().ConfigureDoubleNode(ctrl, DoubleVaultRole.BallMazePad, "3D Ball Maze", "Use N/S/W/E buttons to reach (3,3).");
            GameObject ball = SpawnModel("WeightMetalBall", new Vector3(-0.3f, 0.85f, 1.85f), Quaternion.identity, Vector3.one * 0.55f, mats);

            KeyItem k1 = SpawnThemedKey(Stage80DoubleVaultController.Key1Id, "Chrono Vault Key", "Calculated from Clock & Calendar.",
                new Vector3(-1.65f, 0.95f, 0.75f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k2 = SpawnThemedKey(Stage80DoubleVaultController.Key2Id, "Gyro Maze Key", "Unlocked at Ball Maze Goal (3,3).",
                new Vector3(0.45f, 0.95f, 2.25f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureDoubleVault(ball.transform, k1, k2);

            var locker = CreateMultiKeyholeLocker(80, "Stage80_MasterLocker", new Vector3(2.45f, 0f, 1.95f), -135f, mats,
                "VaultSteel", "GoldAccent", PuzzleType.TwoKeys, new[] { Stage80DoubleVaultController.Key1Id, Stage80DoubleVaultController.Key2Id },
                new[] { "Outer Vault Lock", "Inner Vault Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage80_Room.unity");
        }
    }
}
