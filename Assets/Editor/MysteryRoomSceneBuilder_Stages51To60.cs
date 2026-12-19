using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MysteryRoomPuzzle.Editor
{
    public static partial class MysteryRoomSceneBuilder
    {
        // -------------------------------------------------------------------
        // STAGE 51 – THE BURIED TEMPLE
        // -------------------------------------------------------------------
        private static void BuildStage51Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(51, Palette.MuseumSandstone, 1.25f, 45f, -25f,
                "Stage51_Floor", "Stage51_Wall", "Stage51_Ceiling", "Stage51_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(51, "The Buried Temple",
                "Collect the Excavation Brush, clear the 4 sand mounds, assemble the 3 map fragments, and dig Vault Spot #3.");

            var ctrlGo = new GameObject("Stage51_TempleController");
            var ctrl = ctrlGo.AddComponent<Stage51TempleSandController>();

            AddBoxColliderToBounds(SpawnModel("MetalCrate", new Vector3(-2.3f, 0f, -0.5f), Quaternion.identity, Vector3.one, mats));
            SpawnCollectibleItem("Candle", Stage51TempleSandController.BrushId, "Excavation Brush", "Archaeologist bristle brush for clearing temple sand.",
                new Vector3(-2.3f, 0.72f, -0.5f), mats, Palette.BrassHighlight);

            var mounds = new GameObject[4];
            var frags = new KeyItem[3];
            for (int i = 0; i < 4; i++)
            {
                float x = -1.65f + i * 1.1f;
                mounds[i] = SpawnModel("SandMound", new Vector3(x, 0f, 1.4f), Quaternion.identity, Vector3.one, mats);
                mounds[i].name = $"SandMound_{i + 1}";
                AddBoxColliderToBounds(mounds[i], false, 0.06f);
                mounds[i].AddComponent<Stage51ExcavationNode>().ConfigureExcavation(ctrl, ExcavationRole.SandMound, i,
                    $"Sand Mound #{i + 1}", $"Buried sand pile #{i + 1} — requires Excavation Brush.");

                if (i < 3)
                {
                    frags[i] = SpawnCollectibleItem("ClueNote", Stage51TempleSandController.FragmentIds[i],
                        $"Map Fragment #{i + 1}", $"Ancient temple map piece {i + 1}/3.",
                        new Vector3(x, 0.25f, 1.4f), mats, Palette.BrassHighlight, false);
                }
            }

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 2.5f), Quaternion.identity, new Vector3(1.05f, 1f, 0.85f), mats));
            GameObject mapTbl = SpawnModel("ClueNote", new Vector3(-2.1f, 0.82f, 2.5f), Quaternion.identity, Vector3.one * 1.5f, mats);
            mapTbl.name = "MapReconstructionPedestal";
            AddBoxColliderToBounds(mapTbl, false, 0.08f);
            mapTbl.AddComponent<Stage51ExcavationNode>().ConfigureExcavation(ctrl, ExcavationRole.MapTable, 0,
                "Ancient Map Table", "Combine all 3 unearthed Map Fragments here.");

            for (int i = 0; i < 3; i++)
            {
                GameObject spot = SpawnModel("FloorTile", new Vector3(-0.6f + i * 0.9f, 0.03f, 2.85f), Quaternion.identity, Vector3.one * 0.85f, mats);
                spot.name = $"VaultMarker_{i + 1}";
                AddBoxColliderToBounds(spot, false, 0.06f);
                spot.AddComponent<Stage51ExcavationNode>().ConfigureExcavation(ctrl, ExcavationRole.VaultSpot, i,
                    $"Sun Pillar Spot #{i + 1}", i == 2 ? "Sun Pillar Marker #3 (Map X Target)." : $"Sun Pillar Marker #{i + 1}.");
            }

            KeyItem key = SpawnStageKey(Stage51TempleSandController.KeyId, "Golden Temple Key", "Unearthed from Vault Marker #3.",
                new Vector3(1.2f, 0.30f, 2.85f), mats, "KeyMetal", false);
            ctrl.ConfigureTemple(mounds, frags, key);

            var locker = CreateKeyholeLocker(51, "Stage51_Locker", new Vector3(2.45f, 0f, 1.5f), -130f, mats, "top_keyhole", "Temple Lock", Stage51TempleSandController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage51_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 52 – THE FROZEN SECRET
        // -------------------------------------------------------------------
        private static void BuildStage52Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(52, Palette.IceCrystal, 1.25f, 45f, 20f,
                "Stage52_Floor", "Stage52_Wall", "Stage52_Ceiling", "Stage52_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(52, "The Frozen Secret",
                "Set Heater to MELT (HIGH), divert Water Channel to RIGHT, and melt the Key Ice Block.");

            var ctrlGo = new GameObject("Stage52_FrozenController");
            var ctrl = ctrlGo.AddComponent<Stage52FrozenSecretController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.8f), Quaternion.identity, new Vector3(1f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.8f), Quaternion.identity, "ThermalClue",
                "Cryo Control Manual", "HEATER -> MELT (HIGH)\nCHANNEL -> RIGHT\nTARGET -> Key Ice Block",
                "Cryo Spec: Turn Heater to MELT (HIGH) and route Channel Valve RIGHT before melting the Key Ice Block.", mats);

            GameObject heater = SpawnModel("WallSwitch", new Vector3(-1.3f, 1.1f, 2.2f), Quaternion.identity, Vector3.one * 1.1f, mats);
            heater.name = "HeaterControl";
            AddBoxColliderToBounds(heater, false, 0.08f);
            heater.AddComponent<Stage52FrozenNode>().ConfigureFrozenNode(ctrl, FrozenNodeRole.HeaterControl, 0, "Heater Output Dial", "Cycles OFF -> WARM -> MELT.");

            GameObject valve = SpawnModel("PipeValve", new Vector3(-0.3f, 1.1f, 2.2f), Quaternion.identity, Vector3.one * 1.1f, mats);
            valve.name = "WaterChannelValve";
            AddBoxColliderToBounds(valve, false, 0.08f);
            valve.AddComponent<Stage52FrozenNode>().ConfigureFrozenNode(ctrl, FrozenNodeRole.ChannelValve, 0, "Meltwater Channel Valve", "Toggles meltwater between LEFT drain & RIGHT basin.");

            GameObject decoyIce = SpawnModel("IceBlock", new Vector3(0.55f, 0.02f, 2.65f), Quaternion.identity, Vector3.one * 0.85f, mats);
            decoyIce.name = "DecoyIceBlock";
            AddBoxColliderToBounds(decoyIce, false, 0.06f);
            decoyIce.AddComponent<Stage52FrozenNode>().ConfigureFrozenNode(ctrl, FrozenNodeRole.IceBlock, 0, "Left Decoy Ice Block", "Suspiciously empty left ice block.");

            GameObject keyIce = SpawnModel("IceBlock", new Vector3(1.65f, 0.02f, 2.65f), Quaternion.identity, Vector3.one * 0.9f, mats);
            keyIce.name = "KeyIceBlock";
            AddBoxColliderToBounds(keyIce, false, 0.06f);
            keyIce.AddComponent<Stage52FrozenNode>().ConfigureFrozenNode(ctrl, FrozenNodeRole.IceBlock, 1, "Right Key Ice Block", "A golden key gleams frozen inside this block!");

            KeyItem key = SpawnStageKey(Stage52FrozenSecretController.KeyId, "Frozen Golden Key", "Freed from the melted Right Key Ice Block.",
                new Vector3(1.65f, 0.28f, 2.25f), mats, "KeyMetal", false);
            ctrl.ConfigureFrozen(keyIce, key);

            var locker = CreateKeyholeLocker(52, "Stage52_Locker", new Vector3(2.45f, 0f, -1.2f), -45f, mats, "top_keyhole", "Cryo Lock", Stage52FrozenSecretController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage52_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 53 – THE CHESSMASTER'S ROOM
        // -------------------------------------------------------------------
        private static void BuildStage53Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(53, Palette.CourtroomMahog, 1.25f, 45f, -20f,
                "Stage53_Floor", "Stage53_Wall", "Stage53_Ceiling", "Stage53_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(53, "The Chessmaster's Room",
                "Deliver Checkmate in 2 moves (max 3 attempts): Move White Rook to H5, then White Queen to G7.");

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(0f, 0f, 2.15f), Quaternion.identity, new Vector3(1.35f, 1f, 1.25f), mats));
            GameObject board = SpawnModel("ChessBoardSet", new Vector3(0f, 0.78f, 2.15f), Quaternion.identity, Vector3.one * 1.1f, mats);
            AddBoxColliderToBounds(board);

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.7f), Quaternion.identity, new Vector3(1f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.7f), Quaternion.identity, "ChessScoreboard",
                "Grandmaster Mate-in-2", "1. White Rook -> H5+\n2. White Queen -> G7#",
                "Grandmaster Sequence: 1st Move: White Rook to H5. 2nd Move: White Queen to G7 (Checkmate!).", mats);

            var ctrlGo = new GameObject("Stage53_ChessmasterController");
            var ctrl = ctrlGo.AddComponent<Stage53ChessmasterController>();

            string[] pModels = { "ChessRook", "SmallStatue", "ChessBishop", "ChessKnight" };
            string[] pNames = { "White Rook (H1->H5)", "White Queen (D4->G7)", "White Bishop", "White Knight" };
            Transform rookTr = null, queenTr = null;
            for (int i = 0; i < 4; i++)
            {
                GameObject p = SpawnModel(pModels[i], new Vector3(-0.6f + i * 0.4f, 0.86f, 1.75f), Quaternion.identity, Vector3.one * 0.85f, mats);
                p.name = $"ChessPiece_{i}";
                AddBoxColliderToBounds(p, false, 0.06f);
                p.AddComponent<Stage53ChessPieceNode>().ConfigurePiece(ctrl, i, pNames[i], $"Interactive chessman: {pNames[i]}.");
                if (i == 0) rookTr = p.transform;
                if (i == 1) queenTr = p.transform;
            }

            CreateSimpleDrawerCabinet(new Vector3(1.55f, 0f, 2.15f), 180f, mats, out Transform drawer);
            KeyItem key = SpawnStageKey(Stage53ChessmasterController.KeyId, "Ivory Chess Key", "Revealed inside the secret compartment after Checkmate.",
                new Vector3(1.55f, 0.98f, 2.15f), mats, "KeyMetal", false);
            ctrl.ConfigureChessmaster(rookTr, queenTr, drawer, key);

            var locker = CreateKeyholeLocker(53, "Stage53_Locker", new Vector3(2.45f, 0f, 1.2f), -125f, mats, "top_keyhole", "Chess Lock", Stage53ChessmasterController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage53_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 54 – THE AQUARIUM KEEPER
        // -------------------------------------------------------------------
        private static void BuildStage54Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(54, Palette.OceanTeal, 1.25f, 45f, 30f,
                "Stage54_Floor", "Stage54_Wall", "Stage54_Ceiling", "Stage54_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(54, "The Aquarium Keeper",
                "Collect the 3 fish foods, feed each matching tank, and set Valves: OPEN / OPEN / DIVERT.");

            var ctrlGo = new GameObject("Stage54_AquariumController");
            var ctrl = ctrlGo.AddComponent<Stage54AquariumController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.65f), Quaternion.identity, new Vector3(1.25f, 1f, 0.95f), mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.45f), Quaternion.identity, "AquariumChart",
                "Keeper Diet & Flow Chart", "TANK 1: Seaweed (OPEN)\nTANK 2: Pellets (OPEN)\nTANK 3: Brine (DIVERT)",
                "Feed: Tank 1=Kelp Seaweed, Tank 2=Marine Pellets, Tank 3=Brine Shrimp. Valves: OPEN, OPEN, DIVERT.", mats);

            Color[] foodColors = { Palette.EmeraldSuccess, Palette.BrassHighlight, Palette.BookRed };
            for (int i = 0; i < 3; i++)
            {
                SpawnCollectibleItem("ChemBottle", Stage54AquariumController.FoodIds[i], Stage54AquariumController.FoodNames[i],
                    $"Fish diet bottle: {Stage54AquariumController.FoodNames[i]}.",
                    new Vector3(-2.45f + i * 0.38f, 0.84f, 0.88f), mats, foodColors[i]);

                float x = -1.1f + i * 1.1f;
                GameObject tank = SpawnModel("WaterTank", new Vector3(x, 0f, 2.75f), Quaternion.identity, Vector3.one * 0.85f, mats);
                tank.name = $"FishTank_{i + 1}";
                AddBoxColliderToBounds(tank, false, 0.05f);
                tank.AddComponent<Stage54AquariumNode>().ConfigureAquaNode(ctrl, AquaRole.FishTankFeed, i,
                    $"Fish Tank #{i + 1}", $"Needs matching food #{i + 1} ({Stage54AquariumController.FoodNames[i]}).");

                GameObject valve = SpawnModel("PipeValve", new Vector3(x, 0.95f, 2.15f), Quaternion.identity, Vector3.one, mats);
                valve.name = $"TankValve_{i + 1}";
                AddBoxColliderToBounds(valve, false, 0.08f);
                valve.AddComponent<Stage54AquariumNode>().ConfigureAquaNode(ctrl, AquaRole.TankValve, i,
                    $"Tank #{i + 1} Valve", $"Cycle Valve #{i + 1}: CLOSED / OPEN / DIVERT.");
            }

            KeyItem key = SpawnStageKey(Stage54AquariumController.KeyId, "Pearl Aquarium Key", "Retrieved by the aquarium fish once fed and routed.",
                new Vector3(1.1f, 0.35f, 2.25f), mats, "KeyMetal", false);
            ctrl.ConfigureAquarium(key);

            var locker = CreateKeyholeLocker(54, "Stage54_Locker", new Vector3(2.45f, 0f, 1.3f), -125f, mats, "top_keyhole", "Aquarium Lock", Stage54AquariumController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage54_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 55 – THE ENDLESS ELEVATOR
        // -------------------------------------------------------------------
        private static void BuildStage55Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(55, Palette.BrassAccent, 1.2f, 45f, -30f,
                "Stage55_Floor", "Stage55_Wall", "Stage55_Ceiling", "Stage55_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(55, "The Endless Elevator",
                "Check the symbol directory, visit Floors 7 -> 3 -> 12 in order, then ride to Secret Floor B9.");

            var ctrlGo = new GameObject("Stage55_ElevatorController");
            var ctrl = ctrlGo.AddComponent<Stage55ElevatorController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.8f), Quaternion.identity, new Vector3(1f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.8f), Quaternion.identity, "ElevatorDirectory",
                "Building Directory", "CROWN -> Floor 7\nTRIANGLE -> Floor 3\nSUN -> Floor 12\nFINAL -> Floor B9",
                "Lift Sequence: Crown (7) -> Triangle (3) -> Sun (12) unlocks Secret Floor B9.", mats);

            int[] floors = { 3, 5, 7, 12, -9 };
            for (int i = 0; i < floors.Length; i++)
            {
                int fl = floors[i];
                GameObject btn = SpawnModel("WallSwitch", new Vector3(-1.2f + i * 0.6f, 1.15f, 2.55f), Quaternion.identity, Vector3.one, mats);
                btn.name = fl == -9 ? "FloorBtn_B9" : $"FloorBtn_{fl}";
                AddBoxColliderToBounds(btn, false, 0.08f);
                string lbl = fl == -9 ? "Floor B9 (Secret)" : $"Floor {fl}";
                btn.AddComponent<Stage55ElevatorButton>().ConfigureFloorButton(ctrl, fl, lbl, $"Elevator button for {lbl}.");
            }

            KeyItem key = SpawnStageKey(Stage55ElevatorController.KeyId, "Elevator Master Key", "Revealed upon reaching Secret Floor B9.",
                new Vector3(0f, 0.85f, 2.85f), mats, "KeyMetal", false);
            ctrl.ConfigureElevator(key);

            var locker = CreateKeyholeLocker(55, "Stage55_Locker", new Vector3(2.45f, 0f, 1.5f), -135f, mats, "top_keyhole", "Lift Lock", Stage55ElevatorController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage55_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 56 – THE LAST LIGHTHOUSE
        // -------------------------------------------------------------------
        private static void BuildStage56Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(56, Palette.OceanTeal, 1.25f, 45f, 25f,
                "Stage56_Floor", "Stage56_Wall", "Stage56_Ceiling", "Stage56_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(56, "The Last Lighthouse",
                "Collect Lens and Amber Filter, install them on the Beacon, and transmit bearings 45° -> 135° -> 180°.");

            var locker = CreateExternalLocker(56, "Stage56_Locker", new Vector3(2.45f, 0f, 2.0f), 195f, mats);
            var ctrlGo = new GameObject("Stage56_LighthouseController");
            var ctrl = ctrlGo.AddComponent<Stage56LighthouseController>();

            GameObject rig = SpawnModel("ArtifactPedestal", new Vector3(0f, 0f, 2.55f), Quaternion.identity, new Vector3(0.9f, 1.2f, 0.9f), mats);
            AddBoxColliderToBounds(rig);

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.7f), Quaternion.identity, new Vector3(1.1f, 1f, 0.9f), mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.55f), Quaternion.identity, "CoastalChart",
                "Maritime Beacon Map", "1. Install Lens + Filter\n2. Signal 45 deg\n3. Signal 135 deg\n4. Signal 180 deg",
                "Coastal Chart: Install optics on beacon, then transmit signals strictly at 45° -> 135° -> 180°.", mats);

            SpawnCollectibleItem("HoloCrystal", Stage56LighthouseController.LensId, "Fresnel Lens", "Optical glass prism for lighthouse lamp.",
                new Vector3(-2.35f, 0.85f, 0.92f), mats, Palette.HoloCyan);
            SpawnCollectibleItem("ChemBottle", Stage56LighthouseController.FilterId, "Amber Filter", "Protective amber glass lens filter.",
                new Vector3(2.1f, 0.30f, -1.5f), mats, Palette.BrassHighlight);

            string[] lRoles = { "Install Optical Rig", "Rotate Beacon (+45°)", "Transmit Coastal Signal" };
            for (int i = 0; i < 3; i++)
            {
                GameObject nGo = SpawnModel("WallSwitch", new Vector3(-0.75f + i * 0.75f, 1.05f, 2.15f), Quaternion.identity, Vector3.one, mats);
                nGo.name = $"LighthouseNode_{i}";
                AddBoxColliderToBounds(nGo, false, 0.08f);
                nGo.AddComponent<Stage56LighthouseNode>().ConfigureLighthouseNode(ctrl, (LighthouseRole)i, lRoles[i], lRoles[i]);
            }
            ctrl.ConfigureLighthouse(locker, rig.transform);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage56_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 57 – THE CARNIVAL OF LIES
        // -------------------------------------------------------------------
        private static void BuildStage57Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(57, Palette.VelvetCurtain, 1.25f, 45f, -25f,
                "Stage57_Floor", "Stage57_Wall", "Stage57_Ceiling", "Stage57_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(57, "The Carnival of Lies",
                "Inspect all three booth riddles and claim the key from the one character who always tells the truth.");

            var ctrlGo = new GameObject("Stage57_CarnivalController");
            var ctrl = ctrlGo.AddComponent<Stage57CarnivalController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, new Vector3(1f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, "CarnivalRules",
                "Carnival Riddle Rules", "1 Liar | 1 Alternator | 1 Truth-Teller\nKey rests strictly inside\nthe Truth-Teller's Booth.",
                "Rule Poster: Red Clown always lies; Blue Mystic alternates; Gold Ringmaster is always truthful.", mats);

            string[] boothTitles = { "Booth #1: Red Clown", "Booth #2: Blue Mystic", "Booth #3: Gold Ringmaster" };
            string[] boothQuotes =
            {
                "Booth #1: 'Booth 2 holds the key. I never tell a lie!'",
                "Booth #2: 'Stmt A: Booth 1 lies. Stmt B: Booth 1 holds the key.'",
                "Booth #3: 'I speak only truth: Booth 3 guards the Master Carnival Key!'"
            };
            for (int i = 0; i < 3; i++)
            {
                GameObject booth = SpawnModel("PostMailbox", new Vector3(-1.35f + i * 1.35f, 0f, 2.75f), Quaternion.identity, Vector3.one * 1.2f, mats);
                booth.name = $"CarnivalBooth_{i + 1}";
                AddBoxColliderToBounds(booth, false, 0.06f);
                booth.AddComponent<Stage57CarnivalBooth>().ConfigureBooth(ctrl, i, boothTitles[i], boothQuotes[i]);
            }

            KeyItem key = SpawnStageKey(Stage57CarnivalController.KeyId, "Carnival Master Key", "Awarded for deducing the Truth-Teller Booth (#3).",
                new Vector3(1.35f, 1.35f, 2.25f), mats, "KeyMetal", false);
            ctrl.ConfigureCarnival(key);

            var locker = CreateKeyholeLocker(57, "Stage57_Locker", new Vector3(2.45f, 0f, 1.2f), -125f, mats, "top_keyhole", "Carnival Lock", Stage57CarnivalController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage57_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 58 – THE BLACKSMITH'S TRIAL
        // -------------------------------------------------------------------
        private static void BuildStage58Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(58, Palette.FlameOrange, 1.25f, 45f, 20f,
                "Stage58_Floor", "Stage58_Wall", "Stage58_Ceiling", "Stage58_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(58, "The Blacksmith's Trial",
                "Collect Ore and Key Mold, raise Furnace Heat to HIGH, smelt, hammer the Anvil 3x, and quench.");

            var ctrlGo = new GameObject("Stage58_BlacksmithController");
            var ctrl = ctrlGo.AddComponent<Stage58BlacksmithController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.7f), Quaternion.identity, new Vector3(1.1f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.55f), Quaternion.identity, "ForgeManual",
                "Master Smith Codex", "1. Collect Ore & Mold\n2. Heat HIGH -> Smelt\n3. Hammer Anvil x3\n4. Quench in Water",
                "Forging Order: Heat HIGH -> Smelt Ore & Mold -> Hammer Anvil 3 times -> Quench Tank.", mats);

            SpawnCollectibleItem("MetalRelic", Stage58BlacksmithController.OreId, "Raw Iron Ore", "High-carbon crucible ore ingot.",
                new Vector3(-2.4f, 0.84f, 0.9f), mats, Palette.VaultSteel);
            SpawnCollectibleItem("BrakeConsole", Stage58BlacksmithController.MoldId, "Master Key Mold", "Cast-iron blank key mold.",
                new Vector3(2.1f, 0.28f, -1.5f), mats, Palette.BrassAccent);

            string[] fTitles = { "Crucible Furnace", "Forging Anvil", "Water Quench Tank" };
            string[] fModels = { "ArtifactPedestal", "MetalCrate", "WaterTank" };
            for (int i = 0; i < 3; i++)
            {
                GameObject nGo = SpawnModel(fModels[i], new Vector3(-1.1f + i * 1.1f, 0f, 2.65f), Quaternion.identity, Vector3.one * 0.85f, mats);
                nGo.name = $"ForgeStation_{i}";
                AddBoxColliderToBounds(nGo, false, 0.06f);
                nGo.AddComponent<Stage58BlacksmithNode>().ConfigureForgeNode(ctrl, (ForgeRole)i, fTitles[i], $"Blacksmith station: {fTitles[i]}.");
            }

            KeyItem key = SpawnStageKey(Stage58BlacksmithController.KeyId, "Forged Master Key", "Hardened steel key pulled from the quench tank.",
                new Vector3(1.1f, 0.88f, 2.15f), mats, "KeyMetal", false);
            ctrl.ConfigureForge(key);

            var locker = CreateKeyholeLocker(58, "Stage58_Locker", new Vector3(2.45f, 0f, 1.4f), -130f, mats, "top_keyhole", "Forge Lock", Stage58BlacksmithController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage58_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 59 – THE LANGUAGE OF SECRETS
        // -------------------------------------------------------------------
        private static void BuildStage59Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(59, Palette.CathedralViolet, 1.25f, 45f, -20f,
                "Stage59_Floor", "Stage59_Wall", "Stage59_Ceiling", "Stage59_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(59, "The Language of Secrets",
                "Translate the three ancient tablets using the Rosetta Lexicon and arrange: SUN -> RISES -> UNDER MOON.");

            var locker = CreatePasswordLocker(59, new Vector3(2.45f, 0f, 1.95f), 200f, mats,
                Stage59LanguageController.CipherCode, "____", "ANCIENT CIPHER PIN", "Wrong Cipher Code!");

            var ctrlGo = new GameObject("Stage59_LanguageController");
            var ctrl = ctrlGo.AddComponent<Stage59LanguageController>();
            ctrl.ConfigureLanguage(locker.GetComponentInChildren<PasswordLockController>());

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, new Vector3(1.05f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, "RosettaLexicon",
                "Rosetta Glyph Key", "SOLARIS = SUN\nASCEND = RISES\nNOCTIS = UNDER MOON\nOrder: SUN RISES UNDER MOON",
                "Lexicon Translation Order: SUN -> RISES -> UNDER MOON.", mats);

            string[] words = { "RISES", "SUN", "UNDER MOON" };
            string[] glyphs = { "Glyph: ASCEND ('RISES')", "Glyph: SOLARIS ('SUN')", "Glyph: NOCTIS ('UNDER MOON')" };
            for (int i = 0; i < 3; i++)
            {
                GameObject ped = SpawnModel("ArtifactPedestal", new Vector3(-1.1f + i * 1.1f, 0f, 2.65f), Quaternion.identity, new Vector3(0.85f, 1.0f, 0.85f), mats);
                ped.name = $"InscriptionTablet_{i}";
                AddBoxColliderToBounds(ped, false, 0.06f);
                ped.AddComponent<Stage59InscriptionNode>().ConfigureTablet(ctrl, i, $"Tablet: {words[i]}", glyphs[i], words[i]);
            }

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage59_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 60 – THE FACTORY SHUTDOWN
        // -------------------------------------------------------------------
        private static void BuildStage60Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(60, Palette.VaultSteel, 1.25f, 45f, 20f,
                "Stage60_Floor", "Stage60_Wall", "Stage60_Ceiling", "Stage60_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(60, "The Factory Shutdown",
                "Route the Heavy Crate onto the pressure plate, then shut down Press -> Turbine -> Core in sequence.");

            var locker = CreateExternalLocker(60, "Stage60_Locker", new Vector3(2.45f, 0f, 2.0f), 195f, mats);
            var ctrlGo = new GameObject("Stage60_FactoryController");
            var ctrl = ctrlGo.AddComponent<Stage60FactoryController>();

            GameObject conv = SpawnModel("ConveyorTrack", new Vector3(-0.3f, 0f, 2.65f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(conv);
            GameObject crate = SpawnModel("MetalCrate", new Vector3(0.8f, 0.56f, 2.65f), Quaternion.identity, Vector3.one * 0.65f, mats);

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.7f), Quaternion.identity, new Vector3(1.1f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.7f), Quaternion.identity, "ShutdownManual",
                "Emergency Shutdown Order", "STEP 1: Route Crate to Plate\nSTEP 2: Cut Press\nSTEP 3: Cut Turbine\nSTEP 4: Cut Reactor Core",
                "Dependency Chart: First route crate onto plate, then shut down Hydraulic Press -> Steam Turbine -> Reactor Core.", mats);

            GameObject routeSw = SpawnModel("WallSwitch", new Vector3(-1.35f, 0.95f, 1.85f), Quaternion.identity, Vector3.one, mats);
            routeSw.name = "ConveyorRouteSwitch";
            AddBoxColliderToBounds(routeSw, false, 0.08f);
            routeSw.AddComponent<Stage60FactoryNode>().ConfigureFactoryNode(ctrl, FactoryNodeRole.RouteConveyor, 0,
                "Conveyor Routing Lever", "Routes crate LEFT + FORWARD onto safety plate.");

            for (int i = 0; i < 3; i++)
            {
                GameObject sw = SpawnModel("WallSwitch", new Vector3(-0.35f + i * 0.7f, 0.95f, 1.85f), Quaternion.identity, Vector3.one, mats);
                sw.name = $"ShutdownSwitch_{i}";
                AddBoxColliderToBounds(sw, false, 0.08f);
                sw.AddComponent<Stage60FactoryNode>().ConfigureFactoryNode(ctrl, FactoryNodeRole.ShutdownMachine, i,
                    Stage60FactoryController.MachineNames[i], $"Power breaker for {Stage60FactoryController.MachineNames[i]}.");
            }
            ctrl.ConfigureFactory(locker, crate.transform);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage60_Room.unity");
        }
    }
}
