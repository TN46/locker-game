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
        private static KeyItem SpawnCollectibleItem(string modelName, string itemId, string dispName, string desc,
            Vector3 pos, Dictionary<string, Material> mats, Color tint, bool revealed = true, string iconName = "icon_key_gold.png", Vector3? scale = null)
        {
            Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/{iconName}");
            GameObject go = SpawnModel(modelName, pos, Quaternion.Euler(0f, 25f, 0f), scale ?? Vector3.one * 0.9f, mats);
            go.name = $"Collectible_{itemId}";
            AddBoxColliderToBounds(go, false, 0.06f);
            KeyItem item = go.AddComponent<KeyItem>();
            item.ConfigureKey(itemId, dispName, desc, spr, tint, 3.6f, revealed, $"{dispName} Collected");
            return item;
        }

        // -------------------------------------------------------------------
        // STAGE 41 – THE FORGOTTEN MUSEUM
        // -------------------------------------------------------------------
        private static void BuildStage41Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(41, Palette.MuseumSandstone, 1.25f, 45f, -25f,
                "Stage41_Floor", "Stage41_Wall", "Stage41_Ceiling", "Stage41_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(41, "The Forgotten Museum",
                "Inspect the five ancient artifacts and record them in chronological order (oldest BCE to newest CE).");

            var ctrlGo = new GameObject("Stage41_MuseumController");
            var ctrl = ctrlGo.AddComponent<Stage41MuseumController>();

            SpawnNoteClue(new Vector3(-2.3f, 0.80f, 1.2f), Quaternion.identity, "CuratorNotes",
                "Museum Curatorial Guide", "ARRANGE:\nOLDEST (BCE)\n->\nNEWEST (CE)",
                "Curator Note: Log all 5 exhibits strictly from earliest BCE to newest CE.", mats);
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.3f, 0f, 1.2f), Quaternion.identity, new Vector3(0.95f, 1f, 0.85f), mats));

            string[] models = { "MetalRelic", "SmallStatue", "CeramicCup", "FinalReward", "BrakeConsole" };
            string[] titles = { "Bronze Dagger (1200 BCE)", "Marble Bust (450 BCE)", "Roman Coin (100 CE)", "Medieval Crown (1340 CE)", "Brass Sextant (1780 CE)" };
            string[] clues =
            {
                "Era Plaque: Copper-Tin Bronze Dagger — ca. 1200 BCE (1st).",
                "Era Plaque: Hellenic Marble Bust — ca. 450 BCE (2nd).",
                "Era Plaque: Imperial Denarius Cup — ca. 100 CE (3rd).",
                "Era Plaque: Sovereign Gold Crown — ca. 1340 CE (4th).",
                "Era Plaque: Maritime Brass Sextant — ca. 1780 CE (5th)."
            };
            var artifacts = new Stage41MuseumArtifact[5];
            for (int i = 0; i < 5; i++)
            {
                float x = -2.2f + i * 1.1f;
                GameObject ped = SpawnModel("ArtifactPedestal", new Vector3(x, 0f, 2.75f), Quaternion.identity, new Vector3(0.75f, 0.9f, 0.75f), mats);
                AddBoxColliderToBounds(ped);
                GameObject lamp = SpawnModel("LedIndicator" == "LedIndicator" ? "CandleFlame" : "CeramicCup", new Vector3(x, 0.92f, 2.38f), Quaternion.identity, Vector3.one * 0.6f, mats);
                Renderer lampRend = lamp.GetComponentInChildren<Renderer>();
                GameObject itemGo = SpawnModel(models[i], new Vector3(x, 0.95f, 2.75f), Quaternion.identity, Vector3.one * 0.72f, mats);
                itemGo.name = $"Exhibit_{i}_{titles[i]}";
                AddBoxColliderToBounds(itemGo, false, 0.08f);
                artifacts[i] = itemGo.AddComponent<Stage41MuseumArtifact>();
                artifacts[i].ConfigureArtifact(ctrl, i, titles[i], clues[i], lampRend);
            }

            CreateSimpleDrawerCabinet(new Vector3(2.45f, 0f, 1.35f), -90f, mats, out Transform cabinetDoor);
            KeyItem key = SpawnStageKey(Stage41MuseumController.KeyId, "Golden Museum Key", "Key revealed inside the Museum Chronology Cabinet.",
                new Vector3(2.45f, 0.98f, 1.35f), mats, "KeyMetal", false);
            ctrl.ConfigureMuseum(artifacts, cabinetDoor, key);

            var locker = CreateKeyholeLocker(41, "Stage41_Locker", new Vector3(2.35f, 0f, -1.6f), -40f, mats, "top_keyhole", "Museum Lock", Stage41MuseumController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage41_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 42 – THE PUPPET MASTER
        // -------------------------------------------------------------------
        private static void BuildStage42Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(42, Palette.VelvetCurtain, 1.2f, 42f, 20f,
                "Stage42_Floor", "Stage42_Wall", "Stage42_Ceiling", "Stage42_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(42, "The Puppet Master",
                "Adjust all three puppet control levers to match the shadow silhouette blueprint.");

            GameObject theatre = SpawnModel("PuppetTheatre", new Vector3(0f, 0f, 2.75f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(theatre);

            var ctrlGo = new GameObject("Stage42_PuppetController");
            var ctrl = ctrlGo.AddComponent<Stage42PuppetController>();

            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.5f), Quaternion.identity, "ShadowSilhouetteNote",
                "Puppet Shadow Clue", "TARGET HEIGHTS:\nLEFT = MID\nCENTER = HIGH\nRIGHT = LOW",
                "Stage Manager Silhouette: Set Puppet 1 to MID, Puppet 2 to HIGH, Puppet 3 to LOW.", mats);
            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.5f), Quaternion.identity, new Vector3(0.95f, 1f, 0.85f), mats));

            Transform[] puppets = new Transform[3];
            Stage42PuppetLever[] levers = new Stage42PuppetLever[3];
            for (int i = 0; i < 3; i++)
            {
                float x = -0.85f + i * 0.85f;
                GameObject pup = SpawnModel("SmallStatue", new Vector3(x, 0.95f, 2.65f), Quaternion.identity, Vector3.one * 0.65f, mats);
                pup.name = $"Puppet_{i + 1}";
                puppets[i] = pup.transform;

                GameObject lev = SpawnModel("WallSwitch", new Vector3(x, 1.05f, 1.45f), Quaternion.identity, Vector3.one * 1.15f, mats);
                lev.name = $"PuppetLever_{i + 1}";
                AddBoxColliderToBounds(lev, false, 0.08f);
                levers[i] = lev.AddComponent<Stage42PuppetLever>();
                levers[i].ConfigureLever(ctrl, i, $"Puppet Lever #{i + 1}");
            }

            CreateSimpleDrawerCabinet(new Vector3(2.25f, 0f, 1.85f), 180f, mats, out Transform drawer);
            KeyItem key = SpawnStageKey(Stage42PuppetController.KeyId, "Theatre Key", "Brass key from the Puppet Master's secret compartment.",
                new Vector3(2.25f, 0.98f, 1.85f), mats, "KeyMetal", false);
            ctrl.ConfigurePuppetStage(puppets, drawer, key);

            var locker = CreateKeyholeLocker(42, "Stage42_Locker", new Vector3(2.4f, 0f, -1.3f), -45f, mats, "top_keyhole", "Theatre Lock", Stage42PuppetController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage42_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 43 – THE CLOCKMAKER'S WORKSHOP
        // -------------------------------------------------------------------
        private static void BuildStage43Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(43, Palette.BrassHighlight, 1.25f, 45f, -35f,
                "Stage43_Floor", "Stage43_Wall", "Stage43_Ceiling", "Stage43_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(43, "The Clockmaker's Workshop",
                "Collect Large, Medium, and Small brass gears, mount them onto Shafts 1-3, and match alternating spin directions.");

            var locker = CreateExternalLocker(43, "Stage43_Locker", new Vector3(2.45f, 0f, 2.25f), 195f, mats);
            var ctrlGo = new GameObject("Stage43_ClockworkController");
            var ctrl = ctrlGo.AddComponent<Stage43ClockworkController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.9f), Quaternion.identity, new Vector3(1.1f, 1f, 0.9f), mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.7f), Quaternion.identity, "GearManual",
                "Clockmaker Manual", "SHAFT 1: Large (CW)\nSHAFT 2: Medium (CCW)\nSHAFT 3: Small (CW)",
                "Mount Large->Shaft 1 (CW), Medium->Shaft 2 (CCW), Small->Shaft 3 (CW).", mats);

            // 3 scattered gear collectibles on safe non-enclosed spots
            SpawnCollectibleItem("StoneWheel", Stage43ClockworkController.GearKeyIds[0], "Large Gear", "Heavy main drive gear (1/3).", new Vector3(-2.35f, 0.84f, 1.15f), mats, Palette.BrassHighlight, true, "icon_key_gold.png", Vector3.one * 0.55f);
            SpawnCollectibleItem("StoneWheel", Stage43ClockworkController.GearKeyIds[1], "Medium Gear", "Precision idler gear (2/3).", new Vector3(-2.65f, 0.25f, -1.5f), mats, Palette.BrassAccent, true, "icon_key_gold.png", Vector3.one * 0.45f);
            SpawnCollectibleItem("StoneWheel", Stage43ClockworkController.GearKeyIds[2], "Small Gear", "Escapement pinion gear (3/3).", new Vector3(2.25f, 0.25f, -1.4f), mats, Palette.KeyGold, true, "icon_key_gold.png", Vector3.one * 0.35f);

            var gearVisuals = new GameObject[3];
            var nodes = new Stage43ClockGearNode[3];
            for (int i = 0; i < 3; i++)
            {
                float x = -0.8f + i * 0.8f;
                GameObject ped = SpawnModel("ArtifactPedestal", new Vector3(x, 0f, 2.75f), Quaternion.identity, new Vector3(0.65f, 0.85f, 0.65f), mats);
                AddBoxColliderToBounds(ped);
                gearVisuals[i] = SpawnModel("StoneWheel", new Vector3(x, 1.02f, 2.75f), Quaternion.Euler(90f, 0f, 0f), Vector3.one * (0.58f - i * 0.1f), mats);
                gearVisuals[i].name = $"ShaftGear_{i + 1}";
                GameObject shaftSocket = SpawnModel("WallSwitch", new Vector3(x, 1.05f, 2.38f), Quaternion.identity, Vector3.one, mats);
                shaftSocket.name = $"GearShaft_{i + 1}";
                AddBoxColliderToBounds(shaftSocket, false, 0.08f);
                nodes[i] = shaftSocket.AddComponent<Stage43ClockGearNode>();
                nodes[i].ConfigureShaft(ctrl, i, $"Gear Shaft #{i + 1}");
            }
            ctrl.ConfigureClockwork(gearVisuals, locker);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage43_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 44 – THE SECRET GREENHOUSE
        // -------------------------------------------------------------------
        private static void BuildStage44Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(44, Palette.GreenhouseMoss, 1.3f, 45f, 30f,
                "Stage44_Floor", "Stage44_Wall", "Stage44_Ceiling", "Stage44_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(44, "The Secret Greenhouse",
                "Collect the Rare Bulb Seed, then nurture the Planter Bed: Seed -> Water -> Fertilizer -> Sun Lamp.");

            GameObject planter = SpawnModel("PlanterBed", new Vector3(0f, 0f, 2.3f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(planter);

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, new Vector3(1f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.55f), Quaternion.identity, "BotanyNote",
                "Botanist Journal", "GROWTH CYCLE:\n1. Plant Seed\n2. Pour Water\n3. Apply Fertilizer\n4. Switch Sun Lamp",
                "Nurture strictly in order: Plant Seed -> Water -> Fertilizer -> Sun Lamp.", mats);

            SpawnCollectibleItem("CeramicCup", Stage44GreenhouseController.SeedId, "Golden Bulb Seed", "A rare luminous botanical seed.",
                new Vector3(-2.15f, 0.84f, 0.92f), mats, Palette.EmeraldSuccess, true, "icon_key_gold.png", Vector3.one * 0.75f);

            var ctrlGo = new GameObject("Stage44_GreenhouseController");
            var ctrl = ctrlGo.AddComponent<Stage44GreenhouseController>();

            GameObject plant = SpawnModel("FlowerVase", new Vector3(0f, 0.76f, 2.3f), Quaternion.identity, Vector3.one * 0.45f, mats);
            plant.name = "MysteriousPlant";

            string[] titles = { "Planter Soil (Seed)", "Watering Can", "Nutrient Fertilizer", "UV Sun Lamp" };
            Vector3[] positions = { new Vector3(-0.75f, 0.85f, 1.85f), new Vector3(-0.25f, 0.85f, 1.85f), new Vector3(0.25f, 0.85f, 1.85f), new Vector3(0.75f, 0.85f, 1.85f) };
            for (int i = 0; i < 4; i++)
            {
                GameObject nGo = SpawnModel("WallSwitch", positions[i], Quaternion.identity, Vector3.one * 0.95f, mats);
                nGo.name = $"GreenhouseAction_{i}";
                AddBoxColliderToBounds(nGo, false, 0.08f);
                nGo.AddComponent<Stage44GreenhouseNode>().ConfigureBotanyControl(ctrl, i, titles[i]);
            }

            KeyItem key = SpawnStageKey(Stage44GreenhouseController.KeyId, "Greenhouse Root Key", "Key unearthed beneath the fully bloomed plant.",
                new Vector3(0.85f, 0.92f, 2.35f), mats, "KeyMetal", false);
            ctrl.ConfigureGreenhouse(plant.transform, key);

            var locker = CreateKeyholeLocker(44, "Stage44_Locker", new Vector3(2.4f, 0f, 1.4f), -135f, mats, "top_keyhole", "Greenhouse Lock", Stage44GreenhouseController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage44_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 45 – THE POSTMAN'S SECRET
        // -------------------------------------------------------------------
        private static void BuildStage45Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(45, Palette.PostOfficeTan, 1.25f, 45f, -20f,
                "Stage45_Floor", "Stage45_Wall", "Stage45_Ceiling", "Stage45_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(45, "The Postman's Secret",
                "Collect the three letters on the sorting desk and deliver each to its matching resident mailbox.");

            var locker = CreatePasswordLocker(45, new Vector3(2.4f, 0f, 1.9f), 205f, mats,
                Stage45PostmanController.PostCode, "____", "POST OFFICE PASSCODE", "Incorrect Passcode! Check delivery slips.");
            var ctrlGo = new GameObject("Stage45_PostmanController");
            var ctrl = ctrlGo.AddComponent<Stage45PostmanController>();
            ctrl.ConfigurePostOffice(locker.GetComponentInChildren<PasswordLockController>());

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-1.9f, 0f, 0.6f), Quaternion.identity, new Vector3(1.25f, 1f, 0.95f), mats));
            for (int i = 0; i < 3; i++)
            {
                SpawnCollectibleItem("ClueNote", Stage45PostmanController.LetterKeyIds[i], Stage45PostmanController.LetterNames[i],
                    $"Sealed letter: {Stage45PostmanController.LetterNames[i]}.",
                    new Vector3(-2.3f + i * 0.42f, 0.84f, 0.6f), mats, Palette.BrassHighlight, true, "icon_key_gold.png", Vector3.one * 1.15f);

                float x = -0.95f + i * 0.95f;
                GameObject mb = SpawnModel("PostMailbox", new Vector3(x, 0f, 2.75f), Quaternion.identity, Vector3.one, mats);
                mb.name = $"Mailbox_{i + 1}";
                AddBoxColliderToBounds(mb, false, 0.06f);
                string recipient = i switch
                {
                    0 => "Clara (Dock 7, 1984)",
                    1 => "Victor (Hilltop 3, 1991)",
                    _ => "Elena (Elm Ave 5, 1978)"
                };
                mb.AddComponent<Stage45MailNode>().ConfigureMailbox(ctrl, i, recipient);
            }

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage45_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 46 – THE TAILOR'S SECRET
        // -------------------------------------------------------------------
        private static void BuildStage46Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(46, Palette.VelvetCurtain, 1.25f, 45f, 25f,
                "Stage46_Floor", "Stage46_Wall", "Stage46_Ceiling", "Stage46_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(46, "The Tailor's Secret",
                "Select Red, Gold, and Blue threads and stitch Slots 1-3 to reveal the hidden tailor code.");

            var locker = CreatePasswordLocker(46, new Vector3(2.4f, 0f, 2.0f), 205f, mats,
                Stage46TailorController.SafeCode, "____", "TAILOR LOCK CODE", "Wrong Code! Finish the embroidery pattern.");
            var ctrlGo = new GameObject("Stage46_TailorController");
            var ctrl = ctrlGo.AddComponent<Stage46TailorController>();

            GameObject loom = SpawnModel("SewingLoom", new Vector3(0f, 0f, 2.55f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(loom);

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, new Vector3(1.1f, 1f, 0.9f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.55f), Quaternion.identity, "PatternSheet",
                "Tailor Embroidery Clue", "SLOT 1: Red (Horizontal)\nSLOT 2: Gold (Diagonal)\nSLOT 3: Blue (Vertical)",
                "Pattern Spec: Slot 1 = Crimson Red Horizontal; Slot 2 = Royal Gold Diagonal; Slot 3 = Cobalt Blue Vertical.", mats);

            string[] spoolMats = { "BookRed", "BrassAccent", "WireBlue" };
            for (int i = 0; i < 3; i++)
            {
                GameObject sp = SpawnModel("ChemBottle", new Vector3(-2.4f + i * 0.35f, 0.84f, 0.92f), Quaternion.identity, Vector3.one * 0.85f, mats);
                sp.name = $"ThreadSpool_{i}";
                AddBoxColliderToBounds(sp, false, 0.06f);
                sp.AddComponent<Stage46TailorNode>().ConfigureNode(ctrl, TailorNodeType.ThreadSpool, i,
                    Stage46TailorController.ThreadNames[i], $"Spool of {Stage46TailorController.ThreadNames[i]} thread.");
            }

            var stitchRends = new Renderer[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject slot = SpawnModel("WallSwitch", new Vector3(-0.55f + i * 0.55f, 1.05f, 2.15f), Quaternion.identity, Vector3.one, mats);
                slot.name = $"StitchSlot_{i + 1}";
                AddBoxColliderToBounds(slot, false, 0.08f);
                stitchRends[i] = slot.GetComponentInChildren<Renderer>();
                slot.AddComponent<Stage46TailorNode>().ConfigureNode(ctrl, TailorNodeType.StitchSlot, i,
                    $"Stitch Slot #{i + 1}", $"Click to sew selected thread or cycle angle in Slot #{i + 1}.");
            }
            ctrl.ConfigureTailor(locker.GetComponentInChildren<PasswordLockController>(), stitchRends);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage46_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 47 – THE LOST TRANSMISSION
        // -------------------------------------------------------------------
        private static void BuildStage47Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(47, Palette.VaultSteel, 1.2f, 45f, -30f,
                "Stage47_Floor", "Stage47_Wall", "Stage47_Ceiling", "Stage47_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(47, "The Lost Transmission",
                "Tune the radio console through the three emergency frequencies in sequence to decode the locker cipher.");

            var locker = CreatePasswordLocker(47, new Vector3(2.4f, 0f, 1.9f), 200f, mats,
                Stage47RadioController.DecodedPasscode, "____", "TRANSMISSION CODE", "Wrong Code! Decode the radio broadcast.");
            var ctrlGo = new GameObject("Stage47_RadioController");
            var ctrl = ctrlGo.AddComponent<Stage47RadioController>();

            GameObject radio = SpawnModel("RadioConsole", new Vector3(0f, 0f, 2.65f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(radio);
            GameObject lamp = SpawnModel("CandleFlame", new Vector3(0.28f, 1.05f, 2.45f), Quaternion.identity, Vector3.one * 0.65f, mats);
            ctrl.ConfigureRadio(locker.GetComponentInChildren<PasswordLockController>(), lamp.GetComponentInChildren<Renderer>());

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.8f), Quaternion.identity, new Vector3(1.1f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.8f), Quaternion.identity, "RadioLogbook",
                "Emergency Frequency Log", "SEQUENCE:\n1) 88.5 MHz\n2) 102.3 MHz\n3) 144.0 MHz",
                "Operator Log: Lock frequencies strictly in order: 88.5 MHz -> 102.3 MHz -> 144.0 MHz.", mats);

            string[] rTitles = { "Dial Step Down (-)", "Dial Step Up (+)", "Lock Carrier Signal" };
            for (int i = 0; i < 3; i++)
            {
                GameObject btn = SpawnModel("WallSwitch", new Vector3(-0.6f + i * 0.6f, 0.98f, 2.22f), Quaternion.identity, Vector3.one, mats);
                btn.name = $"RadioButton_{i}";
                AddBoxColliderToBounds(btn, false, 0.08f);
                btn.AddComponent<Stage47RadioNode>().ConfigureRadioNode(ctrl, i, rTitles[i], rTitles[i]);
            }

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage47_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 48 – THE BROKEN TOY FACTORY
        // -------------------------------------------------------------------
        private static void BuildStage48Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(48, Palette.BrassAccent, 1.25f, 45f, 20f,
                "Stage48_Floor", "Stage48_Wall", "Stage48_Ceiling", "Stage48_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(48, "The Broken Toy Factory",
                "Collect the 3 missing toy parts, assemble the toy, and configure Conveyor Dir=RIGHT + Speed=FAST.");

            GameObject conv = SpawnModel("ConveyorTrack", new Vector3(0f, 0f, 2.6f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(conv);
            GameObject toyVis = SpawnModel("SmallStatue", new Vector3(-0.9f, 0.56f, 2.6f), Quaternion.identity, Vector3.one * 0.65f, mats);
            toyVis.name = "AssembledToy";

            var ctrlGo = new GameObject("Stage48_ToyFactoryController");
            var ctrl = ctrlGo.AddComponent<Stage48ToyFactoryController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, 0.8f), Quaternion.identity, new Vector3(1.1f, 1f, 0.9f), mats));
            SpawnNoteClue(new Vector3(-2.15f, 0.80f, 0.6f), Quaternion.identity, "ConveyorSpec",
                "Factory Spec Sheet", "1. Collect Key/Wheel/Paint\n2. Assemble at Bench\n3. Run RIGHT + FAST",
                "Factory Spec: After assembly, send conveyor RIGHT at FAST speed toward delivery chute.", mats);

            SpawnCollectibleItem("MysteryKey", Stage48ToyFactoryController.PartIds[0], "Wind-up Key", "Toy factory spring key (1/3).", new Vector3(-2.3f, 0.84f, 0.98f), mats, Palette.BrassHighlight);
            SpawnCollectibleItem("StoneWheel", Stage48ToyFactoryController.PartIds[1], "Brass Wheel", "Toy axle brass wheel (2/3).", new Vector3(-2.55f, 0.28f, -1.6f), mats, Palette.BrassAccent, true, "icon_key_gold.png", Vector3.one * 0.45f);
            SpawnCollectibleItem("ChemBottle", Stage48ToyFactoryController.PartIds[2], "Crimson Paint Tin", "Gloss paint tin (3/3).", new Vector3(2.15f, 0.28f, -1.5f), mats, Palette.BookRed);

            string[] roles = { "Toy Assembly Bench", "Conveyor Direction Lever", "Conveyor Speed Lever" };
            for (int i = 0; i < 3; i++)
            {
                GameObject nGo = SpawnModel("WallSwitch", new Vector3(-0.75f + i * 0.75f, 0.85f, 1.95f), Quaternion.identity, Vector3.one, mats);
                nGo.name = $"FactorySwitch_{i}";
                AddBoxColliderToBounds(nGo, false, 0.08f);
                nGo.AddComponent<Stage48ToyPartNode>().ConfigureToyNode(ctrl, (ToyNodeRole)i, roles[i], roles[i]);
            }

            KeyItem key = SpawnStageKey(Stage48ToyFactoryController.KeyId, "Golden Factory Key", "Delivered by the wind-up toy to the right chute.",
                new Vector3(1.1f, 0.65f, 2.35f), mats, "KeyMetal", false);
            ctrl.ConfigureFactory(toyVis, key);

            var locker = CreateKeyholeLocker(48, "Stage48_Locker", new Vector3(2.45f, 0f, 1.5f), -130f, mats, "top_keyhole", "Factory Lock", Stage48ToyFactoryController.KeyId);
            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage48_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 49 – THE FAKE MASTERPIECE
        // -------------------------------------------------------------------
        private static void BuildStage49Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(49, Palette.CinemaSepia, 1.25f, 45f, -20f,
                "Stage49_Floor", "Stage49_Wall", "Stage49_Ceiling", "Stage49_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(49, "The Fake Masterpiece",
                "Inspect all 5 gallery paintings, identify the authentic original by V. Moreau, and crack the hidden safe.");

            var locker = CreatePasswordLocker(49, new Vector3(2.4f, 0f, 1.85f), 205f, mats,
                Stage49GalleryController.SafeCode, "____", "GALLERY SAFE CODE", "Incorrect Safe Code!",
                startPowered: false, offlineMsg: "Certify the Original Masterpiece with the Loupe first!");

            var ctrlGo = new GameObject("Stage49_GalleryController");
            var ctrl = ctrlGo.AddComponent<Stage49GalleryController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, new Vector3(1f, 1f, 0.85f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, "CuratorDossier",
                "Authentication Dossier", "ORIGINAL CHECK:\n- Artist: V. Moreau\n- Title: Oak #4 (1892)\n- Impasto Gold Leaf",
                "Authentic Masterpiece Signature: 'V. Moreau — Oak #4 (1892)' with genuine Impasto Gold Leaf strokes.", mats);

            string[] pDetails =
            {
                "Painting #1: Signed 'V. Morow (1904)' — flat acrylic brushstrokes (Misspelled!).",
                "Painting #2: Unsigned canvas — modern printed varnish (Fake!).",
                "Painting #3: Signed 'Moreau (1888)' — watercolor wash (Wrong medium!).",
                "Painting #4: Signed 'V. Moreau — Oak #4 (1892)' — Genuine Impasto Gold Leaf!",
                "Painting #5: Signed 'L. Moreau (1911)' — wrong initial & year!"
            };
            Transform p4Transform = null;
            for (int i = 0; i < 5; i++)
            {
                float x = -2.0f + i * 1.0f;
                GameObject frame = SpawnModel("FramedPicture", new Vector3(x, 1.55f, 3.25f), Quaternion.identity, Vector3.one * 0.95f, mats);
                frame.name = $"Painting_{i + 1}";
                AddBoxColliderToBounds(frame, false, 0.08f);
                frame.AddComponent<Stage49PaintingItem>().ConfigurePainting(ctrl, i, $"Painting #{i + 1}", pDetails[i]);
                if (i == Stage49GalleryController.AuthenticIndex) p4Transform = frame.transform;
            }
            ctrl.ConfigureGallery(locker.GetComponentInChildren<PasswordLockController>(), p4Transform);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage49_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 50 – THE IMPOSSIBLE BANK VAULT
        // -------------------------------------------------------------------
        private static void BuildStage50Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(50, Palette.VaultSteel, 1.2f, 45f, 15f,
                "Stage50_Floor", "Stage50_Wall", "Stage50_Ceiling", "Stage50_Trim", mats, out _, out StageConfig cfg);
            AttachObjectiveHud(50, "The Impossible Bank Vault",
                "Investigate audit records, set Mechanical Dial = 38, engage Breakers 1 & 3 ON (2 OFF), then enter Master PIN.");

            var locker = CreatePasswordLocker(50, new Vector3(2.45f, 0f, 1.9f), 205f, mats,
                Stage50BankVaultController.MasterVaultCode, "____", "MASTER VAULT PIN", "Wrong Vault PIN!",
                startPowered: false, offlineMsg: "Disengage Lock 1 (Dial 38) and Lock 2 (Breakers 1 & 3 ON) first!");

            GameObject vaultDoor = SpawnModel("BankVaultDoor", new Vector3(0f, 0f, 2.95f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(vaultDoor);

            var ctrlGo = new GameObject("Stage50_BankVaultController");
            var ctrl = ctrlGo.AddComponent<Stage50BankVaultController>();

            AddBoxColliderToBounds(SpawnModel("WoodenTable", new Vector3(-2.1f, 0f, 0.7f), Quaternion.identity, new Vector3(1.1f, 1f, 0.9f), mats));
            SpawnNoteClue(new Vector3(-2.1f, 0.80f, 0.7f), Quaternion.identity, "VaultAuditLedger",
                "Bank Security Audit", "LOCK 1 DIAL: Sector 38\nLOCK 2 BREAKERS: 1 & 3 ON\nMASTER VAULT PIN: 7384",
                "Confidential Audit: Set Dial to 38; set Breakers 1 & 3 ON (2 OFF); Final Master PIN: 7384.", mats);

            GameObject dial = SpawnModel("WallSwitch", new Vector3(-1.05f, 1.15f, 2.55f), Quaternion.identity, Vector3.one * 1.1f, mats);
            dial.name = "VaultTumblerDial";
            AddBoxColliderToBounds(dial, false, 0.08f);
            dial.AddComponent<Stage50VaultLockNode>().ConfigureVaultNode(ctrl, VaultLockRole.TumblerDial, 0, "Vault Tumbler Dial", "Cycle Sector Number toward 38.");

            var lamps = new Renderer[2];
            for (int i = 0; i < 2; i++)
            {
                GameObject lp = SpawnModel("CandleFlame", new Vector3(-0.35f + i * 0.7f, 2.15f, 2.68f), Quaternion.identity, Vector3.one * 0.7f, mats);
                lamps[i] = lp.GetComponentInChildren<Renderer>();
            }
            for (int i = 0; i < 3; i++)
            {
                GameObject brk = SpawnModel("WallSwitch", new Vector3(0.25f + i * 0.45f, 1.15f, 2.55f), Quaternion.identity, Vector3.one, mats);
                brk.name = $"VaultBreaker_{i + 1}";
                AddBoxColliderToBounds(brk, false, 0.08f);
                brk.AddComponent<Stage50VaultLockNode>().ConfigureVaultNode(ctrl, VaultLockRole.BreakerSwitch, i, $"Breaker Switch #{i + 1}", $"Circuit Breaker #{i + 1}");
            }
            ctrl.ConfigureVault(locker.GetComponentInChildren<PasswordLockController>(), lamps);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage50_Room.unity");
        }
    }
}
