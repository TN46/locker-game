using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MysteryRoomPuzzle.Editor
{
    public static partial class MysteryRoomSceneBuilder
    {
        // -------------------------------------------------------------------
        // STAGE 81 – THE THREE HAUNTED DOORS (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage81Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(81, Palette.CathedralViolet, 1.1f, 44f, -25f,
                "Stage81_Floor", "Stage81_Wall", "Stage81_Ceiling", "Stage81_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(81, "Three Haunted Doors", "Snuff 5 candles 3->1->5->2->4, pick mirror door 317, and seal the ghost shadow.");

            var ctrl = new GameObject("Stage81_HauntedController").AddComponent<Stage81HauntedController>();
            AddBoxColliderToBounds(SpawnModel("WallMirror", new Vector3(-2.35f, 1.35f, 2.95f), Quaternion.identity, Vector3.one, mats));
            SpawnNoteClue(new Vector3(-2.35f, 0.95f, 2.55f), Quaternion.Euler(90f, 180f, 0f), "MirrorClue81", "Mirrored Door", "MIRROR: 713 -> REVERSE", "True Door = 317.", mats);

            var flames = new GameObject[5];
            for (int i = 0; i < 5; i++)
            {
                GameObject c = SpawnModel("Candle", new Vector3(-1.2f + i * 0.6f, 0.85f, 1.35f), Quaternion.identity, Vector3.one, mats);
                c.name = $"HauntedCandle_{i + 1}"; AddBoxColliderToBounds(c, false, 0.08f);
                c.AddComponent<Stage81HauntedNode>().ConfigureHauntedNode(ctrl, HauntedRole.Candle, i, $"Candle #{i + 1}", "Order: 3 -> 1 -> 5 -> 2 -> 4");
                flames[i] = SpawnModel("CandleFlame", new Vector3(-1.2f + i * 0.6f, 1.12f, 1.35f), Quaternion.identity, Vector3.one * 0.7f, mats);
            }

            int[] dNums = { 137, 317, 713 };
            for (int d = 0; d < 3; d++)
            {
                GameObject dr = SpawnModel("SecurityDoor", new Vector3(-1.1f + d * 1.1f, 0f, 3.25f), Quaternion.identity, Vector3.one * 0.85f, mats);
                dr.name = $"HauntedDoor_{dNums[d]}"; AddBoxColliderToBounds(dr, false, 0.08f);
                dr.AddComponent<Stage81HauntedNode>().ConfigureHauntedNode(ctrl, HauntedRole.HauntedDoor, dNums[d], $"Door #{dNums[d]}", "Check mirror '713'.");
            }

            GameObject ghost = SpawnModel("ShadowCreature", new Vector3(0f, 0f, 2.25f), Quaternion.identity, Vector3.one, mats);
            GameObject sw = SpawnModel("WallSwitch", new Vector3(-2.55f, 1.25f, 0.8f), Quaternion.identity, Vector3.one, mats);
            sw.name = "GhostSealSwitch"; AddBoxColliderToBounds(sw, false, 0.08f);
            sw.AddComponent<Stage81HauntedNode>().ConfigureHauntedNode(ctrl, HauntedRole.GhostSwitch, 0, "Ghost Seal Switch", "Trigger while ghost is over center seal.");

            KeyItem k1 = SpawnThemedKey(Stage81HauntedController.Key1Id, "Candlelight Key", "Hidden in candle shrine.", new Vector3(0f, 0.9f, 1.6f), mats, "BrassAccent", Palette.KeyBrass);
            KeyItem k2 = SpawnThemedKey(Stage81HauntedController.Key2Id, "Mirror Door #317 Key", "Behind Haunted Door #317.", new Vector3(0f, 0.75f, 2.85f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage81HauntedController.Key3Id, "Ghost Seal Key", "Dropped when shadow was banished.", new Vector3(-2.15f, 0.95f, 0.8f), mats, "HoloCyan", Palette.HoloCyan);
            ctrl.ConfigureHaunted(flames, ghost.transform, k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(81, "Stage81_MasterLocker", new Vector3(2.45f, 0f, 1.85f), -135f, mats,
                "WoodDark", "VelvetCurtain", PuzzleType.ThreeKeys,
                new[] { Stage81HauntedController.Key1Id, Stage81HauntedController.Key2Id, Stage81HauntedController.Key3Id },
                new[] { "Top Soul Lock", "Mid Mirror Lock", "Low Shadow Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage81_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 82 – THE TARGET MASTER (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage82Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(82, Palette.RangeSteel, 1.3f, 45f, 20f,
                "Stage82_Floor", "Stage82_Wall", "Stage82_Ceiling", "Stage82_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(82, "The Target Master", "Shoot STAR, shoot math 3->6->8, and align mirrors 45° & 135°.");

            var ctrl = new GameObject("Stage82_TargetMasterController").AddComponent<Stage82TargetMasterController>();
            string[] syms = { "STAR (Target)", "SKULL", "SHIELD" };
            for (int s = 0; s < 3; s++)
            {
                GameObject tg = SpawnModel("ShootingTarget", new Vector3(-1.8f + s * 0.8f, 0f, 2.95f), Quaternion.identity, Vector3.one * 0.9f, mats);
                tg.name = $"SymTarget_{s}"; AddBoxColliderToBounds(tg, false, 0.08f);
                tg.AddComponent<Stage82TargetMasterNode>().ConfigureTargetNode(ctrl, TargetMasterRole.SymbolTarget, s, syms[s], syms[s]);
            }
            int[] mVals = { 3, 6, 8 };
            for (int m = 0; m < 3; m++)
            {
                GameObject tg = SpawnModel("ShootingTarget", new Vector3(0.75f + m * 0.7f, 0f, 2.95f), Quaternion.identity, Vector3.one * 0.9f, mats);
                tg.name = $"MathTarget_{mVals[m]}"; AddBoxColliderToBounds(tg, false, 0.08f);
                tg.AddComponent<Stage82TargetMasterNode>().ConfigureTargetNode(ctrl, TargetMasterRole.MathTarget, mVals[m], $"Math #{mVals[m]}", $"Target #{mVals[m]}");
            }
            for (int r = 0; r < 2; r++)
            {
                GameObject mir = SpawnModel("LaserMirrorStand", new Vector3(-0.6f + r * 1.2f, 0f, 1.45f), Quaternion.identity, Vector3.one, mats);
                mir.name = $"RangeMirror_{r + 1}"; AddBoxColliderToBounds(mir, false, 0.08f);
                mir.AddComponent<Stage82TargetMasterNode>().ConfigureTargetNode(ctrl, TargetMasterRole.LaserMirror, r, $"Mirror #{r + 1}", "Align 45° / 135°");
            }

            KeyItem k1 = SpawnThemedKey(Stage82TargetMasterController.Key1Id, "Star Shooter Key", "STAR target unlocked Key #1.", new Vector3(-1.8f, 0.95f, 2.5f), mats, "GoldAccent", Palette.KeyGold);
            KeyItem k2 = SpawnThemedKey(Stage82TargetMasterController.Key2Id, "Math Ballistics Key", "Drawer opened after 3-6-8.", new Vector3(1.1f, 0.95f, 2.5f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage82TargetMasterController.Key3Id, "Laser Sensor Key", "Sensor unlocked Key #3.", new Vector3(0.6f, 0.95f, 1.45f), mats, "HoloCyan", Palette.HoloCyan);
            ctrl.ConfigureTargetMaster(k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(82, "Stage82_MasterLocker", new Vector3(2.45f, 0f, 1.55f), -135f, mats,
                "VaultSteel", "HoloCyan", PuzzleType.ThreeKeys,
                new[] { Stage82TargetMasterController.Key1Id, Stage82TargetMasterController.Key2Id, Stage82TargetMasterController.Key3Id },
                new[] { "Target Lock #1", "Math Lock #2", "Laser Lock #3" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage82_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 83 – THE FOUR ANCIENT CLUES (3 Keys + Post-Key Combo 8392)
        // -------------------------------------------------------------------
        private static void BuildStage83Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(83, Palette.PharaohSand, 1.25f, 45f, -20f,
                "Stage83_Floor", "Stage83_Wall", "Stage83_Ceiling", "Stage83_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(83, "Four Ancient Clues", "Scroll -> Box (725) -> Book #4 -> Statue (West->East->North) -> 3 Keys + Combo 8392.");

            var locker = CreateMultiKeyholeLocker(83, "Stage83_MasterLocker", new Vector3(2.45f, 0f, 1.9f), -135f, mats,
                "MuseumSandstone", "GoldAccent", PuzzleType.ThreeKeys,
                new[] { Stage83ArchiveController.Key1Id, Stage83ArchiveController.Key2Id, Stage83ArchiveController.Key3Id },
                new[] { "Scroll Keyhole", "Tome Keyhole", "Statue Keyhole" },
                hasPostPassword: true, finalPwd: Stage83ArchiveController.FinalVaultCode, pwdPrompt: "FINAL ARCHIVE COMBO");

            var ctrl = new GameObject("Stage83_ArchiveController").AddComponent<Stage83ArchiveController>();
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, Vector3.one, mats));
            GameObject sc = SpawnModel("ClueNote", new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, Vector3.one * 1.4f, mats);
            sc.name = "AncientScroll"; AddBoxColliderToBounds(sc, false, 0.08f);
            sc.AddComponent<Stage83ArchiveNode>().ConfigureArchiveNode(ctrl, ArchiveRole.AncientScroll, "Ancient Scroll", "Decode Box #1 PIN: 725.");

            GameObject bx = SpawnModel("MetalCrate", new Vector3(-0.9f, 0f, 2.35f), Quaternion.identity, Vector3.one * 0.75f, mats);
            bx.name = "ArchiveBox1"; AddBoxColliderToBounds(bx, false, 0.08f);
            bx.AddComponent<Stage83ArchiveNode>().ConfigureArchiveNode(ctrl, ArchiveRole.LockedBox1, "Locked Box #1", "Needs Scroll Code 725.");

            GameObject bk = SpawnModel("Bookshelf", new Vector3(0.15f, 0f, 2.75f), Quaternion.identity, Vector3.one, mats);
            bk.name = "ArchiveBook4"; AddBoxColliderToBounds(bk, false, 0.08f);
            bk.AddComponent<Stage83ArchiveNode>().ConfigureArchiveNode(ctrl, ArchiveRole.BookshelfBook4, "Stone Bookshelf (Tome #4)", "Inspect Tome #4.");

            GameObject st = SpawnModel("GuardianStatue", new Vector3(1.25f, 0f, 2.45f), Quaternion.identity, Vector3.one * 0.9f, mats);
            st.name = "ArchiveStatue"; AddBoxColliderToBounds(st, false, 0.08f);
            st.AddComponent<Stage83ArchiveNode>().ConfigureArchiveNode(ctrl, ArchiveRole.StoneStatue, "Rune Statue", "Align West -> East -> North -> Reveals 8392.");

            KeyItem k1 = SpawnThemedKey(Stage83ArchiveController.Key1Id, "Scroll Box Key", "Inside Box #1.", new Vector3(-0.9f, 0.75f, 2.15f), mats, "BrassAccent", Palette.KeyBrass);
            KeyItem k2 = SpawnThemedKey(Stage83ArchiveController.Key2Id, "Bookshelf Relic Key", "Inside Tome #4 niche.", new Vector3(0.15f, 1.05f, 2.35f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage83ArchiveController.Key3Id, "Statue Seal Key", "Revealed by Rune Statue + Combo 8392.", new Vector3(1.25f, 1.05f, 2.05f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureArchive(k1, k2, k3, locker.GetComponentInChildren<PasswordLockController>());

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage83_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 84 – THE KEY MAKER (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage84Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(84, Palette.FlameOrange, 1.25f, 45f, 20f,
                "Stage84_Floor", "Stage84_Wall", "Stage84_Ceiling", "Stage84_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(84, "The Key Maker", "Align 3 metal fragments (0°), cast at 950°C, and hammer Tip -> Blade -> Bow.");

            var ctrl = new GameObject("Stage84_KeyMakerController").AddComponent<Stage84KeyMakerController>();
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-1.8f, 0f, 1.15f), Quaternion.identity, Vector3.one, mats));
            var frags = new Transform[3];
            for (int f = 0; f < 3; f++)
            {
                GameObject fg = SpawnModel("MetalRelic", new Vector3(-2.1f + f * 0.35f, 0.84f, 1.15f), Quaternion.identity, Vector3.one * 0.65f, mats);
                fg.name = $"MetalFrag_{f + 1}"; AddBoxColliderToBounds(fg, false, 0.06f);
                fg.AddComponent<Stage84KeyMakerNode>().ConfigureMakerNode(ctrl, KeyMakerRole.MetalFragment, f, $"Fragment #{f + 1}", "Rotate until 0°");
                frags[f] = fg.transform;
            }

            GameObject furn = SpawnModel("ArtifactPedestal", new Vector3(-0.35f, 0f, 2.75f), Quaternion.identity, Vector3.one, mats);
            furn.name = "ForgeTempDial"; AddBoxColliderToBounds(furn, false, 0.08f);
            furn.AddComponent<Stage84KeyMakerNode>().ConfigureMakerNode(ctrl, KeyMakerRole.FurnaceTemp, 0, "Furnace Heat Control", "Set to 950°C");

            GameObject mold = SpawnModel("MetalCrate", new Vector3(0.45f, 0f, 2.75f), Quaternion.identity, Vector3.one * 0.7f, mats);
            mold.name = "CastMoldBox"; AddBoxColliderToBounds(mold, false, 0.08f);
            mold.AddComponent<Stage84KeyMakerNode>().ConfigureMakerNode(ctrl, KeyMakerRole.PourMold, 0, "Molten Key Mold", "Pour at 950°C.");

            string[] zones = { "Anvil Tip", "Anvil Blade", "Anvil Bow" };
            for (int z = 0; z < 3; z++)
            {
                GameObject az = SpawnModel("BrakeConsole", new Vector3(1.1f + z * 0.45f, 0.65f, 1.75f), Quaternion.identity, Vector3.one * 0.55f, mats);
                az.name = $"AnvilZone_{z}"; AddBoxColliderToBounds(az, false, 0.06f);
                az.AddComponent<Stage84KeyMakerNode>().ConfigureMakerNode(ctrl, KeyMakerRole.AnvilHammer, z, zones[z], "Hammer Tip -> Blade -> Bow");
            }

            KeyItem k1 = SpawnThemedKey(Stage84KeyMakerController.Key1Id, "Assembled Fragment Key", "Aligned fragments key.", new Vector3(-1.8f, 1.0f, 0.9f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k2 = SpawnThemedKey(Stage84KeyMakerController.Key2Id, "Cast Iron Mold Key", "Cooled 950°C mold key.", new Vector3(0.45f, 0.85f, 2.4f), mats, "BrassAccent", Palette.KeyBrass);
            KeyItem k3 = SpawnThemedKey(Stage84KeyMakerController.Key3Id, "Hand-Forged Anvil Key", "Hammered Tip-Blade-Bow.", new Vector3(1.45f, 0.95f, 1.55f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureKeyMaker(frags, k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(84, "Stage84_MasterLocker", new Vector3(2.45f, 0f, 2.0f), -135f, mats,
                "VaultSteel", "BrassAccent", PuzzleType.ThreeKeys,
                new[] { Stage84KeyMakerController.Key1Id, Stage84KeyMakerController.Key2Id, Stage84KeyMakerController.Key3Id },
                new[] { "Frag Keyhole", "Cast Keyhole", "Forged Keyhole" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage84_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 85 – THE MATHEMATICS LAB (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage85Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(85, Palette.CyberNeon, 1.3f, 45f, -25f,
                "Stage85_Floor", "Stage85_Wall", "Stage85_Ceiling", "Stage85_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(85, "The Mathematics Lab", "Solve 3-step equation (z=28), Fibonacci missing term (8), and balance 18kg.");

            var ctrl = new GameObject("Stage85_MathLabController").AddComponent<Stage85MathLabController>();
            GameObject wb = SpawnModel("BlackboardFrame", new Vector3(-1.35f, 0f, 3.25f), Quaternion.identity, Vector3.one, mats);
            wb.name = "MathWhiteboard"; AddBoxColliderToBounds(wb, false, 0.08f);
            wb.AddComponent<Stage85MathLabNode>().ConfigureMathNode(ctrl, MathLabRole.StepEquationBoard, "3-Step Whiteboard", "x=4 -> y=3x+2 -> z=2y=28.");

            GameObject term = SpawnModel("SpaceHoloConsole", new Vector3(0.15f, 0f, 2.95f), Quaternion.identity, Vector3.one * 0.85f, mats);
            term.name = "SequenceTerminal"; AddBoxColliderToBounds(term, false, 0.08f);
            term.AddComponent<Stage85MathLabNode>().ConfigureMathNode(ctrl, MathLabRole.SequenceTerminal, "Sequence Terminal", "1, 1, 2, 3, 5, ?, 13 (Ans: 8)");

            GameObject sc = SpawnModel("BalanceScaleBase", new Vector3(1.25f, 0f, 2.15f), Quaternion.identity, Vector3.one, mats);
            sc.name = "MathScale18"; AddBoxColliderToBounds(sc, false, 0.08f);
            sc.AddComponent<Stage85MathLabNode>().ConfigureMathNode(ctrl, MathLabRole.MechanicalScale, "Mechanical Scale", "Target Balance: 18kg");

            KeyItem k1 = SpawnThemedKey(Stage85MathLabController.Key1Id, "Equation Drawer Key", "Unlocked z=28.", new Vector3(-1.35f, 0.95f, 2.7f), mats, "HoloCyan", Palette.CyberNeon);
            KeyItem k2 = SpawnThemedKey(Stage85MathLabController.Key2Id, "Fibonacci Key", "Unlocked at ? = 8.", new Vector3(0.15f, 1.05f, 2.5f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage85MathLabController.Key3Id, "Equilibrium 18kg Key", "Balanced at 18kg.", new Vector3(1.25f, 0.85f, 1.95f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureMathLab(k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(85, "Stage85_MasterLocker", new Vector3(2.45f, 0f, 1.85f), -135f, mats,
                "VaultSteel", "HoloCyan", PuzzleType.ThreeKeys,
                new[] { Stage85MathLabController.Key1Id, Stage85MathLabController.Key2Id, Stage85MathLabController.Key3Id },
                new[] { "Equation Lock", "Sequence Lock", "Scale Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage85_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 86 – THE MECHANICAL NIGHTMARE (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage86Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(86, Palette.BrassAccent, 1.25f, 45f, 20f,
                "Stage86_Floor", "Stage86_Wall", "Stage86_Ceiling", "Stage86_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(86, "Mechanical Nightmare", "Collect & install 2 gears, sort Steel/Hazard bins, and pull levers 1 -> 2 -> 3.");

            var ctrl = new GameObject("Stage86_MechanicalController").AddComponent<Stage86MechanicalController>();
            SpawnCollectibleItem("StoneWheel", Stage86MechanicalController.MissingGearIds[0], "Drive Gear #1", "Heavy drive gear.", new Vector3(-2.35f, 0.35f, -1.35f), mats, Palette.BrassHighlight);
            SpawnCollectibleItem("StoneWheel", Stage86MechanicalController.MissingGearIds[1], "Idler Gear #2", "Precision idler gear.", new Vector3(2.15f, 0.35f, -1.35f), mats, Palette.BrassAccent);

            var gVis = new GameObject[2];
            for (int g = 0; g < 2; g++)
            {
                gVis[g] = SpawnModel("StoneWheel", new Vector3(-1.35f + g * 0.7f, 1.15f, 2.85f), Quaternion.Euler(90f, 0f, 0f), Vector3.one * 0.65f, mats);
                GameObject sock = SpawnModel("WallSwitch", new Vector3(-1.35f + g * 0.7f, 1.15f, 2.55f), Quaternion.identity, Vector3.one, mats);
                sock.name = $"GearSocket_{g + 1}"; AddBoxColliderToBounds(sock, false, 0.08f);
                sock.AddComponent<Stage86MechanicalNode>().ConfigureMechNode(ctrl, MechanicalRole.GearSocket, g, $"Gear Socket #{g + 1}", "Mount missing gear.");
            }

            AddBoxColliderToBounds(SpawnModel("ConveyorTrack", new Vector3(0.45f, 0f, 2.55f), Quaternion.identity, Vector3.one * 0.85f, mats));
            for (int b = 0; b < 2; b++)
            {
                GameObject bin = SpawnModel("MetalCrate", new Vector3(0.15f + b * 0.65f, 0f, 1.85f), Quaternion.identity, Vector3.one * 0.6f, mats);
                bin.name = $"SorterBin_{b + 1}"; AddBoxColliderToBounds(bin, false, 0.08f);
                bin.AddComponent<Stage86MechanicalNode>().ConfigureMechNode(ctrl, MechanicalRole.ConveyorSorter, b, b == 0 ? "Steel Bin #1" : "Hazard Bin #2", "Route item.");
            }

            for (int l = 0; l < 3; l++)
            {
                GameObject lv = SpawnModel("WallSwitch", new Vector3(-1.1f + l * 0.55f, 0.95f, 1.15f), Quaternion.identity, Vector3.one, mats);
                lv.name = $"TimedLever_{l + 1}"; AddBoxColliderToBounds(lv, false, 0.08f);
                lv.AddComponent<Stage86MechanicalNode>().ConfigureMechNode(ctrl, MechanicalRole.TimedLever, l, $"Industrial Lever #{l + 1}", "Pull #1 -> #2 -> #3");
            }

            KeyItem k1 = SpawnThemedKey(Stage86MechanicalController.Key1Id, "Gear Train Key", "Released by spinning gears.", new Vector3(-1.0f, 0.85f, 2.4f), mats, "BrassAccent", Palette.KeyBrass);
            KeyItem k2 = SpawnThemedKey(Stage86MechanicalController.Key2Id, "Conveyor Bin Key", "Dropped after crate sorting.", new Vector3(0.45f, 0.75f, 1.85f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage86MechanicalController.Key3Id, "Timing Piston Key", "Released by lever sequence.", new Vector3(-0.55f, 0.95f, 1.15f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureMechanical(gVis, k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(86, "Stage86_MasterLocker", new Vector3(2.45f, 0f, 1.95f), -135f, mats,
                "LockerSteel", "BrassAccent", PuzzleType.ThreeKeys,
                new[] { Stage86MechanicalController.Key1Id, Stage86MechanicalController.Key2Id, Stage86MechanicalController.Key3Id },
                new[] { "Gear Lock", "Conveyor Lock", "Lever Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage86_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 87 – THE CRAZY CARNIVAL (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage87Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(87, Palette.CrystalMagenta, 1.3f, 45f, -20f,
                "Stage87_Floor", "Stage87_Wall", "Stage87_Ceiling", "Stage87_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(87, "The Crazy Carnival", "Shoot RED & GOLD balloons, land Star & Crown rings, and stop Wheel at JACKPOT.");

            var ctrl = new GameObject("Stage87_CarnivalController").AddComponent<Stage87CarnivalController>();
            string[] bLbls = { "Red Balloon", "Gold Balloon", "Blue Balloon (Decoy)" };
            for (int b = 0; b < 3; b++)
            {
                GameObject bl = SpawnModel("CrystalCluster", new Vector3(-1.85f + b * 0.65f, 1.25f, 2.95f), Quaternion.identity, Vector3.one * 0.7f, mats);
                bl.name = $"CarnivalBalloon_{b}"; AddBoxColliderToBounds(bl, false, 0.08f);
                bl.AddComponent<Stage87CarnivalNode>().ConfigureCarnivalNode(ctrl, CrazyCarnivalRole.BalloonStand, b, bLbls[b], bLbls[b]);
            }

            string[] poles = { "Skull Pole (Decoy)", "Star Pole", "Crown Pole" };
            for (int p = 0; p < 3; p++)
            {
                GameObject pl = SpawnModel("ArtifactPedestal", new Vector3(0.45f + p * 0.65f, 0f, 2.65f), Quaternion.identity, Vector3.one * 0.75f, mats);
                pl.name = $"RingPole_{p}"; AddBoxColliderToBounds(pl, false, 0.08f);
                pl.AddComponent<Stage87CarnivalNode>().ConfigureCarnivalNode(ctrl, CrazyCarnivalRole.RingPole, p, poles[p], poles[p]);
            }

            GameObject wh = SpawnModel("StoneWheel", new Vector3(-1.55f, 1.35f, 1.35f), Quaternion.identity, Vector3.one, mats);
            wh.name = "CarnivalPrizeWheel"; AddBoxColliderToBounds(wh, false, 0.08f);
            wh.AddComponent<Stage87CarnivalNode>().ConfigureCarnivalNode(ctrl, CrazyCarnivalRole.PrizeWheel, 0, "Prize Wheel", "Stop when HUD reads JACKPOT.");

            KeyItem k1 = SpawnThemedKey(Stage87CarnivalController.Key1Id, "Balloon Prize Key", "Won at balloon booth.", new Vector3(-1.2f, 0.9f, 2.5f), mats, "BookRed", Palette.BookRed);
            KeyItem k2 = SpawnThemedKey(Stage87CarnivalController.Key2Id, "Ring-Toss Key", "Won on Star & Crown poles.", new Vector3(1.1f, 0.95f, 2.3f), mats, "HoloCyan", Palette.HoloCyan);
            KeyItem k3 = SpawnThemedKey(Stage87CarnivalController.Key3Id, "Jackpot Wheel Key", "Jackpot reward key.", new Vector3(-1.55f, 0.85f, 1.35f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureCarnival(wh.transform, k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(87, "Stage87_MasterLocker", new Vector3(2.45f, 0f, 1.85f), -135f, mats,
                "VelvetCurtain", "GoldAccent", PuzzleType.ThreeKeys,
                new[] { Stage87CarnivalController.Key1Id, Stage87CarnivalController.Key2Id, Stage87CarnivalController.Key3Id },
                new[] { "Red Prize Lock", "Ring Lock", "Jackpot Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage87_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 88 – THE SPACE MISSION (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage88Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(88, Palette.CyberNeon, 1.3f, 45f, 25f,
                "Stage88_Floor", "Stage88_Wall", "Stage88_Ceiling", "Stage88_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(88, "The Space Mission", "Order planets Earth->Mars->Saturn, dock Zero-G cores, and restore ship circuit 1-0-1.");

            var ctrl = new GameObject("Stage88_SpaceController").AddComponent<Stage88SpaceController>();
            AddBoxColliderToBounds(SpawnModel("SpaceHoloConsole", new Vector3(0f, 0f, 3.05f), Quaternion.identity, Vector3.one, mats));
            string[] pNames = { "Venus (Decoy)", "Earth (1st)", "Mars (2nd)", "Saturn (3rd)" };
            for (int p = 0; p < 4; p++)
            {
                GameObject pl = SpawnModel("WeightMetalBall", new Vector3(-1.35f + p * 0.7f, 1.25f, 2.55f), Quaternion.identity, Vector3.one * 0.7f, mats);
                pl.name = $"HoloPlanet_{p}"; AddBoxColliderToBounds(pl, false, 0.08f);
                pl.AddComponent<Stage88SpaceNode>().ConfigureSpaceNode(ctrl, SpaceNodeRole.PlanetHolo, p, pNames[p], pNames[p]);
            }

            var cores = new Transform[2];
            for (int c = 0; c < 2; c++)
            {
                GameObject cr = SpawnModel("HoloCrystal", new Vector3(-0.35f + c * 0.7f, 0.9f, 2.4f), Quaternion.identity, Vector3.one * 0.75f, mats);
                cr.name = $"ZeroGCore_{c + 1}"; AddBoxColliderToBounds(cr, false, 0.08f);
                cr.AddComponent<Stage88SpaceNode>().ConfigureSpaceNode(ctrl, SpaceNodeRole.GravityPod, c, "Zero-G Core", "Dock to level 2.");
                cores[c] = cr.transform;
            }

            for (int w = 0; w < 3; w++)
            {
                GameObject nd = SpawnModel("WireTerminalBox", new Vector3(-1.85f + w * 0.5f, 0.95f, 1.35f), Quaternion.identity, Vector3.one * 0.7f, mats);
                nd.name = $"SpaceCircuit_{w + 1}"; AddBoxColliderToBounds(nd, false, 0.08f);
                nd.AddComponent<Stage88SpaceNode>().ConfigureSpaceNode(ctrl, SpaceNodeRole.CircuitWire, w, $"Circuit Node #{w + 1}", "Target 1-0-1");
            }

            KeyItem k1 = SpawnThemedKey(Stage88SpaceController.Key1Id, "Navigation Star Key", "Planet Holo key.", new Vector3(-0.6f, 1.05f, 2.3f), mats, "HoloCyan", Palette.CyberNeon);
            KeyItem k2 = SpawnThemedKey(Stage88SpaceController.Key2Id, "Zero-G Chamber Key", "Zero-G dock reward.", new Vector3(0.4f, 1.05f, 2.15f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage88SpaceController.Key3Id, "Hyperdrive Power Key", "Restored bridge power.", new Vector3(-1.35f, 0.95f, 1.1f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureSpace(cores, k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(88, "Stage88_MasterLocker", new Vector3(2.45f, 0f, 1.85f), -135f, mats,
                "VaultSteel", "HoloCyan", PuzzleType.ThreeKeys,
                new[] { Stage88SpaceController.Key1Id, Stage88SpaceController.Key2Id, Stage88SpaceController.Key3Id },
                new[] { "Nav Keyhole", "Gravity Keyhole", "Circuit Keyhole" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage88_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 89 – THE CRYSTAL MYSTERY (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage89Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(89, Palette.CrystalMagenta, 1.3f, 45f, -20f,
                "Stage89_Floor", "Stage89_Wall", "Stage89_Ceiling", "Stage89_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(89, "The Crystal Mystery", "Tap Blue->Pink->Purple->Green crystals, align prisms 45°/135°, and play chime 1-3-2-4.");

            var ctrl = new GameObject("Stage89_CrystalController").AddComponent<Stage89CrystalController>();
            string[] cNames = { "Blue Crystal", "Pink Crystal", "Purple Crystal", "Green Crystal" };
            for (int c = 0; c < 4; c++)
            {
                GameObject cr = SpawnModel("CrystalCluster", new Vector3(-1.65f + c * 0.85f, 0f, 2.85f), Quaternion.identity, Vector3.one, mats);
                cr.name = $"ColorCrystal_{c + 1}"; AddBoxColliderToBounds(cr, false, 0.08f);
                cr.AddComponent<Stage89CrystalNode>().ConfigureCrystalNode(ctrl, CrystalRole.ColorCrystal, c, cNames[c], "Order: Blue->Pink->Purple->Green");
            }
            for (int p = 0; p < 2; p++)
            {
                GameObject pr = SpawnModel("HoloCrystal", new Vector3(-0.6f + p * 1.2f, 0.95f, 1.85f), Quaternion.identity, Vector3.one, mats);
                pr.name = $"ReflectCrystal_{p + 1}"; AddBoxColliderToBounds(pr, false, 0.08f);
                pr.AddComponent<Stage89CrystalNode>().ConfigureCrystalNode(ctrl, CrystalRole.ReflectPrism, p, $"Reflect Prism #{p + 1}", "Align 45° / 135°");
            }
            for (int m = 0; m < 4; m++)
            {
                GameObject ms = SpawnModel("HoloCrystal", new Vector3(-2.35f, 0.85f, -0.5f + m * 0.65f), Quaternion.identity, Vector3.one * 0.7f, mats);
                ms.name = $"SoundCrystal_{m + 1}"; AddBoxColliderToBounds(ms, false, 0.08f);
                ms.AddComponent<Stage89CrystalNode>().ConfigureCrystalNode(ctrl, CrystalRole.SoundCrystal, m, $"Chime Crystal #{m + 1}", "Order: 1->3->2->4");
            }

            KeyItem k1 = SpawnThemedKey(Stage89CrystalController.Key1Id, "Prismatic Color Key", "Crystal shard sequence key.", new Vector3(-0.8f, 0.95f, 2.5f), mats, "HoloCyan", Palette.HoloCyan);
            KeyItem k2 = SpawnThemedKey(Stage89CrystalController.Key2Id, "Beam Refraction Key", "Light prism convergence key.", new Vector3(0.4f, 0.95f, 1.65f), mats, "BookPurple", Palette.CrystalMagenta);
            KeyItem k3 = SpawnThemedKey(Stage89CrystalController.Key3Id, "Harmonic Chime Key", "Musical crystal key.", new Vector3(-1.9f, 0.95f, 0.45f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureCrystals(k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(89, "Stage89_MasterLocker", new Vector3(2.45f, 0f, 1.85f), -135f, mats,
                "BookPurple", "HoloCyan", PuzzleType.ThreeKeys,
                new[] { Stage89CrystalController.Key1Id, Stage89CrystalController.Key2Id, Stage89CrystalController.Key3Id },
                new[] { "Color Crystal Lock", "Beam Lock", "Chime Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage89_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 90 – THE ULTIMATE PRISON (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage90Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(90, Palette.RangeSteel, 1.25f, 45f, 20f,
                "Stage90_Floor", "Stage90_Wall", "Stage90_Ceiling", "Stage90_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(90, "The Ultimate Prison", "Spot Blind Spot CCTV #2, unlock drawer 9042, and clear 3 laser grid steps.");

            var ctrl = new GameObject("Stage90_PrisonController").AddComponent<Stage90PrisonController>();
            AddBoxColliderToBounds(SpawnModel("PrisonBars", new Vector3(-2.65f, 0f, 1.55f), Quaternion.identity, Vector3.one, mats));
            for (int c = 0; c < 3; c++)
            {
                GameObject cm = SpawnModel("CctvMonitor", new Vector3(-1.35f + c * 0.95f, 1.45f, 3.15f), Quaternion.identity, Vector3.one, mats);
                cm.name = $"PrisonCCTV_{c + 1}"; AddBoxColliderToBounds(cm, false, 0.08f);
                cm.AddComponent<Stage90PrisonNode>().ConfigurePrisonNode(ctrl, PrisonRole.CctvMonitor, c, $"CCTV #{c + 1}", c == 1 ? "Blind Spot Alert!" : $"Code Fragment {(c == 0 ? "90__" : "__42")}");
            }

            GameObject dr = SpawnModel("SecretDrawer", new Vector3(-1.75f, 0f, 0.85f), Quaternion.identity, Vector3.one, mats);
            dr.name = "SecurityDrawer"; AddBoxColliderToBounds(dr, false, 0.08f);
            dr.AddComponent<Stage90PrisonNode>().ConfigurePrisonNode(ctrl, PrisonRole.ClueDrawer, 0, "Security Drawer", "Enter 9042");

            for (int s = 0; s < 3; s++)
            {
                GameObject pad = SpawnModel("FloorTile", new Vector3(-0.35f + s * 0.7f, 0.03f, 2.05f), Quaternion.identity, Vector3.one * 0.75f, mats);
                pad.name = $"LaserStep_{s + 1}"; AddBoxColliderToBounds(pad, false, 0.06f);
                pad.AddComponent<Stage90PrisonNode>().ConfigurePrisonNode(ctrl, PrisonRole.LaserGridStep, s, $"Laser Safe Step #{s + 1}", "Cross during CLEAR.");
            }

            KeyItem k1 = SpawnThemedKey(Stage90PrisonController.Key1Id, "Blind Spot Passkey", "Hidden near offline Camera #2.", new Vector3(-0.4f, 0.95f, 2.8f), mats, "HoloCyan", Palette.CyberNeon);
            KeyItem k2 = SpawnThemedKey(Stage90PrisonController.Key2Id, "Warden Drawer Key", "Inside 9042 drawer.", new Vector3(-1.75f, 0.95f, 0.85f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage90PrisonController.Key3Id, "Laser Corridor Key", "At end of laser grid.", new Vector3(1.1f, 0.75f, 2.05f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigurePrison(k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(90, "Stage90_MasterLocker", new Vector3(2.45f, 0f, 1.9f), -135f, mats,
                "VaultSteel", "BookRed", PuzzleType.ThreeKeys,
                new[] { Stage90PrisonController.Key1Id, Stage90PrisonController.Key2Id, Stage90PrisonController.Key3Id },
                new[] { "Security Lock #1", "Security Lock #2", "Security Lock #3" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage90_Room.unity");
        }
    }
}
