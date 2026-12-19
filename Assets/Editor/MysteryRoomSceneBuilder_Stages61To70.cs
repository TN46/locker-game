using System.Collections.Generic;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MysteryRoomPuzzle.Editor
{
    public static partial class MysteryRoomSceneBuilder
    {
        // -------------------------------------------------------------------
        // STAGE 61 – THE LIVING PORTRAITS
        // -------------------------------------------------------------------
        private static void BuildStage61Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(61, Palette.VelvetCurtain, 1.25f, 45f, -20f,
                "Stage61_Floor", "Stage61_Wall", "Stage61_Ceiling", "Stage61_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(61, "The Living Portraits",
                "Find the 5 gallery keepsakes and return each to the matching portrait to open Portrait #3's secret door.");

            var ctrlGo = new GameObject("Stage61_PortraitsController");
            var ctrl = ctrlGo.AddComponent<Stage61PortraitsController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.7f), Quaternion.identity, new Vector3(1.1f, 1f, 0.9f), mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.55f), Quaternion.identity, "GalleryGuide",
                "Portrait Genealogy", "1: King (Crown)\n2: Poet (Quill)\n3: Maestro (Violin)\n4: Explorer (Compass)\n5: Scholar (Monocle)",
                "Match each portrait title cleanly with its keepsake: Crown, Quill, Violin, Compass, Monocle.", mats);

            string[] models = { "FinalReward", "ClueNote", "GrandPiano", "BrakeConsole", "HoloCrystal" };
            for (int i = 0; i < 5; i++)
            {
                Vector3 pos = i < 3 ? new Vector3(-2.3f + i * 0.35f, 0.84f, 0.92f) : new Vector3(1.8f + (i - 3) * 0.45f, 0.28f, -1.5f);
                SpawnCollectibleItem(models[i], Stage61PortraitsController.KeepsakeIds[i], Stage61PortraitsController.KeepsakeNames[i],
                    $"Gallery heirloom #{i + 1}: {Stage61PortraitsController.KeepsakeNames[i]}.", pos, mats, Palette.BrassHighlight, true, "icon_key_gold.png", Vector3.one * 0.5f);
            }

            string[] pTitles = { "Portrait #1: The King", "Portrait #2: The Poet", "Portrait #3: The Maestro", "Portrait #4: The Explorer", "Portrait #5: The Scholar" };
            Transform door3 = null;
            for (int i = 0; i < 5; i++)
            {
                float x = -2.0f + i * 1.0f;
                GameObject frame = SpawnModel("FramedPicture", new Vector3(x, 1.55f, 3.25f), Quaternion.identity, Vector3.one * 0.95f, mats);
                frame.name = $"LivingPortrait_{i + 1}";
                AddBoxColliderToBounds(frame, false, 0.08f);
                GameObject lamp = SpawnModel("CandleFlame", new Vector3(x, 2.25f, 3.15f), Quaternion.identity, Vector3.one * 0.55f, mats);
                frame.AddComponent<Stage61PortraitProp>().ConfigurePortrait(ctrl, i, pTitles[i],
                    $"Needs: {Stage61PortraitsController.KeepsakeNames[i]}.", lamp.GetComponentInChildren<Renderer>());
                if (i == 2) door3 = frame.transform;
            }

            KeyItem key = SpawnStageKey(Stage61PortraitsController.KeyId, "Gallery Master Key", "Revealed behind Portrait #3 once all five calm.",
                new Vector3(0f, 1.15f, 3.0f), mats, "KeyMetal", false);
            ctrl.ConfigureGallery(door3, key);

            var locker = CreateKeyholeLocker(61, "Stage61_Locker", new Vector3(2.45f, 0f, 1.3f), -130f, mats, "top_keyhole", "Gallery Lock", Stage61PortraitsController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage61_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 62 – THE SILENT CINEMA
        // -------------------------------------------------------------------
        private static void BuildStage62Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(62, Palette.CinemaSepia, 1.2f, 45f, 20f,
                "Stage62_Floor", "Stage62_Wall", "Stage62_Ceiling", "Stage62_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(62, "The Silent Cinema",
                "Collect Acts I-IV film reels around the auditorium, splice them in order on the Projector, and unlock the safe.");

            var locker = CreatePasswordLocker(62, new Vector3(2.45f, 0f, 1.85f), 200f, mats,
                Stage62CinemaController.CinemaCode, "____", "CINEMA SAFE CODE", "Wrong Code! Play the full film first.");
            var ctrlGo = new GameObject("Stage62_CinemaController");
            var ctrl = ctrlGo.AddComponent<Stage62CinemaController>();

            GameObject proj = SpawnModel("CinemaProjector", new Vector3(0f, 0f, 0.9f), Quaternion.identity, Vector3.one, mats);
            proj.name = "CinemaProjectorStation";
            AddBoxColliderToBounds(proj, false, 0.08f);
            proj.AddComponent<Stage62CinemaNode>().ConfigureCinemaNode(ctrl, -1, "Film Projector", "Load Acts I -> IV and project the final film.");

            TextMeshPro screenTxt = SpawnTextPlaque(new Vector3(0f, 1.65f, 3.38f), Quaternion.Euler(90f, 180f, 0f), "CinemaScreen",
                "SILVER SCREEN\n(Insert Acts I - IV)", mats, Palette.ObsidianBg, new Vector2(3.6f, 2.2f), 0.14f)
                .GetComponentInChildren<TextMeshPro>();
            ctrl.ConfigureCinema(locker.GetComponentInChildren<PasswordLockController>(), screenTxt);

            Vector3[] reelPos = { new Vector3(-2.3f, 0.84f, 0.6f), new Vector3(-2.5f, 0.28f, -1.6f), new Vector3(2.1f, 0.28f, -1.5f), new Vector3(1.5f, 0.28f, 2.6f) };
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.3f, 0f, 0.6f), Quaternion.identity, new Vector3(0.95f, 1f, 0.85f), mats));
            for (int i = 0; i < 4; i++)
            {
                SpawnCollectibleItem("StoneWheel", Stage62CinemaController.ReelIds[i], Stage62CinemaController.ReelTitles[i],
                    $"Missing cinema reel: {Stage62CinemaController.ReelTitles[i]}.", reelPos[i], mats, Palette.BrassHighlight, true, "icon_key_gold.png", Vector3.one * 0.45f);
            }

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage62_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 63 – THE ALCHEMIST'S BALANCE
        // -------------------------------------------------------------------
        private static void BuildStage63Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(63, Palette.CathedralViolet, 1.25f, 45f, -25f,
                "Stage63_Floor", "Stage63_Wall", "Stage63_Ceiling", "Stage63_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(63, "The Alchemist's Balance",
                "Compute the three elixir weight totals from the Alchemy Ledger and balance Scales A=12g, B=15g, C=9g.");

            var ctrlGo = new GameObject("Stage63_AlchemyController");
            var ctrl = ctrlGo.AddComponent<Stage63AlchemyController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, new Vector3(1.05f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, "AlchemyLedger",
                "Transmutation Weights", "SCALE A = 3g + 9g (12g)\nSCALE B = 5g + 10g (15g)\nSCALE C = 2g + 7g (9g)",
                "Equalize simultaneously: Scale A = 12g, Scale B = 15g, Scale C = 9g.", mats);

            for (int i = 0; i < 3; i++)
            {
                GameObject sc = SpawnModel("BalanceScaleBase", new Vector3(-1.1f + i * 1.1f, 0f, 2.65f), Quaternion.identity, Vector3.one, mats);
                sc.name = $"AlchemyScale_{(char)('A' + i)}";
                AddBoxColliderToBounds(sc, false, 0.06f);
                sc.AddComponent<Stage63AlchemyScale>().ConfigureScale(ctrl, i, $"Scale {(char)('A' + i)}", $"Click or use HUD to set Scale {(char)('A' + i)} weight.");
            }

            KeyItem key = SpawnStageKey(Stage63AlchemyController.KeyId, "Transmuted Golden Key", "Transmuted inside the crucible once all 3 scales balanced.",
                new Vector3(0f, 0.95f, 2.15f), mats, "KeyMetal", false);
            ctrl.ConfigureAlchemy(key);

            var locker = CreateKeyholeLocker(63, "Stage63_Locker", new Vector3(2.45f, 0f, 1.3f), -130f, mats, "top_keyhole", "Alchemy Lock", Stage63AlchemyController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage63_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 64 – THE MECHANICAL OCEAN
        // -------------------------------------------------------------------
        private static void BuildStage64Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(64, Palette.OceanTeal, 1.25f, 45f, 25f,
                "Stage64_Floor", "Stage64_Wall", "Stage64_Ceiling", "Stage64_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(64, "The Mechanical Ocean",
                "Set the 3 Hydraulic Floodgates to Chamber A=100%, B=50%, C=100% to float the sealed key capsule.");

            var ctrlGo = new GameObject("Stage64_MechOceanController");
            var ctrl = ctrlGo.AddComponent<Stage64MechOceanController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, new Vector3(1.05f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, "OceanSchematic",
                "Buoyancy Schematic", "CHAMBER A: 100%\nCHAMBER B: 50%\nCHAMBER C: 100%",
                "Target Fluid Levels: Chamber A = 100%, Chamber B = 50%, Chamber C = 100%.", mats);

            Transform capsule = null;
            for (int i = 0; i < 3; i++)
            {
                float x = -1.1f + i * 1.1f;
                AddBoxColliderToBounds(SpawnModel("WaterTank", new Vector3(x, 0f, 2.75f), Quaternion.identity, Vector3.one * 0.85f, mats));
                GameObject gate = SpawnModel("PipeValve", new Vector3(x, 0.95f, 2.15f), Quaternion.identity, Vector3.one, mats);
                gate.name = $"Floodgate_{(char)('A' + i)}";
                AddBoxColliderToBounds(gate, false, 0.08f);
                gate.AddComponent<Stage64OceanValve>().ConfigureGate(ctrl, i, $"Floodgate {(char)('A' + i)}", $"Cycle Chamber {(char)('A' + i)} (0% -> 50% -> 100%).");
                if (i == 2) capsule = SpawnModel("HoloCrystal", new Vector3(x, 0.35f, 2.75f), Quaternion.identity, Vector3.one * 0.65f, mats).transform;
            }

            KeyItem key = SpawnStageKey(Stage64MechOceanController.KeyId, "Mechanical Ocean Key", "Floated to the surface of Chamber C.",
                new Vector3(1.1f, 1.32f, 2.35f), mats, "KeyMetal", false);
            ctrl.ConfigureOcean(capsule, key);

            var locker = CreateKeyholeLocker(64, "Stage64_Locker", new Vector3(2.45f, 0f, 1.3f), -130f, mats, "top_keyhole", "Ocean Lock", Stage64MechOceanController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage64_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 65 – THE FINAL VERDICT
        // -------------------------------------------------------------------
        private static void BuildStage65Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(65, Palette.CourtroomMahog, 1.25f, 45f, -20f,
                "Stage65_Floor", "Stage65_Wall", "Stage65_Ceiling", "Stage65_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(65, "The Final Verdict",
                "Cross-examine testimonies and exhibits, accuse the guilty party + contradiction + timestamp, and strike the Gavel.");

            var ctrlGo = new GameObject("Stage65_VerdictController");
            var ctrl = ctrlGo.AddComponent<Stage65VerdictController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, new Vector3(1.1f, 1f, 0.9f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, "CourtCaseFile",
                "Courtroom Evidence Brief", "BUTLER: Kitchen until 9 AM.\nDRIVER: Garage log 11:30.\nACCOUNTANT: Signed Forged Receipt at 10:15!",
                "Contradiction Brief: The Accountant claimed total absence, but his Forged Receipt stamp matches the 10:15 Watch!", mats);

            string[] vTitles = { "Suspect Selector", "Exhibit Selector", "Alibi Time Selector", "Judge's Gavel" };
            for (int i = 0; i < 4; i++)
            {
                GameObject nGo = SpawnModel(i == 3 ? "BrakeConsole" : "ClueNote", new Vector3(-1.35f + i * 0.9f, 0.88f, 2.55f), Quaternion.identity, Vector3.one * 0.95f, mats);
                nGo.name = $"CourtNode_{i}";
                AddBoxColliderToBounds(nGo, false, 0.08f);
                nGo.AddComponent<Stage65VerdictNode>().ConfigureVerdictNode(ctrl, i, vTitles[i], vTitles[i]);
            }

            KeyItem key = SpawnStageKey(Stage65VerdictController.KeyId, "Judge's Vault Key", "Unlocked beneath the Magistrate's bench on Guilty Verdict.",
                new Vector3(1.35f, 1.15f, 2.35f), mats, "KeyMetal", false);
            ctrl.ConfigureVerdict(key);

            var locker = CreateKeyholeLocker(65, "Stage65_Locker", new Vector3(2.45f, 0f, 1.4f), -130f, mats, "top_keyhole", "Courtroom Lock", Stage65VerdictController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage65_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 66 – THE PARALLEL ROOM
        // -------------------------------------------------------------------
        private static void BuildStage66Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(66, Palette.ParallelCyan, 1.25f, 45f, 25f,
                "Stage66_Floor", "Stage66_Wall", "Stage66_Ceiling", "Stage66_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(66, "The Parallel Room",
                "Move the Stone Block and grab the Key in Reality A, shift to Reality B to open the Chest, then combine code 4692.");

            var locker = CreatePasswordLocker(66, new Vector3(2.45f, 0f, 1.9f), 200f, mats,
                Stage66ParallelRoomController.ParallelCode, "____", "PARALLEL CODE", "Wrong Parallel Code!");

            var ctrlGo = new GameObject("Stage66_ParallelController");
            var ctrl = ctrlGo.AddComponent<Stage66ParallelRoomController>();

            GameObject anchor = SpawnModel("HoloCrystal", new Vector3(-2.1f, 0.9f, 0.7f), Quaternion.identity, Vector3.one, mats);
            anchor.name = "RealityAnchor";
            AddBoxColliderToBounds(anchor, false, 0.08f);
            anchor.AddComponent<Stage66ParallelNode>().ConfigureParallelNode(ctrl, ParallelRole.ToggleReality,
                "Reality Shift Anchor", "Toggle between Reality A (Prime) and Reality B (Shadow).");

            var grpA = new GameObject("RealityA_Group");
            GameObject blockA = SpawnModel("MetalCrate", new Vector3(-0.7f, 0f, 2.55f), Quaternion.identity, Vector3.one, mats, null, grpA.transform);
            blockA.name = "StoneBlock_RealityA";
            AddBoxColliderToBounds(blockA, false, 0.06f);
            blockA.AddComponent<Stage66ParallelNode>().ConfigureParallelNode(ctrl, ParallelRole.PushStoneBlock,
                "Heavy Block (Reality A)", "Push across chasm to form bridge in Reality B.");

            KeyItem rKey = SpawnCollectibleItem("MysteryKey", Stage66ParallelRoomController.RealityKeyId, "Reality Key", "Opens the Parallel Chest inside Reality B.",
                new Vector3(0.95f, 0.95f, 2.45f), mats, Palette.ParallelCyan);
            rKey.transform.SetParent(grpA.transform, true);

            var grpB = new GameObject("RealityB_Group");
            TextMeshPro bTxt = SpawnTextPlaque(new Vector3(-0.7f, 1.15f, 2.55f), Quaternion.Euler(90f, 180f, 0f), "BridgeClueB",
                "CHASM UNBRIDGED", mats, Palette.ObsidianBg, new Vector2(1.4f, 0.8f), 0.14f).GetComponentInChildren<TextMeshPro>();
            bTxt.transform.parent.SetParent(grpB.transform, true);

            GameObject chestB = SpawnModel("SecretDrawer", new Vector3(0.95f, 0f, 2.55f), Quaternion.identity, Vector3.one, mats, null, grpB.transform);
            chestB.name = "ParallelChest_RealityB";
            AddBoxColliderToBounds(chestB, false, 0.06f);
            chestB.AddComponent<Stage66ParallelNode>().ConfigureParallelNode(ctrl, ParallelRole.OpenRealityBChest,
                "Parallel Chest (Reality B)", "Requires Reality Key from Reality A.");

            TextMeshPro cTxt = SpawnTextPlaque(new Vector3(0.95f, 1.15f, 2.55f), Quaternion.Euler(90f, 180f, 0f), "ChestClueB",
                "CHEST LOCKED", mats, Palette.ObsidianBg, new Vector2(1.4f, 0.8f), 0.14f).GetComponentInChildren<TextMeshPro>();
            cTxt.transform.parent.SetParent(grpB.transform, true);

            ctrl.ConfigureParallel(grpA, grpB, blockA.transform, bTxt, cTxt);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage66_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 67 – THE STAINED CATHEDRAL
        // -------------------------------------------------------------------
        private static void BuildStage67Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(67, Palette.CathedralViolet, 1.3f, 45f, -20f,
                "Stage67_Floor", "Stage67_Wall", "Stage67_Ceiling", "Stage67_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(67, "The Stained Cathedral",
                "Set the Sun Angle Mirror to NOON, and align the three floor prisms: Cross -> Chalice -> Crown.");

            var ctrlGo = new GameObject("Stage67_CathedralController");
            var ctrl = ctrlGo.AddComponent<Stage67CathedralController>();

            for (int i = 0; i < 5; i++)
                SpawnModel("CathedralWindow", new Vector3(-2.4f + i * 1.2f, 0.2f, 3.35f), Quaternion.identity, Vector3.one, mats);

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, new Vector3(1.05f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, "CathedralHymn",
                "Stained Glass Prayer", "At High NOON light converges:\nPRISM 1: Cross\nPRISM 2: Chalice\nPRISM 3: Crown",
                "Align Sun Mirror to NOON and rotate Prisms 1-3 strictly to: Cross -> Chalice -> Crown.", mats);

            GameObject sun = SpawnModel("WallSwitch", new Vector3(-1.5f, 1.15f, 2.25f), Quaternion.identity, Vector3.one * 1.1f, mats);
            sun.name = "SunAngleMirror";
            AddBoxColliderToBounds(sun, false, 0.08f);
            sun.AddComponent<Stage67CathedralNode>().ConfigureCathedralNode(ctrl, CathedralRole.SunAngleDial, 0,
                "Sun Mirror Angle", "Cycles Dawn -> Noon -> Dusk.");

            for (int i = 0; i < 3; i++)
            {
                GameObject prism = SpawnModel("HoloCrystal", new Vector3(-0.6f + i * 0.8f, 0.85f, 2.35f), Quaternion.identity, Vector3.one, mats);
                prism.name = $"FloorPrism_{i + 1}";
                AddBoxColliderToBounds(prism, false, 0.08f);
                prism.AddComponent<Stage67CathedralNode>().ConfigureCathedralNode(ctrl, CathedralRole.FloorPrism, i,
                    $"Floor Prism #{i + 1}", $"Cycles Crown / Cross / Chalice on Prism #{i + 1}.");
            }

            KeyItem key = SpawnStageKey(Stage67CathedralController.KeyId, "Cathedral Altar Key", "Manifested at the convergence of stained light.",
                new Vector3(0.2f, 0.45f, 2.95f), mats, "KeyMetal", false);
            ctrl.ConfigureCathedral(key);

            var locker = CreateKeyholeLocker(67, "Stage67_Locker", new Vector3(2.45f, 0f, 1.3f), -130f, mats, "top_keyhole", "Cathedral Lock", Stage67CathedralController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage67_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 68 – THE MASTER COLLECTOR (GRAND ESTATE)
        // -------------------------------------------------------------------
        private static void BuildStage68Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(68, Palette.BrassHighlight, 1.25f, 45f, 20f,
                "Stage68_Floor", "Stage68_Wall", "Stage68_Ceiling", "Stage68_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(68, "The Grand Estate",
                "Unlock the 4 estate alcoves in order (North -> East -> South -> West), collect all 4 relics, and unite them.");

            var locker = CreateExternalLocker(68, "Stage68_Locker", new Vector3(2.55f, 0f, 2.0f), 195f, mats);
            var ctrlGo = new GameObject("Stage68_CollectorController");
            var ctrl = ctrlGo.AddComponent<Stage68CollectorController>();

            Vector3[] alcovePos =
            {
                new Vector3(0f, 0f, 2.85f),   // North
                new Vector3(2.65f, 0f, 0f),   // East
                new Vector3(0f, 0f, -2.85f),  // South
                new Vector3(-2.65f, 0f, 0f)   // West
            };
            var relics = new KeyItem[4];
            string[] rModels = { "MetalRelic", "HoloCrystal", "CeramicCup", "FinalReward" };
            for (int i = 0; i < 4; i++)
            {
                GameObject ped = SpawnModel("ArtifactPedestal", alcovePos[i], Quaternion.identity, new Vector3(0.8f, 0.9f, 0.8f), mats);
                ped.name = $"AlcoveShrine_{i + 1}";
                AddBoxColliderToBounds(ped, false, 0.06f);
                ped.AddComponent<Stage68CollectorNode>().ConfigureAlcove(ctrl, i, $"Alcove #{i + 1} Shrine", $"Compass Shrine #{i + 1}.");
                relics[i] = SpawnCollectibleItem(rModels[i], Stage68CollectorController.RelicIds[i], Stage68CollectorController.RelicNames[i],
                    $"Estate Artifact #{i + 1}: {Stage68CollectorController.RelicNames[i]}.", alcovePos[i] + Vector3.up * 0.96f, mats, Palette.BrassHighlight, false);
            }

            GameObject centerPed = SpawnModel("ArtifactPedestal", new Vector3(0f, 0f, 0.45f), Quaternion.identity, new Vector3(1.1f, 1.05f, 1.1f), mats);
            centerPed.name = "EstateCentralPedestal";
            AddBoxColliderToBounds(centerPed, false, 0.08f);
            centerPed.AddComponent<Stage68CollectorNode>().ConfigureAlcove(ctrl, 4, "Central Estate Pedestal", "Unite all 4 Estate Relics.");
            ctrl.ConfigureCollector(locker, relics);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage68_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 69 – THE LOCKSMITH'S GAUNTLET
        // -------------------------------------------------------------------
        private static void BuildStage69Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(69, Palette.VaultSteel, 1.25f, 45f, -20f,
                "Stage69_Floor", "Stage69_Wall", "Stage69_Ceiling", "Stage69_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(69, "The Locksmith's Gauntlet",
                "Conquer the 3-stage gauntlet: Mechanical Dial (529) -> Celestial Symbols (Moon-Star-Sun) -> Pins (2-4-1-3).");

            var ctrlGo = new GameObject("Stage69_LocksmithController");
            var ctrl = ctrlGo.AddComponent<Stage69LocksmithController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.7f), Quaternion.identity, new Vector3(1.1f, 1f, 0.9f), mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.7f), Quaternion.identity, "GauntletBlueprints",
                "Master Lock Blueprints", "PHASE 1 DIAL: 529\nPHASE 2 SYMBOLS: Moon -> Star -> Sun\nPHASE 3 PINS: 2 -> 4 -> 1 -> 3",
                "Gauntlet Blueprint: Clear Mechanical (529), Symbols (Moon->Star->Sun), then Sequence Pins (2-4-1-3).", mats);

            GameObject dGo = SpawnModel("WallSwitch", new Vector3(-1.55f, 1.05f, 2.55f), Quaternion.identity, Vector3.one * 1.15f, mats);
            dGo.name = "MechDialSwitch";
            AddBoxColliderToBounds(dGo, false, 0.08f);
            dGo.AddComponent<Stage69LockNode>().ConfigureLockNode(ctrl, LocksmithRole.MechDial, 0, "Mechanical Tumbler Dial", "Steps through dial codes toward 529.");

            string[] symNames = { "Moon Symbol", "Star Symbol", "Sun Symbol" };
            for (int i = 0; i < 3; i++)
            {
                GameObject sGo = SpawnModel("HoloCrystal", new Vector3(-0.75f + i * 0.55f, 1.05f, 2.55f), Quaternion.identity, Vector3.one * 0.75f, mats);
                sGo.name = $"SymbolWheel_{symNames[i]}";
                AddBoxColliderToBounds(sGo, false, 0.08f);
                sGo.AddComponent<Stage69LockNode>().ConfigureLockNode(ctrl, LocksmithRole.SymbolWheel, i, symNames[i], symNames[i]);
            }
            for (int p = 1; p <= 4; p++)
            {
                GameObject pGo = SpawnModel("WallSwitch", new Vector3(0.65f + (p - 1) * 0.42f, 1.05f, 2.55f), Quaternion.identity, Vector3.one, mats);
                pGo.name = $"SequencePin_{p}";
                AddBoxColliderToBounds(pGo, false, 0.08f);
                pGo.AddComponent<Stage69LockNode>().ConfigureLockNode(ctrl, LocksmithRole.SequencePin, p, $"Pin #{p}", $"Sequence pin {p}");
            }

            KeyItem key = SpawnStageKey(Stage69LocksmithController.KeyId, "Locksmith Master Key", "Released after beating all 3 security phases.",
                new Vector3(0f, 0.85f, 2.95f), mats, "KeyMetal", false);
            ctrl.ConfigureGauntlet(key);

            var locker = CreateKeyholeLocker(69, "Stage69_Locker", new Vector3(2.45f, 0f, 1.3f), -130f, mats, "top_keyhole", "Gauntlet Lock", Stage69LocksmithController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage69_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 70 – THE ORIGIN CHAMBER (ULTIMATE BOSS FINALE)
        // -------------------------------------------------------------------
        private static void BuildStage70Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(70, Palette.BrassHighlight, 1.35f, 45f, 15f,
                "Stage70_Floor", "Stage70_Wall", "Stage70_Ceiling", "Stage70_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(70, "The Origin Chamber",
                "Conquer all 4 Ancient Chambers, collect the 4 Origin Relics, and unlock the Ultimate Stage 70 Vault!");

            var locker = CreateExternalLocker(70, "Stage70_UltimateLocker", new Vector3(0f, 0f, 3.15f), 180f, mats, finalReward: true);
            var ctrlGo = new GameObject("Stage70_OriginBossController");
            var ctrl = ctrlGo.AddComponent<Stage70OriginBossController>();

            Vector3[] cPos =
            {
                new Vector3(-2.45f, 0f, 2.45f),
                new Vector3(2.45f, 0f, 2.45f),
                new Vector3(-2.45f, 0f, -1.65f),
                new Vector3(2.45f, 0f, -1.65f)
            };
            string[] rModels = { "MetalRelic", "HoloCrystal", "StoneWheel", "FinalReward" };
            var relics = new KeyItem[4];
            for (int i = 0; i < 4; i++)
            {
                GameObject shrine = SpawnModel("ArtifactPedestal", cPos[i], Quaternion.identity, new Vector3(0.85f, 1.0f, 0.85f), mats);
                shrine.name = $"OriginChamber_{i + 1}";
                AddBoxColliderToBounds(shrine, false, 0.06f);
                shrine.AddComponent<Stage70OriginNode>().ConfigureOriginNode(ctrl, i,
                    $"Ancient Chamber #{i + 1}", $"Trial guarding '{Stage70OriginBossController.RelicNames[i]}'.");
                relics[i] = SpawnCollectibleItem(rModels[i], Stage70OriginBossController.RelicIds[i],
                    Stage70OriginBossController.RelicNames[i], $"Grand Relic {i + 1}/4.",
                    cPos[i] + Vector3.up * 1.05f, mats, Palette.BrassHighlight, false);
            }

            GameObject originPed = SpawnModel("ArtifactPedestal", new Vector3(0f, 0f, 1.25f), Quaternion.identity, new Vector3(1.15f, 1.15f, 1.15f), mats);
            originPed.name = "OriginGrandPedestal";
            AddBoxColliderToBounds(originPed, false, 0.08f);
            originPed.AddComponent<Stage70OriginNode>().ConfigureOriginNode(ctrl, 4,
                "Grand Origin Pedestal", "Unite Obsidian Seal, Celestial Prism, Chrono Gear, and Origin Crown.");
            ctrl.ConfigureOrigin(locker, relics);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage70_Room.unity");
        }
    }
}
