using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MysteryRoomPuzzle.Editor
{
    public static partial class MysteryRoomSceneBuilder
    {
        // -------------------------------------------------------------------
        // STAGE 91 – THE KING'S SECRET CASTLE (4 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage91Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(91, Palette.CastleCrimson, 1.25f, 45f, -20f,
                "Stage91_Floor", "Stage91_Wall", "Stage91_Ceiling", "Stage91_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(91, "King's Secret Castle", "Mate Queen D8#, inspect Painting #3, align stone blocks 1-0-1, and socket 4 jewels.");

            var ctrl = new GameObject("Stage91_CastleController").AddComponent<Stage91CastleController>();
            AddBoxColliderToBounds(SpawnModel("ThroneChair", new Vector3(-2.35f, 0f, 2.75f), Quaternion.identity, Vector3.one, mats));

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-1.85f, 0f, 0.7f), Quaternion.identity, Vector3.one, mats));
            GameObject cb = SpawnModel("ChessBoardSet", new Vector3(-1.85f, 0.80f, 0.7f), Quaternion.identity, Vector3.one, mats);
            cb.name = "RoyalChessboard"; AddBoxColliderToBounds(cb, false, 0.08f);
            cb.AddComponent<Stage91CastleNode>().ConfigureCastleNode(ctrl, CastleRole.ChessBoard, 0, "Royal Chessboard", "Play Queen -> D8#");

            for (int p = 0; p < 3; p++)
            {
                GameObject pt = SpawnModel("FramedPicture", new Vector3(-1.1f + p * 0.9f, 1.65f, 3.3f), Quaternion.identity, Vector3.one, mats);
                pt.name = $"RoyalPainting_{p + 1}"; AddBoxColliderToBounds(pt, false, 0.08f);
                pt.AddComponent<Stage91CastleNode>().ConfigureCastleNode(ctrl, CastleRole.RoyalPainting, p, p == 2 ? "Sovereign Portrait (#3)" : $"Portrait #{p + 1}", "Royal crest clue.");
            }
            for (int b = 0; b < 3; b++)
            {
                GameObject sb = SpawnModel("MazeWallSegment", new Vector3(-0.6f + b * 0.75f, 0f, 2.25f), Quaternion.identity, Vector3.one * 0.6f, mats);
                sb.name = $"CastleStone_{b + 1}"; AddBoxColliderToBounds(sb, false, 0.08f);
                sb.AddComponent<Stage91CastleNode>().ConfigureCastleNode(ctrl, CastleRole.StoneBlock, b, $"Stone Block #{b + 1}", "Target 1-0-1");
            }
            for (int j = 0; j < 4; j++)
            {
                GameObject jw = SpawnModel("HoloCrystal", new Vector3(0.35f + j * 0.35f, 0.85f, 1.35f), Quaternion.identity, Vector3.one * 0.55f, mats);
                jw.name = $"CrownJewel_{j + 1}"; AddBoxColliderToBounds(jw, false, 0.06f);
                jw.AddComponent<Stage91CastleNode>().ConfigureCastleNode(ctrl, CastleRole.CrownJewel, j, $"Crown Jewel #{j + 1}", "Order 1 -> 4");
            }

            KeyItem k1 = SpawnThemedKey(Stage91CastleController.Key1Id, "Royal Chess Key", "From chessboard.", new Vector3(-1.85f, 1.0f, 0.7f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k2 = SpawnThemedKey(Stage91CastleController.Key2Id, "Portrait Crest Key", "Behind Sovereign Portrait.", new Vector3(0.7f, 1.45f, 3.0f), mats, "BookRed", Palette.BookRed);
            KeyItem k3 = SpawnThemedKey(Stage91CastleController.Key3Id, "Masonry Stone Key", "From aligned castle stones.", new Vector3(0.15f, 0.95f, 2.25f), mats, "MuseumSandstone", Palette.KeyBrass);
            KeyItem k4 = SpawnThemedKey(Stage91CastleController.Key4Id, "Sovereign Crown Key", "Inside jewel crown case.", new Vector3(0.85f, 1.05f, 1.35f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureCastle(k1, k2, k3, k4);

            var locker = CreateMultiKeyholeLocker(91, "Stage91_MasterLocker", new Vector3(2.45f, 0f, 1.9f), -135f, mats,
                "VelvetCurtain", "GoldAccent", PuzzleType.FourKeys,
                new[] { Stage91CastleController.Key1Id, Stage91CastleController.Key2Id, Stage91CastleController.Key3Id, Stage91CastleController.Key4Id },
                new[] { "Knight Lock", "Portrait Lock", "Stone Lock", "Crown Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage91_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 92 – THE CYBER SECURITY VAULT (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage92Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(92, Palette.CyberNeon, 1.3f, 45f, 20f,
                "Stage92_Floor", "Stage92_Wall", "Stage92_Ceiling", "Stage92_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(92, "Cyber Security Vault", "Login Workstation (4815), bridge Cyber Circuit 1-1-0, and scan CCTV Feed #3.");

            var ctrl = new GameObject("Stage92_CyberController").AddComponent<Stage92CyberController>();
            AddBoxColliderToBounds(SpawnModel("CyberServerRack", new Vector3(-2.55f, 0f, 2.45f), Quaternion.identity, Vector3.one, mats));
            GameObject term = SpawnModel("SpaceHoloConsole", new Vector3(-1.35f, 0f, 2.55f), Quaternion.identity, Vector3.one, mats);
            term.name = "CyberWorkstation"; AddBoxColliderToBounds(term, false, 0.08f);
            term.AddComponent<Stage92CyberNode>().ConfigureCyberNode(ctrl, CyberRole.PasswordTerminal, 0, "Workstation Terminal", "Password 4815");

            for (int n = 0; n < 3; n++)
            {
                GameObject nd = SpawnModel("WireTerminalBox", new Vector3(-0.35f + n * 0.55f, 0.95f, 1.65f), Quaternion.identity, Vector3.one * 0.7f, mats);
                nd.name = $"CyberCircuit_{n + 1}"; AddBoxColliderToBounds(nd, false, 0.08f);
                nd.AddComponent<Stage92CyberNode>().ConfigureCyberNode(ctrl, CyberRole.CircuitBoard, n, $"Cyber Node #{n + 1}", "Target 1-1-0");
            }
            for (int c = 0; c < 3; c++)
            {
                GameObject cm = SpawnModel("CctvMonitor", new Vector3(0.15f + c * 0.85f, 1.55f, 3.15f), Quaternion.identity, Vector3.one, mats);
                cm.name = $"CyberCCTV_{c + 1}"; AddBoxColliderToBounds(cm, false, 0.08f);
                cm.AddComponent<Stage92CyberNode>().ConfigureCyberNode(ctrl, CyberRole.SecurityCamera, c, $"CCTV #{c + 1}", c == 2 ? "Override 772" : "Password part");
            }

            KeyItem k1 = SpawnThemedKey(Stage92CyberController.Key1Id, "Workstation Key", "Unlocked 4815.", new Vector3(-1.35f, 1.05f, 2.2f), mats, "HoloCyan", Palette.CyberNeon);
            KeyItem k2 = SpawnThemedKey(Stage92CyberController.Key2Id, "Firewall Circuit Key", "Bridged 1-1-0.", new Vector3(0.2f, 1.05f, 1.45f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage92CyberController.Key3Id, "Camera Override Key", "Found via CCTV #3.", new Vector3(1.85f, 1.25f, 2.85f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureCyber(k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(92, "Stage92_MasterLocker", new Vector3(2.45f, 0f, 1.65f), -135f, mats,
                "VaultSteel", "HoloCyan", PuzzleType.ThreeKeys,
                new[] { Stage92CyberController.Key1Id, Stage92CyberController.Key2Id, Stage92CyberController.Key3Id },
                new[] { "Terminal Lock", "Circuit Lock", "CCTV Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage92_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 93 – THE GHOST SHIP MYSTERY (4 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage93Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(93, Palette.SubmarineNavy, 1.2f, 44f, -25f,
                "Stage93_Floor", "Stage93_Wall", "Stage93_Ceiling", "Stage93_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(93, "Ghost Ship Mystery", "Plot coords, turn helm 270°, drain engine valves 1-0-1, and play notes 3->1->2.");

            var ctrl = new GameObject("Stage93_GhostShipController").AddComponent<Stage93GhostShipController>();
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, Vector3.one, mats));
            GameObject mp = SpawnModel("ClueNote", new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, Vector3.one * 1.4f, mats);
            mp.name = "CaptainMap"; AddBoxColliderToBounds(mp, false, 0.08f);
            mp.AddComponent<Stage93GhostShipNode>().ConfigureShipNode(ctrl, GhostShipRole.NavigationCoords, 0, "Captain Navigation Map", "Plot 42°N, 19°W.");

            GameObject hm = SpawnModel("ShipHelm", new Vector3(0f, 0f, 2.75f), Quaternion.identity, Vector3.one, mats);
            hm.name = "GhostShipHelm"; AddBoxColliderToBounds(hm, false, 0.08f);
            hm.AddComponent<Stage93GhostShipNode>().ConfigureShipNode(ctrl, GhostShipRole.ShipHelm, 0, "Ship Steering Wheel", "Turn to 270° West.");

            for (int v = 0; v < 3; v++)
            {
                GameObject vl = SpawnModel("PipeValve", new Vector3(-1.35f + v * 0.55f, 0.95f, 1.85f), Quaternion.identity, Vector3.one, mats);
                vl.name = $"EngineValve_{v + 1}"; AddBoxColliderToBounds(vl, false, 0.08f);
                vl.AddComponent<Stage93GhostShipNode>().ConfigureShipNode(ctrl, GhostShipRole.EngineValve, v, $"Engine Valve #{v + 1}", "Target 1-0-1");
            }
            for (int m = 0; m < 3; m++)
            {
                GameObject nt = SpawnModel("CeramicCup", new Vector3(0.45f + m * 0.45f, 0.85f, 1.25f), Quaternion.identity, Vector3.one, mats);
                nt.name = $"SeaBell_{m + 1}"; AddBoxColliderToBounds(nt, false, 0.08f);
                nt.AddComponent<Stage93GhostShipNode>().ConfigureShipNode(ctrl, GhostShipRole.SeaInstrument, m, $"Sea Bell #{m + 1}", "Play 3->1->2");
            }

            KeyItem k1 = SpawnThemedKey(Stage93GhostShipController.Key1Id, "Navigator Key", "From Captain map table.", new Vector3(-1.8f, 0.95f, 0.7f), mats, "BrassAccent", Palette.KeyBrass);
            KeyItem k2 = SpawnThemedKey(Stage93GhostShipController.Key2Id, "Helm Wheel Key", "Locked at 270° West.", new Vector3(0f, 1.25f, 2.4f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage93GhostShipController.Key3Id, "Bilge Pump Key", "Released when flooded engine drained.", new Vector3(-0.8f, 0.95f, 1.6f), mats, "WireBlue", Palette.HoloCyan);
            KeyItem k4 = SpawnThemedKey(Stage93GhostShipController.Key4Id, "Dining Chime Key", "Awarded after 3-1-2 sea notes.", new Vector3(0.9f, 0.95f, 1.05f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureGhostShip(hm.transform, k1, k2, k3, k4);

            var locker = CreateMultiKeyholeLocker(93, "Stage93_MasterLocker", new Vector3(2.45f, 0f, 1.95f), -135f, mats,
                "WoodDark", "BrassAccent", PuzzleType.FourKeys,
                new[] { Stage93GhostShipController.Key1Id, Stage93GhostShipController.Key2Id, Stage93GhostShipController.Key3Id, Stage93GhostShipController.Key4Id },
                new[] { "Map Lock", "Helm Lock", "Engine Lock", "Dining Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage93_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 94 – THE PHARAOH'S REVENGE (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage94Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(94, Palette.PharaohSand, 1.3f, 45f, 20f,
                "Stage94_Floor", "Stage94_Wall", "Stage94_Ceiling", "Stage94_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(94, "Pharaoh's Revenge", "Sweep Sand Pile #2, decode Ankh -> Scarab -> Eye, and align blocks 1-1-0.");

            var ctrl = new GameObject("Stage94_PharaohController").AddComponent<Stage94PharaohController>();
            AddBoxColliderToBounds(SpawnModel("PharaohSarcophagus", new Vector3(-2.35f, 0f, 2.35f), Quaternion.identity, Vector3.one, mats));

            var mounds = new GameObject[3];
            for (int s = 0; s < 3; s++)
            {
                mounds[s] = SpawnModel("SandMound", new Vector3(-1.1f + s * 0.95f, 0f, 1.35f), Quaternion.identity, Vector3.one, mats);
                mounds[s].name = $"PharaohSand_{s + 1}"; AddBoxColliderToBounds(mounds[s], false, 0.08f);
                mounds[s].AddComponent<Stage94PharaohNode>().ConfigurePharaohNode(ctrl, PharaohRole.SandMound, s, $"Sand Pile #{s + 1}", "Sweep sand away.");
            }
            string[] gNames = { "Ankh Glyph", "Scarab Glyph", "Horus Eye Glyph" };
            for (int g = 0; g < 3; g++)
            {
                GameObject gl = SpawnModel("WallSwitch", new Vector3(-0.8f + g * 0.7f, 1.45f, 3.25f), Quaternion.identity, Vector3.one, mats);
                gl.name = $"Hieroglyph_{g + 1}"; AddBoxColliderToBounds(gl, false, 0.08f);
                gl.AddComponent<Stage94PharaohNode>().ConfigurePharaohNode(ctrl, PharaohRole.Hieroglyph, g, gNames[g], "Ankh -> Scarab -> Eye");
            }
            for (int b = 0; b < 3; b++)
            {
                GameObject bk = SpawnModel("MazeWallSegment", new Vector3(-0.7f + b * 0.75f, 0f, 2.45f), Quaternion.identity, Vector3.one * 0.65f, mats);
                bk.name = $"PharaohBlock_{b + 1}"; AddBoxColliderToBounds(bk, false, 0.08f);
                bk.AddComponent<Stage94PharaohNode>().ConfigurePharaohNode(ctrl, PharaohRole.StoneBlock, b, $"Tomb Block #{b + 1}", "Target 1-1-0");
            }

            KeyItem k1 = SpawnThemedKey(Stage94PharaohController.Key1Id, "Buried Desert Key", "Beneath Sand Mound #2.", new Vector3(-0.15f, 0.35f, 1.35f), mats, "BrassAccent", Palette.KeyBrass);
            KeyItem k2 = SpawnThemedKey(Stage94PharaohController.Key2Id, "Hieroglyph Gold Key", "Ankh-Scarab-Eye unlock.", new Vector3(-0.1f, 1.15f, 2.95f), mats, "GoldAccent", Palette.KeyGold);
            KeyItem k3 = SpawnThemedKey(Stage94PharaohController.Key3Id, "Sarcophagus Seal Key", "Released by stone pattern.", new Vector3(-2.1f, 1.05f, 2.35f), mats, "HoloCyan", Palette.HoloCyan);
            ctrl.ConfigurePharaoh(mounds, k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(94, "Stage94_MasterLocker", new Vector3(2.45f, 0f, 1.85f), -135f, mats,
                "MuseumSandstone", "GoldAccent", PuzzleType.ThreeKeys,
                new[] { Stage94PharaohController.Key1Id, Stage94PharaohController.Key2Id, Stage94PharaohController.Key3Id },
                new[] { "Sand Keyhole", "Glyph Keyhole", "Tomb Keyhole" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage94_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 95 – THE CLONE EXPERIMENT (4 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage95Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(95, Palette.CyberNeon, 1.25f, 45f, -20f,
                "Stage95_Floor", "Stage95_Wall", "Stage95_Ceiling", "Stage95_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(95, "The Clone Experiment", "Copy shadow Left->Up->Right, trigger breakers 1-3-2, sync pods to 2/2, search Cryo #3.");

            var ctrl = new GameObject("Stage95_CloneController").AddComponent<Stage95CloneController>();
            for (int m = 0; m < 3; m++)
            {
                GameObject sh = SpawnModel("ShadowWallFrame", new Vector3(-2.1f + m * 0.55f, 1.15f, 3.15f), Quaternion.identity, Vector3.one * 0.5f, mats);
                sh.name = $"ShadowMove_{m + 1}"; AddBoxColliderToBounds(sh, false, 0.08f);
                sh.AddComponent<Stage95CloneNode>().ConfigureCloneNode(ctrl, CloneRole.ShadowMove, m, $"Shadow Step #{m + 1}", "Left -> Up -> Right");
            }
            for (int s = 0; s < 3; s++)
            {
                GameObject sw = SpawnModel("WallSwitch", new Vector3(-2.25f, 1.1f, -0.5f + s * 0.65f), Quaternion.identity, Vector3.one, mats);
                sw.name = $"CloneSwitch_{s + 1}"; AddBoxColliderToBounds(sw, false, 0.08f);
                sw.AddComponent<Stage95CloneNode>().ConfigureCloneNode(ctrl, CloneRole.CloneSwitch, s, $"Clone Breaker #{s + 1}", "Order 1->3->2");
            }
            for (int p = 0; p < 2; p++)
            {
                GameObject pd = SpawnModel("WaterTank", new Vector3(-0.35f + p * 0.85f, 0f, 2.35f), Quaternion.identity, Vector3.one * 0.8f, mats);
                pd.name = $"SyncPod_{p + 1}"; AddBoxColliderToBounds(pd, false, 0.08f);
                pd.AddComponent<Stage95CloneNode>().ConfigureCloneNode(ctrl, CloneRole.SyncPod, p, $"Cloning Pod #{p + 1}", "Sync both to level 2.");
            }
            for (int c = 0; c < 3; c++)
            {
                GameObject st = SpawnModel("MetalCrate", new Vector3(-0.55f + c * 0.7f, 0f, -1.25f), Quaternion.identity, Vector3.one * 0.65f, mats);
                st.name = $"CryoStorage_{c + 1}"; AddBoxColliderToBounds(st, false, 0.08f);
                st.AddComponent<Stage95CloneNode>().ConfigureCloneNode(ctrl, CloneRole.LabStorage, c, $"Cryo Storage #{c + 1}", "Search Cryo #3.");
            }

            KeyItem k1 = SpawnThemedKey(Stage95CloneController.Key1Id, "Shadow Mirror Key", "Shadow memory key.", new Vector3(-1.55f, 0.95f, 2.75f), mats, "VelvetCurtain", Palette.CrystalMagenta);
            KeyItem k2 = SpawnThemedKey(Stage95CloneController.Key2Id, "Clone Breaker Key", "Chamber breaker key.", new Vector3(-1.85f, 0.95f, 0.4f), mats, "HoloCyan", Palette.CyberNeon);
            KeyItem k3 = SpawnThemedKey(Stage95CloneController.Key3Id, "Sync Pod Key", "Synchronized pod key.", new Vector3(0.1f, 0.95f, 2.0f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k4 = SpawnThemedKey(Stage95CloneController.Key4Id, "Cryo Storage Key", "Inside Cryo Container #3.", new Vector3(0.85f, 0.75f, -1.25f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureCloneLab(k1, k2, k3, k4);

            var locker = CreateMultiKeyholeLocker(95, "Stage95_MasterLocker", new Vector3(2.45f, 0f, 1.85f), -135f, mats,
                "VaultSteel", "HoloCyan", PuzzleType.FourKeys,
                new[] { Stage95CloneController.Key1Id, Stage95CloneController.Key2Id, Stage95CloneController.Key3Id, Stage95CloneController.Key4Id },
                new[] { "Shadow Lock", "Chamber Lock", "Sync Lock", "Cryo Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage95_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 96 – THE FOUR MASTER LOCKS (4 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage96Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(96, Palette.VaultSteel, 1.3f, 45f, 20f,
                "Stage96_Floor", "Stage96_Wall", "Stage96_Ceiling", "Stage96_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(96, "Four Master Locks", "Solve Math (52), shoot 10->20->30, search Storage #3, and trace Clues 1->4.");

            var ctrl = new GameObject("Stage96_MasterLocksController").AddComponent<Stage96MasterLocksController>();
            GameObject math = SpawnModel("SpaceHoloConsole", new Vector3(-2.15f, 0f, 2.65f), Quaternion.identity, Vector3.one * 0.9f, mats);
            math.name = "MathScreen96"; AddBoxColliderToBounds(math, false, 0.08f);
            math.AddComponent<Stage96MasterLocksNode>().ConfigureMasterNode(ctrl, MasterLockRole.MathScreen, 0, "Math Screen", "Solve (15x4)-8 = 52");

            int[] tgVals = { 10, 20, 30 };
            for (int t = 0; t < 3; t++)
            {
                GameObject tg = SpawnModel("ShootingTarget", new Vector3(-0.7f + t * 0.7f, 0f, 3.05f), Quaternion.identity, Vector3.one * 0.85f, mats);
                tg.name = $"Target96_{tgVals[t]}"; AddBoxColliderToBounds(tg, false, 0.08f);
                tg.AddComponent<Stage96MasterLocksNode>().ConfigureMasterNode(ctrl, MasterLockRole.TargetUnit, tgVals[t], $"Target #{tgVals[t]}", "Shoot 10 -> 20 -> 30");
            }
            for (int c = 0; c < 3; c++)
            {
                GameObject cb = SpawnModel("MetalCrate", new Vector3(-2.25f, 0f, -0.8f + c * 0.8f), Quaternion.identity, Vector3.one * 0.65f, mats);
                cb.name = $"Storage96_{c + 1}"; AddBoxColliderToBounds(cb, false, 0.08f);
                cb.AddComponent<Stage96MasterLocksNode>().ConfigureMasterNode(ctrl, MasterLockRole.StorageCabinet, c, $"Storage #{c + 1}", "Search #3");
            }
            for (int cl = 0; cl < 4; cl++)
            {
                GameObject nd = SpawnModel("ClueNote", new Vector3(-0.9f + cl * 0.55f, 0.85f, 1.15f), Quaternion.identity, Vector3.one, mats);
                nd.name = $"ClueChain96_{cl + 1}"; AddBoxColliderToBounds(nd, false, 0.08f);
                nd.AddComponent<Stage96MasterLocksNode>().ConfigureMasterNode(ctrl, MasterLockRole.ClueStation, cl, $"Clue #{cl + 1}", "Read 1 -> 2 -> 3 -> 4");
            }

            KeyItem k1 = SpawnThemedKey(Stage96MasterLocksController.Key1Id, "Math Screen Key", "Math 52 key.", new Vector3(-2.15f, 1.05f, 2.25f), mats, "HoloCyan", Palette.CyberNeon);
            KeyItem k2 = SpawnThemedKey(Stage96MasterLocksController.Key2Id, "Target Range Key", "10-20-30 shot key.", new Vector3(0f, 0.95f, 2.65f), mats, "BookRed", Palette.BookRed);
            KeyItem k3 = SpawnThemedKey(Stage96MasterLocksController.Key3Id, "Cabinet #3 Key", "Hidden in Storage #3.", new Vector3(-1.85f, 0.75f, 0.8f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k4 = SpawnThemedKey(Stage96MasterLocksController.Key4Id, "Chain Clue Key", "4-stage clue chain key.", new Vector3(0.45f, 0.95f, 1.15f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureMasterLocks(k1, k2, k3, k4);

            var locker = CreateMultiKeyholeLocker(96, "Stage96_MasterLocker", new Vector3(2.45f, 0f, 1.95f), -135f, mats,
                "VaultSteel", "GoldAccent", PuzzleType.FourKeys,
                new[] { Stage96MasterLocksController.Key1Id, Stage96MasterLocksController.Key2Id, Stage96MasterLocksController.Key3Id, Stage96MasterLocksController.Key4Id },
                new[] { "Math Lock", "Target Lock", "Storage Lock", "Chain Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage96_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 97 – THE DEADLY MAZE (3 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage97Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(97, Palette.GreenhouseMoss, 1.2f, 45f, -20f,
                "Stage97_Floor", "Stage97_Wall", "Stage97_Ceiling", "Stage97_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(97, "The Deadly Maze", "Pass shifting gates 1->3 while OPEN, step tiles 1-3-2-4, and inspect Mirror #3.");

            var ctrl = new GameObject("Stage97_MazeController").AddComponent<Stage97MazeController>();
            var walls = new Transform[2];
            for (int w = 0; w < 2; w++)
            {
                GameObject mw = SpawnModel("MazeWallSegment", new Vector3(-1.35f + w * 0.9f, 0.65f, 2.55f), Quaternion.identity, Vector3.one, mats);
                mw.name = $"ShiftingWall_{w + 1}"; AddBoxColliderToBounds(mw, false, 0.08f);
                walls[w] = mw.transform;
            }
            for (int g = 0; g < 3; g++)
            {
                GameObject gt = SpawnModel("WallSwitch", new Vector3(-1.8f + g * 0.7f, 0.95f, 1.95f), Quaternion.identity, Vector3.one, mats);
                gt.name = $"MazeGate_{g + 1}"; AddBoxColliderToBounds(gt, false, 0.08f);
                gt.AddComponent<Stage97MazeNode>().ConfigureMazeNode(ctrl, MazeRole.MovingWallGate, g, $"Maze Gate #{g + 1}", "Cross when OPEN.");
            }
            for (int t = 0; t < 4; t++)
            {
                GameObject tl = SpawnModel("FloorTile", new Vector3(-1.1f + t * 0.65f, 0.03f, 0.65f), Quaternion.identity, Vector3.one * 0.6f, mats);
                tl.name = $"MazeTile_{t + 1}"; AddBoxColliderToBounds(tl, false, 0.06f);
                tl.AddComponent<Stage97MazeNode>().ConfigureMazeNode(ctrl, MazeRole.SafeTile, t, $"Safe Tile #{t + 1}", "Order 1-3-2-4");
            }
            for (int m = 0; m < 3; m++)
            {
                GameObject mr = SpawnModel("WallMirror", new Vector3(-2.35f, 1.15f, -0.8f + m * 0.9f), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.8f, mats);
                mr.name = $"MazeMirror_{m + 1}"; AddBoxColliderToBounds(mr, false, 0.08f);
                mr.AddComponent<Stage97MazeNode>().ConfigureMazeNode(ctrl, MazeRole.MirrorRoute, m, $"Mirror Route #{m + 1}", "Find Mirror #3 alcove.");
            }

            KeyItem k1 = SpawnThemedKey(Stage97MazeController.Key1Id, "Shifting Maze Key", "At end of wall maze.", new Vector3(-0.4f, 0.85f, 2.25f), mats, "MuseumSandstone", Palette.KeyBrass);
            KeyItem k2 = SpawnThemedKey(Stage97MazeController.Key2Id, "Pressure Tile Key", "Unlocked by safe step order.", new Vector3(0.45f, 0.55f, 0.65f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage97MazeController.Key3Id, "Mirror Route Key", "Hidden in Mirror #3 alcove.", new Vector3(-1.95f, 0.95f, 1.0f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureMaze(walls, k1, k2, k3);

            var locker = CreateMultiKeyholeLocker(97, "Stage97_MasterLocker", new Vector3(2.45f, 0f, 1.85f), -135f, mats,
                "MuseumSandstone", "GreenhouseMoss", PuzzleType.ThreeKeys,
                new[] { Stage97MazeController.Key1Id, Stage97MazeController.Key2Id, Stage97MazeController.Key3Id },
                new[] { "Wall Lock", "Trap Lock", "Mirror Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage97_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 98 – THE ALCHEMIST'S FINAL TEST (4 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage98Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(98, Palette.LabEmerald, 1.3f, 45f, 20f,
                "Stage98_Floor", "Stage98_Wall", "Stage98_Ceiling", "Stage98_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(98, "Alchemist's Final Test", "Balance 24g scale, pour 4 elixirs 1->4, decode 3 runes, and align 4 rings.");

            var ctrl = new GameObject("Stage98_AlchemistController").AddComponent<Stage98AlchemistController>();
            GameObject sc = SpawnModel("BalanceScaleBase", new Vector3(-2.1f, 0f, 2.35f), Quaternion.identity, Vector3.one, mats);
            sc.name = "AlchemyScale24"; AddBoxColliderToBounds(sc, false, 0.08f);
            sc.AddComponent<Stage98AlchemistNode>().ConfigureAlchNode(ctrl, AlchFinalRole.Scale, 0, "Alchemy Scale", "Target 24g");

            for (int p = 0; p < 4; p++)
            {
                GameObject bt = SpawnModel("ChemBottle", new Vector3(-1.1f + p * 0.45f, 0.85f, 1.35f), Quaternion.identity, Vector3.one, mats);
                bt.name = $"PotionBottle_{p + 1}"; AddBoxColliderToBounds(bt, false, 0.08f);
                bt.AddComponent<Stage98AlchemistNode>().ConfigureAlchNode(ctrl, AlchFinalRole.PotionBottle, p, $"Potion #{p + 1}", "Pour #1 -> #4");
            }
            for (int r = 0; r < 3; r++)
            {
                GameObject rn = SpawnModel("WallSwitch", new Vector3(-0.7f + r * 0.6f, 1.35f, 3.25f), Quaternion.identity, Vector3.one, mats);
                rn.name = $"AlchemyRune_{r + 1}"; AddBoxColliderToBounds(rn, false, 0.08f);
                rn.AddComponent<Stage98AlchemistNode>().ConfigureAlchNode(ctrl, AlchFinalRole.WallRune, r, $"Wall Rune #{r + 1}", "Decode 1->2->3");
            }
            for (int rg = 0; rg < 4; rg++)
            {
                GameObject rr = SpawnModel("StoneWheel", new Vector3(0.45f + rg * 0.42f, 0.95f, 2.35f), Quaternion.identity, Vector3.one * 0.4f, mats);
                rr.name = $"MechRing_{rg + 1}"; AddBoxColliderToBounds(rr, false, 0.08f);
                rr.AddComponent<Stage98AlchemistNode>().ConfigureAlchNode(ctrl, AlchFinalRole.MechanicalRing, rg, $"Ring #{rg + 1}", "Align 1-1-1-1");
            }

            KeyItem k1 = SpawnThemedKey(Stage98AlchemistController.Key1Id, "Balanced 24g Key", "From alchemy scale.", new Vector3(-2.1f, 0.85f, 2.0f), mats, "BrassAccent", Palette.KeyBrass);
            KeyItem k2 = SpawnThemedKey(Stage98AlchemistController.Key2Id, "Elixir Mixture Key", "Transmuted 4-potion key.", new Vector3(-0.4f, 0.95f, 1.1f), mats, "HoloCyan", Palette.LabEmerald);
            KeyItem k3 = SpawnThemedKey(Stage98AlchemistController.Key3Id, "Rune Cipher Key", "Wall inscription key.", new Vector3(-0.1f, 1.15f, 2.95f), mats, "BookPurple", Palette.CrystalMagenta);
            KeyItem k4 = SpawnThemedKey(Stage98AlchemistController.Key4Id, "Aligned Ring Key", "4 rotating rings key.", new Vector3(1.1f, 1.05f, 2.0f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureAlchemist98(k1, k2, k3, k4);

            var locker = CreateMultiKeyholeLocker(98, "Stage98_MasterLocker", new Vector3(2.45f, 0f, 1.65f), -135f, mats,
                "BookPurple", "GoldAccent", PuzzleType.FourKeys,
                new[] { Stage98AlchemistController.Key1Id, Stage98AlchemistController.Key2Id, Stage98AlchemistController.Key3Id, Stage98AlchemistController.Key4Id },
                new[] { "Scale Lock", "Potion Lock", "Rune Lock", "Ring Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage98_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 99 – THE AI MASTERMIND (4 Keys)
        // -------------------------------------------------------------------
        private static void BuildStage99Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(99, Palette.CyberNeon, 1.35f, 45f, -20f,
                "Stage99_Floor", "Stage99_Wall", "Stage99_Ceiling", "Stage99_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(99, "The AI Mastermind", "Repeat AI code 6-2-9-4, shoot holo targets, bridge grid 1-0-1, and hack 4 terminals.");

            var ctrl = new GameObject("Stage99_AIController").AddComponent<Stage99AIMastermindController>();
            AddBoxColliderToBounds(SpawnModel("SpaceHoloConsole", new Vector3(0f, 0f, 2.95f), Quaternion.identity, Vector3.one * 1.15f, mats));

            int[] memDigits = { 6, 2, 9, 4 };
            for (int d = 0; d < 4; d++)
            {
                GameObject dm = SpawnModel("WallSwitch", new Vector3(-2.1f + d * 0.45f, 1.15f, 2.35f), Quaternion.identity, Vector3.one * 0.85f, mats);
                dm.name = $"AiDigit_{memDigits[d]}"; AddBoxColliderToBounds(dm, false, 0.08f);
                dm.AddComponent<Stage99AIMastermindNode>().ConfigureAiNode(ctrl, AiMasterRole.NumberMemory, memDigits[d], $"Digit #{memDigits[d]}", "Enter 6->2->9->4");
            }
            for (int h = 0; h < 3; h++)
            {
                GameObject ht = SpawnModel("ShootingTarget", new Vector3(0.45f + h * 0.65f, 0f, 3.05f), Quaternion.identity, Vector3.one * 0.85f, mats);
                ht.name = $"HoloTarget99_{h + 1}"; AddBoxColliderToBounds(ht, false, 0.08f);
                ht.AddComponent<Stage99AIMastermindNode>().ConfigureAiNode(ctrl, AiMasterRole.HoloTarget, h, $"Holo Target #{h + 1}", "Shoot 1->2->3");
            }
            for (int g = 0; g < 3; g++)
            {
                GameObject gr = SpawnModel("WireTerminalBox", new Vector3(-1.85f + g * 0.55f, 0.85f, 1.15f), Quaternion.identity, Vector3.one * 0.7f, mats);
                gr.name = $"AiGrid_{g + 1}"; AddBoxColliderToBounds(gr, false, 0.08f);
                gr.AddComponent<Stage99AIMastermindNode>().ConfigureAiNode(ctrl, AiMasterRole.DigitalCircuit, g, $"AI Grid #{g + 1}", "Target 1-0-1");
            }
            for (int t = 0; t < 4; t++)
            {
                GameObject tm = SpawnModel("CyberServerRack", new Vector3(-2.55f, 0f, -1.0f + t * 0.85f), Quaternion.identity, Vector3.one * 0.65f, mats);
                tm.name = $"AiTerm_{t + 1}"; AddBoxColliderToBounds(tm, false, 0.08f);
                tm.AddComponent<Stage99AIMastermindNode>().ConfigureAiNode(ctrl, AiMasterRole.AiTerminal, t, $"AI Terminal #{t + 1}", "Hack 1->4");
            }

            KeyItem k1 = SpawnThemedKey(Stage99AIMastermindController.Key1Id, "AI Memory Key", "6-2-9-4 unlocked.", new Vector3(-1.35f, 1.0f, 2.0f), mats, "HoloCyan", Palette.CyberNeon);
            KeyItem k2 = SpawnThemedKey(Stage99AIMastermindController.Key2Id, "Holo Shooter Key", "Targets neutralized.", new Vector3(1.1f, 0.95f, 2.65f), mats, "BookRed", Palette.BookRed);
            KeyItem k3 = SpawnThemedKey(Stage99AIMastermindController.Key3Id, "Circuit Core Key", "Grid 1-0-1 active.", new Vector3(-1.25f, 0.95f, 1.0f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k4 = SpawnThemedKey(Stage99AIMastermindController.Key4Id, "Mastermind Root Key", "4 Terminals hacked.", new Vector3(-2.05f, 0.95f, 0.4f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureAI(k1, k2, k3, k4);

            var locker = CreateMultiKeyholeLocker(99, "Stage99_MasterLocker", new Vector3(2.45f, 0f, 1.65f), -135f, mats,
                "VaultSteel", "HoloCyan", PuzzleType.FourKeys,
                new[] { Stage99AIMastermindController.Key1Id, Stage99AIMastermindController.Key2Id, Stage99AIMastermindController.Key3Id, Stage99AIMastermindController.Key4Id },
                new[] { "Memory Lock", "Holo Lock", "Circuit Lock", "AI Root Lock" });
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage99_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 100 – THE ULTIMATE ESCAPE (4 Keys + Master Code 1947 + Secret Exit)
        // -------------------------------------------------------------------
        private static void BuildStage100Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(100, Palette.BrassHighlight, 1.38f, 45f, 15f,
                "Stage100_Floor", "Stage100_Wall", "Stage100_Ceiling", "Stage100_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(100, "The Ultimate Escape", "Earn all 4 Master Keys across the grand hall, insert all 4 keys, then enter 1947!");

            GameObject exitDoor = SpawnModel("SecurityDoor", new Vector3(0f, 0f, 3.35f), Quaternion.identity, Vector3.one * 1.15f, mats);
            exitDoor.name = "Stage100_SecretExitDoor";
            AddBoxColliderToBounds(exitDoor);

            AddBoxColliderToBounds(SpawnModel("RoyalVault100", new Vector3(0f, 0f, 2.85f), Quaternion.identity, new Vector3(1.1f, 0.9f, 0.45f), mats));
            var locker = CreateMultiKeyholeLocker(100, "Stage100_MasterLocker", new Vector3(0f, 0f, 2.45f), 180f, mats,
                "VaultSteel", "GoldAccent", PuzzleType.FourKeys,
                new[] { Stage100UltimateController.Key1Id, Stage100UltimateController.Key2Id, Stage100UltimateController.Key3Id, Stage100UltimateController.Key4Id },
                new[] { "Origin Lock #1", "Origin Lock #2", "Origin Lock #3", "Origin Lock #4" },
                hasPostPassword: true, finalPwd: Stage100UltimateController.FinalMasterCombo,
                pwdPrompt: "ULTIMATE MASTER CODE", secretExit: exitDoor.transform, isFinal100: true);

            // Blending iconic props from earlier eras around the Grand Chamber
            AddBoxColliderToBounds(SpawnModel("DetectiveDesk", new Vector3(-2.35f, 0f, 0.45f), Quaternion.identity, Vector3.one, mats));
            AddBoxColliderToBounds(SpawnModel("EvidenceBoard", new Vector3(-2.95f, 1.45f, 1.85f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats));
            AddBoxColliderToBounds(SpawnModel("CrystalCluster", new Vector3(2.55f, 0f, 2.65f), Quaternion.identity, Vector3.one, mats));
            AddBoxColliderToBounds(SpawnModel("TreasureChest", new Vector3(2.45f, 0f, -1.35f), Quaternion.identity, Vector3.one, mats));

            var ctrl = new GameObject("Stage100_UltimateController").AddComponent<Stage100UltimateController>();

            for (int f = 0; f < 4; f++)
            {
                GameObject tile = SpawnModel(f == 3 ? "FloorTile" : "MetalCrate", new Vector3(-2.35f + f * 0.45f, 0.03f, -1.35f), Quaternion.identity, Vector3.one * 0.55f, mats);
                tile.name = $"HiddenSearchObj_{f + 1}"; AddBoxColliderToBounds(tile, false, 0.06f);
                tile.AddComponent<Stage100UltimateNode>().ConfigureUltimateNode(ctrl, UltimateRole.SecretFloorPanel, f,
                    f == 3 ? "Hidden Floor Panel (#4)" : $"Search Object #{f + 1}", "Lift Hidden Floor Panel #4 for Key #1.");
            }
            for (int c = 0; c < 4; c++)
            {
                GameObject cl = SpawnModel("ClueNote", new Vector3(-2.65f + c * 0.35f, 0.80f, 0.45f), Quaternion.identity, Vector3.one, mats);
                cl.name = $"UltimateChain_{c + 1}"; AddBoxColliderToBounds(cl, false, 0.06f);
                cl.AddComponent<Stage100UltimateNode>().ConfigureUltimateNode(ctrl, UltimateRole.ChainNode, c, $"Connected Clue #{c + 1}", "Clue chain 1->4");
            }
            for (int t = 0; t < 4; t++)
            {
                GameObject nd = SpawnModel(t < 2 ? "ShootingTarget" : "LaserMirrorStand", new Vector3(1.1f + t * 0.48f, 0f, 2.45f), Quaternion.identity, Vector3.one * 0.72f, mats);
                nd.name = t < 2 ? $"FinalTarget_{t + 1}" : $"FinalMirror_{t - 1}"; AddBoxColliderToBounds(nd, false, 0.08f);
                nd.AddComponent<Stage100UltimateNode>().ConfigureUltimateNode(ctrl, UltimateRole.TargetOrMirror, t,
                    t < 2 ? $"Final Target #{t + 1}" : $"Final Mirror #{t - 1}", "Shoot Targets + Mirrors 45°/135°");
            }
            GameObject masterPed = SpawnModel("SpaceHoloConsole", new Vector3(1.65f, 0f, 0.65f), Quaternion.identity, Vector3.one * 0.9f, mats);
            masterPed.name = "CombinedMasterPedestal"; AddBoxColliderToBounds(masterPed, false, 0.08f);
            masterPed.AddComponent<Stage100UltimateNode>().ConfigureUltimateNode(ctrl, UltimateRole.CombinedMaster, 0,
                "Combined Master Cipher", "Enter Combined Code 1947.");

            KeyItem k1 = SpawnThemedKey(Stage100UltimateController.Key1Id, "Origin Detective Key", "Found beneath Floor Panel #4.", new Vector3(-1.0f, 0.55f, -1.35f), mats, "BrassAccent", Palette.KeyBrass);
            KeyItem k2 = SpawnThemedKey(Stage100UltimateController.Key2Id, "Origin Chain Key", "4-step clue chain reward.", new Vector3(-1.6f, 0.95f, 0.45f), mats, "SilverChrome", Palette.KeySilver);
            KeyItem k3 = SpawnThemedKey(Stage100UltimateController.Key3Id, "Origin Laser Key", "Targets + Laser Mirror reward.", new Vector3(1.85f, 0.95f, 2.15f), mats, "HoloCyan", Palette.CyberNeon);
            KeyItem k4 = SpawnThemedKey(Stage100UltimateController.Key4Id, "Origin Crown Key", "Combined 1947 cipher key.", new Vector3(1.65f, 1.05f, 0.65f), mats, "GoldAccent", Palette.KeyGold);
            ctrl.ConfigureUltimate(k1, k2, k3, k4, locker.GetComponentInChildren<PasswordLockController>());

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage100_Room.unity");
        }
    }
}
