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
        private static LockerController SpawnStageBase(int stageNum, Color keyCol, float keyIntensity, float pitch, float yaw,
            string floorMat, string wallMat, string ceilMat, string trimMat, Dictionary<string, Material> mats,
            out UIManager ui, out StageConfig cfg)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(stageNum, keyCol, keyIntensity, pitch, yaw, mats);
            ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.2f), 0f, ui, out _, out _);

            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", floorMat }, { "RoomWall", wallMat }, { "RoomCeiling", ceilMat }, { "RoomTrim", trimMat }
            });
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>()) mr.gameObject.AddComponent<MeshCollider>();

            cfg = AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage{stageNum}Config.asset");
            return null;
        }

        private static GameObject CreateSimpleDrawerCabinet(Vector3 pos, float rotY, Dictionary<string, Material> mats, out Transform drawerTransform)
        {
            GameObject cab = SpawnModel("SecretDrawer", pos, Quaternion.Euler(0f, rotY, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(cab);
            drawerTransform = cab.transform.Find("SecretDrawer_WoodPrimary") ?? cab.transform;
            return cab;
        }

        private static TextMeshPro SpawnNoteClue(Vector3 pos, Quaternion rot, string objName, string title, string worldTxt, string inspectTxt, Dictionary<string, Material> mats)
        {
            GameObject noteGo = SpawnModel("ClueNote", pos, rot, Vector3.one * 1.3f, mats);
            noteGo.name = objName;
            AddBoxColliderToBounds(noteGo, false, 0.06f);
            GameObject txtGo = new GameObject("ClueTxt");
            txtGo.transform.SetParent(noteGo.transform, false);
            txtGo.transform.localPosition = new Vector3(0f, 0.015f, 0f);
            txtGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            TextMeshPro tmp = txtGo.AddComponent<TextMeshPro>();
            tmp.fontSize = 0.14f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Palette.ObsidianBg;
            tmp.rectTransform.sizeDelta = new Vector2(0.16f, 0.18f);
            noteGo.AddComponent<ClueObject>().ConfigureClue(title, worldTxt, inspectTxt, tmp);
            return tmp;
        }

        // -------------------------------------------------------------------
        // STAGE 11 – SECRET BOOKSHELF PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage11Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(11, Palette.Stage11KeyLight, 1.20f, 44f, -35f,
                "Stage11_Floor", "Stage11_Wall", "Stage11_Ceiling", "Stage11_Trim", mats, out _, out StageConfig cfg);

            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.2f), Quaternion.identity, Vector3.one, mats);

            // Hidden Compartment Key tucked behind sliding bookshelf (revealed only when Blue->Yellow->Red->Purple->Green solved)
            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject alcoveFrame = SpawnModel("FramedPicture", new Vector3(-1.35f, 1.25f, 3.44f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 0.8f, mats);
            alcoveFrame.name = "HiddenCompartmentNiche";
            GameObject s11KeyGo = SpawnModel("MysteryKey", new Vector3(-1.35f, 1.12f, 3.22f), Quaternion.Euler(0f, 20f, 0f), Vector3.one * 1.25f, mats);
            s11KeyGo.name = "Key_Stage11_Compartment";
            AddBoxColliderToBounds(s11KeyGo, false, 0.08f);
            KeyItem s11Key = s11KeyGo.AddComponent<KeyItem>();
            s11Key.ConfigureKey("key_stage11_compartment", "Golden Library Key", "Found in the secret compartment behind the antique bookshelf.", keyGoldSpr, Palette.KeyGold, 3.6f, startRevealed: false, customToast: "Golden Library Key Collected");

            // Large sliding Wooden Bookshelf with 5 colored numbered books
            GameObject shelfGo = SpawnModel("Bookshelf", new Vector3(-1.35f, 0f, 2.88f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 1.15f, mats);
            shelfGo.name = "SecretSlidingBookshelf";
            AddHollowShelfCollider(shelfGo);
            Stage11BookshelfController shelfCtrl = shelfGo.AddComponent<Stage11BookshelfController>();

            var specs = new[]
            {
                new { col = "Red", mat = "BookRed", num = 5 },
                new { col = "Blue", mat = "BookBlue", num = 2 },
                new { col = "Green", mat = "BookGreen", num = 8 },
                new { col = "Yellow", mat = "BookYellow", num = 1 },
                new { col = "Purple", mat = "BookPurple", num = 6 }
            };
            List<Stage11BookItem> bookList = new List<Stage11BookItem>();
            List<Vector3> slots = new List<Vector3>();
            for (int i = 0; i < specs.Length; i++)
            {
                // Bookshelf rotated 180° Y -> local +Z points -Z (into room!), local -X points +X
                Vector3 localSlot = new Vector3((i - 2) * 0.19f, 0.96f, 0.06f);
                slots.Add(localSlot);
                GameObject bGo = SpawnModel("Book", Vector3.zero, Quaternion.identity, Vector3.one * 1.15f, mats, new Dictionary<string, string> { { "BookCover", specs[i].mat } }, shelfGo.transform);
                bGo.name = $"Book11_{specs[i].col}";
                bGo.transform.localPosition = localSlot;
                bGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); // spine (-Z local) faces shelf local +Z = room -Z!
                AddBoxColliderToBounds(bGo, false, 0.05f);

                GameObject numGo = new GameObject("BookNum");
                numGo.transform.SetParent(bGo.transform, false);
                numGo.transform.localPosition = new Vector3(0f, 0.135f, -0.102f);
                TextMeshPro tmp = numGo.AddComponent<TextMeshPro>();
                tmp.fontSize = 0.80f; tmp.fontStyle = FontStyles.Bold; tmp.alignment = TextAlignmentOptions.Center; tmp.color = Palette.IvoryText;
                tmp.rectTransform.sizeDelta = new Vector2(0.08f, 0.12f);

                var item = bGo.AddComponent<Stage11BookItem>();
                item.ConfigureBook(shelfCtrl, specs[i].col, specs[i].num, tmp);
                bookList.Add(item);
            }
            shelfCtrl.ConfigureController(shelfGo.transform, s11Key, bookList, slots);

            // Wooden Reading Table, Chair, Clue Paper
            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.35f, 0f, -0.25f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table, false, 0f);
            table.AddComponent<InteractiveObject>().ConfigureBasic("Reading Table", "Inspect Table", "An antique library reading table.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            SpawnNoteClue(new Vector3(-0.25f, 0.790f, -0.25f), Quaternion.Euler(0f, -10f, 0f), "Stage11ClueNote",
                "Book Sequence Clue", "Blue -> Yellow -> Red\n-> Purple -> Green",
                "Follow the colours in this order:\nBlue → Yellow → Red → Purple → Green", mats);

            GameObject chair = SpawnModel("Armchair", new Vector3(-1.75f, 0f, -0.45f), Quaternion.Euler(0f, 85f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(chair);
            chair.AddComponent<InteractiveObject>().ConfigureBasic("Antique Chair", "Inspect Chair", "A leather reading chair.", true, 3.0f, new Vector3(0f, 0.45f, 1.1f));

            var locker = CreateKeyholeLocker(11, "Stage11_Locker", new Vector3(2.25f, 0f, 2.20f), 205f, mats, "top_keyhole", "Locker Keyhole", "key_stage11_compartment");

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage11_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 12 – SHADOW AND LIGHT PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage12Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(12, Palette.Stage12KeyLight, 0.68f, 40f, -25f,
                "Stage12_Floor", "Stage12_Wall", "Stage12_Ceiling", "Stage12_Trim", mats, out _, out StageConfig cfg);

            // Shadow Target Frame on North Wall + Hidden 4826 Reveal + Sculpted Live Shadow Stencils
            GameObject shadowWall = SpawnModel("ShadowWallFrame", new Vector3(-0.35f, 1.68f, 3.42f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 1.1f, mats);
            AddBoxColliderToBounds(shadowWall);
            shadowWall.AddComponent<InteractiveObject>().ConfigureBasic("Shadow Target Wall", "Inspect Silhouettes", "Left: Chair  |  Center: Statue  |  Right: Metal Relic. Turn ON your Flashlight and match each object to its shadow shape!", true, 4.0f, new Vector3(0f, 0.1f, 1.4f));

            GameObject revealGo = new GameObject("ShadowWallCode");
            revealGo.transform.SetParent(shadowWall.transform, false);
            revealGo.transform.localPosition = new Vector3(0f, 0.48f, 0.042f);
            revealGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMeshPro wallCodeTmp = revealGo.AddComponent<TextMeshPro>();
            wallCodeTmp.fontSize = 2.4f; wallCodeTmp.fontStyle = FontStyles.Bold; wallCodeTmp.alignment = TextAlignmentOptions.Center;
            wallCodeTmp.color = Palette.BrassHighlight; wallCodeTmp.rectTransform.sizeDelta = new Vector2(1.8f, 0.6f);

            // Labels (Chair / Statue / Relic) + LED match dots along the 3 board slots
            string[] slotTitles = { "CHAIR", "STATUE", "RELIC" };
            float[] boardLocalXs = { 0.80f, 0.0f, -0.80f }; // rotY=180 -> +0.80=Left, 0=Center, -0.80=Right
            Renderer[] slotLeds = new Renderer[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject lblGo = new GameObject($"BoardLbl_{slotTitles[i]}");
                lblGo.transform.SetParent(shadowWall.transform, false);
                lblGo.transform.localPosition = new Vector3(boardLocalXs[i], -0.60f, 0.025f);
                lblGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                TextMeshPro tmp = lblGo.AddComponent<TextMeshPro>();
                tmp.text = slotTitles[i]; tmp.fontSize = 0.65f; tmp.fontStyle = FontStyles.Bold;
                tmp.alignment = TextAlignmentOptions.Center; tmp.color = Palette.ObsidianBg;
                tmp.rectTransform.sizeDelta = new Vector2(0.55f, 0.18f);

                GameObject led = SpawnModel("CandleFlame", new Vector3(boardLocalXs[i], 0.50f, 0.024f), Quaternion.identity, Vector3.one * 1.4f, mats,
                    new Dictionary<string, string> { { "FlameGlow", "LedIndicator" } }, shadowWall.transform);
                led.name = $"SlotMatchLed_{i}";
                slotLeds[i] = led.GetComponentInChildren<Renderer>();
            }

            // Live dark cast-shadow stencils projected onto the wall when Flashlight is ON
            Transform castChair = SpawnModel("ShadowStencil_Chair", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, shadowWall.transform).transform;
            Transform castStatue = SpawnModel("ShadowStencil_Statue", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, shadowWall.transform).transform;
            Transform castRelic = SpawnModel("ShadowStencil_Relic", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, shadowWall.transform).transform;

            GameObject puzzleRoot = new GameObject("Stage12_ShadowPuzzle");
            Stage12ShadowController shadowCtrl = puzzleRoot.AddComponent<Stage12ShadowController>();

            // Hidden Flashlight on dark wooden side table
            GameObject table = SpawnModel("WoodenTable", new Vector3(-2.15f, 0f, -0.55f), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.85f, mats);
            AddBoxColliderToBounds(table, false, 0f);
            Sprite flashSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_flashlight.png");
            GameObject flashGo = SpawnModel("Flashlight", new Vector3(-2.15f, 0.70f, -0.65f), Quaternion.Euler(0f, 35f, 0f), Vector3.one * 1.35f, mats);
            flashGo.name = "Flashlight_Stage12";
            AddBoxColliderToBounds(flashGo, false, 0.08f);
            flashGo.AddComponent<KeyItem>().ConfigureKey(Stage12ShadowController.FlashlightKeyId, "Flashlight", "A heavy-duty tactical flashlight.", flashSpr, Palette.BrassHighlight, 3.4f, true, "Flashlight Collected! Toggle ON to shine shadows.");

            // Three movable/rotatable objects in front of target wall
            Vector3[] slots = { new Vector3(-1.23f, 0f, 2.25f), new Vector3(-0.35f, 0f, 2.25f), new Vector3(0.53f, 0f, 2.25f) };

            GameObject chairObj = SpawnModel("Armchair", slots[2], Quaternion.identity, Vector3.one * 0.85f, mats);
            AddBoxColliderToBounds(chairObj);
            var sChair = chairObj.AddComponent<Stage12ShadowObject>();
            sChair.ConfigureShadowObject(shadowCtrl, "Wooden Chair", 2, 0, 1, 0, slots, castChair);

            GameObject statueObj = SpawnModel("SmallStatue", slots[0], Quaternion.identity, Vector3.one * 1.45f, mats);
            AddBoxColliderToBounds(statueObj);
            var sStatue = statueObj.AddComponent<Stage12ShadowObject>();
            sStatue.ConfigureShadowObject(shadowCtrl, "Small Statue", 0, 1, 1, 0, slots, castStatue);

            GameObject relicObj = SpawnModel("MetalRelic", slots[1], Quaternion.identity, Vector3.one * 1.45f, mats);
            AddBoxColliderToBounds(relicObj);
            var sRelic = relicObj.AddComponent<Stage12ShadowObject>();
            sRelic.ConfigureShadowObject(shadowCtrl, "Metal Relic", 1, 2, 3, 0, slots, castRelic);

            shadowCtrl.ConfigureShadowPuzzle(new[] { sChair, sStatue, sRelic }, wallCodeTmp, shadowWall.transform, slotLeds);

            var locker = CreatePasswordLocker(12, new Vector3(2.20f, 0f, 2.20f), 200f, mats, "4826", "____", "Enter 4-Digit Shadow Code", "Incorrect Password. Try Again.");

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage12_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 13 – WATER PIPE PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage13Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(13, Palette.Stage13KeyLight, 1.18f, 45f, 35f,
                "Stage13_Floor", "Stage13_Wall", "Stage13_Ceiling", "Stage13_Trim", mats, out _, out StageConfig cfg);

            GameObject pipeCtrlGo = new GameObject("Stage13_PipeNetworkController");
            Stage13PipePuzzleController pipeCtrl = pipeCtrlGo.AddComponent<Stage13PipePuzzleController>();

            GameObject pipesGo = SpawnModel("PipeNetwork", new Vector3(-0.75f, 0f, 3.25f), Quaternion.identity, Vector3.one, mats);
            Renderer pipeRend = pipesGo.transform.Find("PipeNetwork_LockerSteel")?.GetComponent<Renderer>();

            Stage13Valve[] valves = new Stage13Valve[4];
            float[] valveXs = { -1.85f, -1.10f, -0.35f, 0.35f };
            for (int i = 0; i < 4; i++)
            {
                GameObject vGo = SpawnModel("PipeValve", new Vector3(valveXs[i], 1.30f, 3.16f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, mats);
                vGo.name = $"WaterValve_{i + 1}";
                AddBoxColliderToBounds(vGo, false, 0.08f);
                valves[i] = vGo.AddComponent<Stage13Valve>();
                valves[i].ConfigureValve(pipeCtrl, i + 1, startOpen: false);
            }

            // Transparent Water Tank on pedestal (pedestal-only collider so key inside glass is directly clickable once full!)
            GameObject tankGo = SpawnModel("WaterTank", new Vector3(0.85f, 0f, 2.75f), Quaternion.identity, Vector3.one, mats);
            BoxCollider baseCol = tankGo.AddComponent<BoxCollider>();
            baseCol.center = new Vector3(0f, 0.22f, 0f);
            baseCol.size = new Vector3(0.72f, 0.44f, 0.72f);

            // Rising water level mesh inside tank
            GameObject waterGo = SpawnModel("IceBlock", new Vector3(0.85f, 0.46f, 2.75f), Quaternion.identity, new Vector3(1.25f, 1.85f, 1.25f), mats,
                new Dictionary<string, string> { { "IceCrystal", "WaterBlue" } });
            waterGo.name = "TankWaterFill";

            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject waterKeyGo = SpawnModel("MysteryKey", new Vector3(0.85f, 0.92f, 2.75f), Quaternion.Euler(0f, 30f, 0f), Vector3.one * 1.30f, mats);
            waterKeyGo.name = "Key_Stage13_Water";
            AddBoxColliderToBounds(waterKeyGo, false, 0.08f);
            KeyItem waterKey = waterKeyGo.AddComponent<KeyItem>();
            waterKey.ConfigureKey("key_stage13_water", "Golden Pipe Key", "Retrieved from the filled water tank.", keyGoldSpr, Palette.KeyGold, 3.6f, startRevealed: false, customToast: "Golden Pipe Key Collected");

            pipeCtrl.ConfigurePipeNetwork(valves, waterGo.transform, pipeRend, waterKey);

            var locker = CreateKeyholeLocker(13, "Stage13_Locker", new Vector3(-2.35f, 0f, 1.85f), 115f, mats, "top_keyhole", "Locker Keyhole", "key_stage13_water");

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage13_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 14 – LASER MIRROR PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage14Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(14, Palette.Stage14KeyLight, 1.05f, 45f, -35f,
                "Stage14_Floor", "Stage14_Wall", "Stage14_Ceiling", "Stage14_Trim", mats, out _, out StageConfig cfg);

            GameObject laserRoot = new GameObject("Stage14_LaserController");
            Stage14LaserController laserCtrl = laserRoot.AddComponent<Stage14LaserController>();

            // LineRenderer using urp-unlit or simple sprite/line material from existing mats
            LineRenderer lr = laserRoot.AddComponent<LineRenderer>();
            lr.startWidth = 0.032f; lr.endWidth = 0.032f;
            lr.sharedMaterial = mats["FlameGlow"];
            lr.startColor = Palette.LaserRed; lr.endColor = Palette.LaserRed;

            // Laser Emitter (-2.4, 0, -0.80) pointing North (+Z) -> origin well clear of emitter collider
            GameObject emitterGo = SpawnModel("LaserEmitter", new Vector3(-2.40f, 0f, -0.80f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(emitterGo);
            emitterGo.AddComponent<Stage14LaserEmitter>().ConfigureEmitter(laserCtrl);
            Transform beamOrigin = new GameObject("BeamOrigin").transform;
            beamOrigin.SetParent(emitterGo.transform, false);
            beamOrigin.position = new Vector3(-2.40f, 1.04f, -0.35f);
            beamOrigin.rotation = Quaternion.identity; // +Z forward

            // Mirrors 1..4 placed along exact reflection corners
            var mirrorSpecs = new[]
            {
                new { pos = new Vector3(-2.40f, 0f, 2.35f), startYaw = 90f,  goalYaw = 135f },
                new { pos = new Vector3(0.00f,  0f, 2.35f), startYaw = 0f,   goalYaw = 45f  },
                new { pos = new Vector3(0.00f,  0f, -0.60f), startYaw = 0f,  goalYaw = 45f  },
                new { pos = new Vector3(2.20f,  0f, -0.60f), startYaw = 270f, goalYaw = 315f }
            };
            Stage14Mirror[] mirrors = new Stage14Mirror[4];
            for (int i = 0; i < 4; i++)
            {
                GameObject mGo = SpawnModel("LaserMirrorStand", mirrorSpecs[i].pos, Quaternion.identity, Vector3.one, mats);
                mGo.name = $"LaserMirror_{i + 1}";
                BoxCollider mCol = mGo.AddComponent<BoxCollider>();
                mCol.center = new Vector3(0f, 1.04f, 0f);
                mCol.size = new Vector3(0.56f, 0.48f, 0.10f);
                mirrors[i] = mGo.AddComponent<Stage14Mirror>();
                mirrors[i].ConfigureMirror(laserCtrl, i + 1, mirrorSpecs[i].startYaw, mirrorSpecs[i].goalYaw);
            }

            // Laser Receiver Sensor at (2.20, 0, 2.25) facing -Z
            GameObject rxGo = SpawnModel("LaserReceiver", new Vector3(2.20f, 0f, 2.25f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, mats);
            BoxCollider rxCol = rxGo.AddComponent<BoxCollider>();
            rxCol.center = new Vector3(0f, 1.04f, 0f);
            rxCol.size = new Vector3(0.46f, 0.48f, 0.36f);
            Renderer rxLed = rxGo.transform.Find("LaserReceiver_LedIndicator")?.GetComponent<Renderer>();

            // Electronic Locker (opens ONLY when laser hits receiver)
            var locker = CreateKeyholeLocker(14, "Stage14_ElectronicLocker", new Vector3(0.95f, 0f, 3.10f), 180f, mats, "top_keyhole", "Electronic Lock", "");
            foreach (KeyholeController kh in locker.GetComponentsInChildren<KeyholeController>(true)) Object.DestroyImmediate(kh);
            laserCtrl.ConfigureLaser(beamOrigin, mirrors, rxCol, rxLed, locker, lr);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage14_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 15 – CHESS PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage15Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(15, Palette.Stage15KeyLight, 1.20f, 44f, -35f,
                "Stage15_Floor", "Stage15_Wall", "Stage15_Ceiling", "Stage15_Trim", mats, out _, out StageConfig cfg);

            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.25f), Quaternion.identity, Vector3.one, mats);

            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.35f, 0f, 0.50f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table, false, 0f);

            GameObject boardGo = SpawnModel("ChessBoardSet", new Vector3(-0.35f, 0.788f, 0.50f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(boardGo, false, 0.04f);

            GameObject knight = SpawnModel("ChessKnight", Vector3.zero, Quaternion.identity, Vector3.one, mats);
            GameObject rook = SpawnModel("ChessRook", Vector3.zero, Quaternion.identity, Vector3.one, mats);
            GameObject bishop = SpawnModel("ChessBishop", Vector3.zero, Quaternion.identity, Vector3.one, mats);

            CreateSimpleDrawerCabinet(new Vector3(-2.15f, 0f, 2.15f), 135f, mats, out Transform drawerTrans);
            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject chessKeyGo = SpawnModel("MysteryKey", new Vector3(-2.05f, 0.44f, 2.00f), Quaternion.Euler(0f, 20f, 0f), Vector3.one * 1.25f, mats);
            chessKeyGo.name = "Key_Stage15_Chess";
            AddBoxColliderToBounds(chessKeyGo, false, 0.08f);
            KeyItem chessKey = chessKeyGo.AddComponent<KeyItem>();
            chessKey.ConfigureKey("key_stage15_chess", "Golden Chess Key", "Recovered from the chess secret drawer.", keyGoldSpr, Palette.KeyGold, 3.6f, startRevealed: false, customToast: "Golden Chess Key Collected");

            Stage15ChessController chessCtrl = boardGo.AddComponent<Stage15ChessController>();
            chessCtrl.ConfigureChessPuzzle(boardGo.transform, knight.transform, rook.transform, bishop.transform, drawerTrans, chessKey);

            SpawnNoteClue(new Vector3(0.26f, 0.790f, 0.25f), Quaternion.Euler(0f, -15f, 0f), "Stage15ChessClue",
                "Chess Master Clue", "Knight -> F6\nRook -> A4\nBishop -> C5",
                "Move the White Knight to F6.\nMove the White Rook to A4.\nMove the White Bishop to C5.", mats);

            var locker = CreateKeyholeLocker(15, "Stage15_Locker", new Vector3(2.20f, 0f, 2.20f), 205f, mats, "top_keyhole", "Locker Keyhole", "key_stage15_chess");

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage15_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 16 – MUSIC SEQUENCE PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage16Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(16, Palette.Stage16KeyLight, 1.22f, 44f, 35f,
                "Stage16_Floor", "Stage16_Wall", "Stage16_Ceiling", "Stage16_Trim", mats, out _, out StageConfig cfg);

            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.2f), Quaternion.identity, Vector3.one, mats);

            GameObject pianoGo = SpawnModel("GrandPiano", new Vector3(-0.35f, 0f, 2.40f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(pianoGo, false, 0.05f);

            CreateSimpleDrawerCabinet(new Vector3(-2.15f, 0f, 1.45f), 90f, mats, out Transform drawerTrans);
            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject musicKeyGo = SpawnModel("MysteryKey", new Vector3(-1.90f, 0.44f, 1.45f), Quaternion.Euler(0f, 45f, 0f), Vector3.one * 1.25f, mats);
            musicKeyGo.name = "Key_Stage16_Music";
            AddBoxColliderToBounds(musicKeyGo, false, 0.08f);
            KeyItem musicKey = musicKeyGo.AddComponent<KeyItem>();
            musicKey.ConfigureKey("key_stage16_music", "Golden Melody Key", "Found in the piano secret drawer.", keyGoldSpr, Palette.KeyGold, 3.6f, startRevealed: false, customToast: "Golden Melody Key Collected");

            Stage16PianoController pianoCtrl = pianoGo.AddComponent<Stage16PianoController>();
            pianoCtrl.ConfigurePiano(drawerTrans, musicKey);

            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.95f, 0f, -0.35f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table, false, 0f);
            SpawnNoteClue(new Vector3(-0.85f, 0.790f, -0.35f), Quaternion.Euler(0f, -10f, 0f), "Stage16MusicSheet",
                "Music Clue Sheet", "C -> E -> G -> C", "Play this melody on the piano:\nC → E → G → C", mats);

            var locker = CreateKeyholeLocker(16, "Stage16_Locker", new Vector3(2.20f, 0f, 2.20f), 200f, mats, "top_keyhole", "Locker Keyhole", "key_stage16_music");

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage16_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 17 – WEIGHT BALANCE PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage17Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(17, Palette.Stage17KeyLight, 1.20f, 44f, -35f,
                "Stage17_Floor", "Stage17_Wall", "Stage17_Ceiling", "Stage17_Trim", mats, out _, out StageConfig cfg);

            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.35f, 0f, 0.55f), Quaternion.identity, Vector3.one * 1.15f, mats);
            AddBoxColliderToBounds(table, false, 0f);

            GameObject scaleBase = SpawnModel("BalanceScaleBase", new Vector3(-0.35f, 0.905f, 0.55f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(scaleBase, false, 0.06f);
            GameObject beamGo = SpawnModel("BalanceBeam", new Vector3(0f, 0.62f, 0f), Quaternion.identity, Vector3.one, mats, null, scaleBase.transform);
            Transform leftAnchor = new GameObject("LeftPanAnchor").transform;
            leftAnchor.SetParent(beamGo.transform, false); leftAnchor.localPosition = new Vector3(-0.52f, -0.19f, 0f);
            Transform rightAnchor = new GameObject("RightPanAnchor").transform;
            rightAnchor.SetParent(beamGo.transform, false); rightAnchor.localPosition = new Vector3(0.52f, -0.19f, 0f);

            Vector3[] restPositions =
            {
                new Vector3(-0.88f, 0.905f, 0.25f),
                new Vector3(-0.52f, 0.905f, 0.25f),
                new Vector3(-0.18f, 0.905f, 0.25f),
                new Vector3(0.18f,  0.905f, 0.25f)
            };
            Transform[] items = new Transform[4];
            items[0] = SpawnModel("WeightIronBlock", restPositions[0], Quaternion.identity, Vector3.one, mats).transform;
            items[1] = SpawnModel("WeightWoodBox", restPositions[1], Quaternion.identity, Vector3.one, mats).transform;
            items[2] = SpawnModel("WeightStoneBlock", restPositions[2], Quaternion.identity, Vector3.one, mats, new Dictionary<string, string> { { "Stage3Wall", "Stage3_Wall" } }).transform;
            items[3] = SpawnModel("WeightMetalBall", restPositions[3], Quaternion.identity, Vector3.one, mats).transform;

            CreateSimpleDrawerCabinet(new Vector3(-2.15f, 0f, 2.0f), 120f, mats, out Transform compDoor);
            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject balKeyGo = SpawnModel("MysteryKey", new Vector3(-2.0f, 0.44f, 1.90f), Quaternion.Euler(0f, 35f, 0f), Vector3.one * 1.25f, mats);
            balKeyGo.name = "Key_Stage17_Balance";
            AddBoxColliderToBounds(balKeyGo, false, 0.08f);
            KeyItem balKey = balKeyGo.AddComponent<KeyItem>();
            balKey.ConfigureKey("key_stage17_balance", "Golden Balance Key", "Revealed by the balanced 7 kg = 7 kg scale.", keyGoldSpr, Palette.KeyGold, 3.6f, startRevealed: false, customToast: "Golden Balance Key Collected");

            Stage17BalanceController balCtrl = scaleBase.AddComponent<Stage17BalanceController>();
            balCtrl.ConfigureBalance(beamGo.transform, items, restPositions, leftAnchor, rightAnchor, compDoor, balKey);

            SpawnNoteClue(new Vector3(0.32f, 0.907f, 0.72f), Quaternion.Euler(0f, -15f, 0f), "Stage17BalanceClue",
                "Weight Balance Clue", "Left: Iron (2) + Ball (5)\nRight: Wood (3) + Stone (4)",
                "Make both sides equal.\n\nLeft side: Small Iron Block + Metal Ball.\n\nRight side: Wooden Box + Stone Block.", mats);

            var locker = CreateKeyholeLocker(17, "Stage17_Locker", new Vector3(2.20f, 0f, 2.20f), 200f, mats, "top_keyhole", "Locker Keyhole", "key_stage17_balance");

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage17_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 18 – MAGNETIC MAZE PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage18Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(18, Palette.Stage18KeyLight, 1.15f, 46f, 35f,
                "Stage18_Floor", "Stage18_Wall", "Stage18_Ceiling", "Stage18_Trim", mats, out _, out StageConfig cfg);

            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.35f, 0f, 0.60f), Quaternion.identity, Vector3.one * 1.1f, mats);
            AddBoxColliderToBounds(table, false, 0f);

            GameObject mazeGo = SpawnModel("MazeBox", new Vector3(-0.35f, 0.866f, 0.60f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(mazeGo, false, 0.05f);
            GameObject ballGo = SpawnModel("WeightMetalBall", new Vector3(-0.35f, 0.98f, 0.60f), Quaternion.identity, Vector3.one * 0.45f, mats);
            ballGo.name = "MagneticSteelBall";

            CreateSimpleDrawerCabinet(new Vector3(-2.15f, 0f, 2.0f), 125f, mats, out Transform compDoor);
            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject mazeKeyGo = SpawnModel("MysteryKey", new Vector3(-2.0f, 0.44f, 1.90f), Quaternion.Euler(0f, 30f, 0f), Vector3.one * 1.25f, mats);
            mazeKeyGo.name = "Key_Stage18_Maze";
            AddBoxColliderToBounds(mazeKeyGo, false, 0.08f);
            KeyItem mazeKey = mazeKeyGo.AddComponent<KeyItem>();
            mazeKey.ConfigureKey("key_stage18_maze", "Golden Magnetic Key", "Unlocked by guiding the steel ball to the maze goal.", keyGoldSpr, Palette.KeyGold, 3.6f, startRevealed: false, customToast: "Golden Magnetic Key Collected");

            Stage18MagneticMazeController mazeCtrl = mazeGo.AddComponent<Stage18MagneticMazeController>();
            mazeCtrl.ConfigureMaze(mazeGo.transform, ballGo.transform, compDoor, mazeKey);

            var locker = CreateKeyholeLocker(18, "Stage18_Locker", new Vector3(2.20f, 0f, 2.20f), 200f, mats, "top_keyhole", "Locker Keyhole", "key_stage18_maze");

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage18_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 19 – ANCIENT SYMBOL PUZZLE
        // -------------------------------------------------------------------
        private static void BuildStage19Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(19, Palette.Stage19KeyLight, 1.18f, 42f, -35f,
                "Stage19_Floor", "Stage19_Wall", "Stage19_Ceiling", "Stage19_Trim", mats, out _, out StageConfig cfg);

            GameObject templeRoot = new GameObject("Stage19_TempleController");
            Stage19TempleController templeCtrl = templeRoot.AddComponent<Stage19TempleController>();

            // Ancient Clue Tablet on pedestal
            GameObject pedestal = SpawnModel("WoodenTable", new Vector3(-2.0f, 0f, 0.35f), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.7f, mats);
            AddBoxColliderToBounds(pedestal, false, 0f);
            SpawnNoteClue(new Vector3(-2.0f, 0.555f, 0.35f), Quaternion.Euler(0f, 90f, 0f), "AncientStoneTablet",
                "Ancient Clue Tablet", "Under the Moon,\nthe Sun shall rise.\nThe Eye watches.",
                "Under the Moon, the Sun shall rise.\nThe Eye shall watch over the hidden treasure.", mats);

            // Three rotating carved Stone Wheels on the West/North temple wall
            Stage19SymbolWheel[] wheels = new Stage19SymbolWheel[3];
            float[] wheelXs = { -1.80f, -0.75f, 0.30f };
            TempleSymbol[] starts = { TempleSymbol.Sun, TempleSymbol.Star, TempleSymbol.Triangle };
            for (int i = 0; i < 3; i++)
            {
                GameObject wGo = SpawnModel("StoneWheel", new Vector3(wheelXs[i], 1.48f, 3.30f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, mats);
                wGo.name = $"StoneWheel_{i + 1}";
                AddBoxColliderToBounds(wGo, false, 0.08f);
                GameObject symTxt = new GameObject("SymbolTxt");
                symTxt.transform.SetParent(wGo.transform, false);
                symTxt.transform.localPosition = new Vector3(0f, 0f, 0.08f);
                symTxt.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                TextMeshPro tmp = symTxt.AddComponent<TextMeshPro>();
                tmp.fontSize = 0.65f; tmp.fontStyle = FontStyles.Bold; tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Palette.BrassHighlight; tmp.rectTransform.sizeDelta = new Vector2(0.5f, 0.25f);

                wheels[i] = wGo.AddComponent<Stage19SymbolWheel>();
                wheels[i].ConfigureWheel(templeCtrl, i + 1, starts[i], tmp);
            }

            // Secret Temple Locker sitting behind the Sliding Stone Door!
            var locker = CreateKeyholeLocker(19, "Stage19_SecretLocker", new Vector3(2.10f, 0f, 2.75f), 190f, mats, "top_keyhole", "Temple Lock", "");
            foreach (KeyholeController kh in locker.GetComponentsInChildren<KeyholeController>(true)) Object.DestroyImmediate(kh);

            GameObject stoneDoor = SpawnModel("StoneArchDoor", new Vector3(2.10f, 0f, 1.85f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(stoneDoor);

            templeCtrl.ConfigureTemple(wheels, stoneDoor.transform, locker);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, locker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage19_Room.unity");
        }

        // -------------------------------------------------------------------
        // STAGE 20 – SECURITY ROOM CHALLENGE (SPECIAL FINAL STAGE)
        // -------------------------------------------------------------------
        private static void BuildStage20Scene(Dictionary<string, Material> mats)
        {
            SpawnStageBase(20, Palette.Stage20KeyLight, 1.15f, 44f, 35f,
                "Stage20_Floor", "Stage20_Wall", "Stage20_Ceiling", "Stage20_Trim", mats, out _, out StageConfig cfg);

            GameObject secRoot = new GameObject("Stage20_SecurityController");
            Stage20SecurityController secCtrl = secRoot.AddComponent<Stage20SecurityController>();

            // Central Control Desk with 4 CCTV Monitors
            GameObject desk = SpawnModel("WoodenTable", new Vector3(-1.35f, 0f, 0.85f), Quaternion.Euler(0f, 15f, 0f), Vector3.one * 1.15f, mats,
                new Dictionary<string, string> { { "WoodPrimary", "LockerSteel" }, { "WoodTrim", "LockerTrim" } });
            AddBoxColliderToBounds(desk, false, 0f);

            for (int c = 0; c < 4; c++)
            {
                Vector3 monPos = new Vector3(-1.95f + c * 0.42f, 0.905f, 0.92f - c * 0.08f);
                GameObject monGo = SpawnModel("CctvMonitor", monPos, Quaternion.Euler(0f, 195f, 0f), Vector3.one * 0.72f, mats);
                monGo.name = $"CCTV_Monitor_{c + 1}";
                AddBoxColliderToBounds(monGo, false, 0.06f);
                monGo.AddComponent<Stage20CctvMonitor>().ConfigureMonitor(secCtrl, c + 1);
            }

            // Security Control Keypad Pedestal next to the Electronic Security Door
            GameObject keypadGo = SpawnModel("KeypadUnit", new Vector3(0.45f, 1.32f, 1.82f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 1.35f, mats);
            keypadGo.AddComponent<BoxCollider>().size = new Vector3(0.32f, 0.40f, 0.16f);
            GameObject lcdGo = new GameObject("SecurityLcd");
            lcdGo.transform.SetParent(keypadGo.transform, false);
            lcdGo.transform.localPosition = new Vector3(0f, 0.095f, 0.027f);
            lcdGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMeshPro lcdTmp = lcdGo.AddComponent<TextMeshPro>();
            lcdTmp.fontSize = 0.30f; lcdTmp.alignment = TextAlignmentOptions.Center; lcdTmp.rectTransform.sizeDelta = new Vector2(0.18f, 0.06f);

            PasswordLockController secKeypad = keypadGo.AddComponent<PasswordLockController>();
            secKeypad.ConfigurePasswordLock("4729", "____", null, lcdTmp, "SECURITY PANEL (4-DIGIT)", "ACCESS DENIED. TRY AGAIN.", true);

            // Electronic Security Door guarding Final Reward Vault Locker
            GameObject secDoor = SpawnModel("SecurityDoor", new Vector3(1.95f, 0f, 1.80f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(secDoor);

            // Final Reward Locker with 50 Gold Coins + Master Trophy inside
            var finalLocker = CreateKeyholeLocker(20, "Stage20_FinalRewardLocker", new Vector3(1.95f, 0f, 2.85f), 195f, mats, "top_keyhole", "Final Vault", "", stage10CoinOffset: true);
            foreach (KeyholeController kh in finalLocker.GetComponentsInChildren<KeyholeController>(true)) Object.DestroyImmediate(kh);

            GameObject rewardGo = SpawnModel("FinalReward", new Vector3(-0.14f, 0.96f, 0f), Quaternion.identity, Vector3.one, mats, null, finalLocker.transform);
            GameObject glowGo = new GameObject("FinalRewardGlow");
            glowGo.transform.SetParent(rewardGo.transform, false); glowGo.transform.localPosition = new Vector3(0f, 0.25f, 0.12f);
            Light l = glowGo.AddComponent<Light>();
            l.type = LightType.Point; l.color = Palette.BrassHighlight; l.intensity = 3.2f; l.range = 2.6f; l.shadows = LightShadows.None;

            secCtrl.ConfigureSecurityRoom(secKeypad, secDoor.transform, finalLocker);

            new GameObject("StageManager").AddComponent<StageManager>().Configure(cfg, finalLocker);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), $"{ScenesRoot}/Stage20_Room.unity");
        }
    }
}
