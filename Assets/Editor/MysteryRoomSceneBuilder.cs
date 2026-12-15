using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MysteryRoomPuzzle.Editor
{
    public static class MysteryRoomSceneBuilder
    {
        private const string ModelsRoot = "Assets/Models/MysteryRoom";
        private const string TexRoot = "Assets/Textures/MysteryRoom";
        private const string IconsRoot = "Assets/UI/Icons";
        private const string MatRoot = "Assets/Materials/MysteryRoom";
        private const string ConfigRoot = "Assets/Resources/StageConfigs";
        private const string ScenesRoot = "Assets/Scenes";
        private const string FontPath = "Assets/SourceFiles/Fonts/Inter-Variable SDF.asset";

        [MenuItem("MysteryRoom/1. Build Materials & Stage 1 + MainMenu")]
        public static void BuildMainMenuAndStage1()
        {
            EnsureFolders();
            ConfigureImportSettings();
            var mats = CreateOrUpdateMaterials();
            CreateStageConfigs();
            BuildMainMenuScene(mats);
            BuildStage1Scene(mats);
            UpdateBuildSettings(includeStage2: false, includeStage3: false);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] MainMenu and Stage 1 built successfully.");
        }

        [MenuItem("MysteryRoom/2. Build Stage 2 (Password Vault)")]
        public static void BuildStage2Only()
        {
            EnsureFolders();
            var mats = CreateOrUpdateMaterials();
            CreateStageConfigs();
            BuildStage2Scene(mats);
            UpdateBuildSettings(includeStage2: true, includeStage3: false);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] Stage 2 built successfully.");
        }

        [MenuItem("MysteryRoom/3. Build Stage 3 (Two-Key Study)")]
        public static void BuildStage3Only()
        {
            EnsureFolders();
            var mats = CreateOrUpdateMaterials();
            CreateStageConfigs();
            BuildStage3Scene(mats);
            UpdateBuildSettings(includeStage2: true, includeStage3: true);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] Stage 3 built successfully.");
        }

        [MenuItem("MysteryRoom/Build All (Stages 1-3 + MainMenu)")]
        public static void BuildAll()
        {
            BuildMainMenuAndStage1();
            BuildStage2Only();
            BuildStage3Only();
        }

        private static void EnsureFolders()
        {
            string[] dirs = { MatRoot, ConfigRoot, ScenesRoot, "Assets/Settings/MysteryRoom" };
            foreach (string d in dirs)
            {
                EnsureFolderRecursive(d);
            }
        }

        private static void EnsureFolderRecursive(string folderPath)
        {
            string clean = folderPath.Replace("\\", "/").TrimEnd('/');
            if (AssetDatabase.IsValidFolder(clean)) return;
            string parent = Path.GetDirectoryName(clean).Replace("\\", "/");
            string name = Path.GetFileName(clean);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolderRecursive(parent);
            }
            AssetDatabase.CreateFolder(parent, name);
        }

        private static void ConfigureImportSettings()
        {
            string[] iconFiles = Directory.GetFiles(IconsRoot, "*.png");
            foreach (string f in iconFiles)
            {
                string assetPath = f.Replace("\\", "/");
                TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (ti != null && ti.textureType != TextureImporterType.Sprite)
                {
                    ti.textureType = TextureImporterType.Sprite;
                    ti.spriteImportMode = SpriteImportMode.Single;
                    ti.alphaIsTransparency = true;
                    ti.SaveAndReimport();
                }
            }
        }

        private static Dictionary<string, Material> CreateOrUpdateMaterials()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            var dict = new Dictionary<string, Material>();

            Material MakeMat(string name, Color col, float metallic = 0f, float smoothness = 0.35f, string texFile = null, float tiling = 1f, Color emission = default)
            {
                string path = $"{MatRoot}/{name}.mat";
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null)
                {
                    mat = new Material(urpLit);
                    AssetDatabase.CreateAsset(mat, path);
                }
                else if (mat.shader != urpLit)
                {
                    mat.shader = urpLit;
                }

                mat.SetColor("_BaseColor", col);
                mat.SetFloat("_Metallic", metallic);
                mat.SetFloat("_Smoothness", smoothness);
                if (texFile != null)
                {
                    Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexRoot}/{texFile}");
                    if (tex != null)
                    {
                        mat.SetTexture("_BaseMap", tex);
                        mat.SetTextureScale("_BaseMap", new Vector2(tiling, tiling));
                    }
                }
                if (emission != default)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", emission);
                }
                EditorUtility.SetDirty(mat);
                dict[name] = mat;
                return mat;
            }

            // Shared Prop Materials
            MakeMat("WoodPrimary", Color.white, 0.0f, 0.32f, "tex_wood_oak.png", 1f);
            MakeMat("WoodTrim", Palette.WoodDark, 0.0f, 0.28f, "tex_wood_oak.png", 1f);
            MakeMat("WoodDark", Color.white, 0.0f, 0.36f, "tex_wood_mahogany.png", 1f);
            MakeMat("BrassAccent", Palette.BrassAccent, 0.85f, 0.72f);
            MakeMat("CeramicVase", Palette.CeramicVase, 0.05f, 0.78f);
            MakeMat("CeramicCup", Palette.CeramicCup, 0.02f, 0.75f);
            MakeMat("CoffeeLiquid", Palette.Hex("#2B1A12"), 0.05f, 0.88f);
            MakeMat("FoliageStem", Palette.FoliageGreen, 0f, 0.25f);
            MakeMat("FlowerPetalA", Palette.PetalCoral, 0f, 0.30f);
            MakeMat("FlowerPetalB", Palette.PetalGold, 0f, 0.30f);
            MakeMat("FlowerCenter", Palette.Hex("#4B311A"), 0f, 0.20f);
            MakeMat("BookCover", Palette.Hex("#7D322E"), 0f, 0.30f);
            MakeMat("BookCoverAlt1", Palette.Hex("#2F5266"), 0f, 0.30f);
            MakeMat("BookCoverAlt2", Palette.Hex("#3E5E44"), 0f, 0.30f);
            MakeMat("BookPages", Palette.PaperNote, 0f, 0.15f);
            MakeMat("LampShade", Palette.Hex("#F5E3C2"), 0f, 0.20f, null, 1f, new Color(0.55f, 0.42f, 0.22f));
            MakeMat("KeyMetal", Palette.KeyGold, 0.9f, 0.80f);
            MakeMat("KeySilver", Palette.KeySilver, 0.9f, 0.82f);
            MakeMat("KeyBrass", Palette.KeyBrass, 0.88f, 0.76f);
            MakeMat("LockerSteel", Palette.LockerSteel, 0.45f, 0.52f);
            MakeMat("LockerTrim", Palette.LockerTrim, 0.55f, 0.58f);
            MakeMat("LockerInterior", Palette.LockerInterior, 0.2f, 0.30f);
            MakeMat("ScreenBezel", Palette.Hex("#0E141D"), 0.1f, 0.65f);
            MakeMat("PaperNote", Palette.PaperNote, 0f, 0.15f);
            MakeMat("CanvasArt", Palette.Hex("#C59D6C"), 0f, 0.20f);
            MakeMat("FabricChair", Palette.Hex("#6C403A"), 0f, 0.15f);
            MakeMat("RugBorder", Palette.Hex("#5B3028"), 0f, 0.12f);
            MakeMat("RugCenter", Palette.Hex("#9B6B4D"), 0f, 0.12f);
            MakeMat("WindowGlass", Palette.Hex("#A8C5DE"), 0.1f, 0.90f, null, 1f, new Color(0.25f, 0.35f, 0.45f));

            // Stage-specific Room Shells
            MakeMat("Stage1_Floor", Color.white, 0f, 0.38f, "tex_wood_oak.png", 4f);
            MakeMat("Stage1_Wall", Color.white, 0f, 0.18f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage1_Ceiling", Palette.Hex("#EAE1D1"), 0f, 0.12f);
            MakeMat("Stage1_Trim", Palette.Stage1Trim, 0f, 0.30f);

            MakeMat("Stage2_Floor", Color.white, 0.05f, 0.45f, "tex_slate_floor.png", 4f);
            MakeMat("Stage2_Wall", Color.white, 0.05f, 0.22f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage2_Ceiling", Palette.Hex("#2A323F"), 0f, 0.15f);
            MakeMat("Stage2_Trim", Palette.Stage2Trim, 0.2f, 0.38f);

            MakeMat("Stage3_Floor", Color.white, 0f, 0.42f, "tex_wood_mahogany.png", 4f);
            MakeMat("Stage3_Wall", Color.white, 0f, 0.20f, "tex_wall_olive.png", 3f);
            MakeMat("Stage3_Ceiling", Palette.Hex("#C6BFA8"), 0f, 0.15f);
            MakeMat("Stage3_Trim", Palette.Stage3Trim, 0f, 0.32f);

            // Skybox material (palette-derived procedural gradient look)
            Material sky = AssetDatabase.LoadAssetAtPath<Material>($"{MatRoot}/MysterySkybox.mat");
            if (sky == null)
            {
                Shader skyShader = Shader.Find("Skybox/Procedural");
                sky = new Material(skyShader != null ? skyShader : urpLit);
                AssetDatabase.CreateAsset(sky, $"{MatRoot}/MysterySkybox.mat");
            }
            if (sky.HasProperty("_SkyTint")) sky.SetColor("_SkyTint", Palette.Hex("#283447"));
            if (sky.HasProperty("_GroundColor")) sky.SetColor("_GroundColor", Palette.ObsidianBg);
            if (sky.HasProperty("_Exposure")) sky.SetFloat("_Exposure", 0.65f);
            EditorUtility.SetDirty(sky);
            dict["MysterySkybox"] = sky;

            return dict;
        }

        private static void CreateStageConfigs()
        {
            StageConfig CreateCfg(string fileName, int num, string title, string scene, PuzzleType type,
                string[] reqKeys, KeyholeRequirement[] holes, string pass, string obj, string hint, string winMsg)
            {
                string path = $"{ConfigRoot}/{fileName}.asset";
                StageConfig cfg = AssetDatabase.LoadAssetAtPath<StageConfig>(path);
                if (cfg == null)
                {
                    cfg = ScriptableObject.CreateInstance<StageConfig>();
                    AssetDatabase.CreateAsset(cfg, path);
                }
                cfg.stageNumber = num;
                cfg.stageTitle = title;
                cfg.sceneName = scene;
                cfg.puzzleType = type;
                cfg.requiredKeyIds = reqKeys;
                cfg.keyholeMappings = holes;
                cfg.targetPassword = pass;
                cfg.objectiveText = obj;
                cfg.hintText = hint;
                cfg.completionMessage = winMsg;
                EditorUtility.SetDirty(cfg);
                return cfg;
            }

            CreateCfg("Stage1Config", 1, "Stage 1 - Single Key Parlor", "Stage1_Room", PuzzleType.SingleKey,
                new[] { "key_stage1_vase" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Top Keyhole", requiredKeyId = "key_stage1_vase" } },
                "",
                "Explore the room, find the hidden key, and unlock the locker's top keyhole.",
                "Walk behind the wooden table and inspect the base of the flower vase closely.",
                "Stage 1 Cleared! Stage 2 is now unlocked.");

            CreateCfg("Stage2Config", 2, "Stage 2 - Password Vault", "Stage2_Room", PuzzleType.Password,
                new string[0], new KeyholeRequirement[0],
                "123456",
                "Find the clue near the cup and enter the 6-digit password on the locker keypad.",
                "Check the folded clue note right beside the coffee cup on the table. Replace '_' in 123_56.",
                "Vault Unlocked! Stage 3 is now unlocked.");

            CreateCfg("Stage3Config", 3, "Stage 3 - Twin-Key Study", "Stage3_Room", PuzzleType.TwoKeys,
                new[] { "key_stage3_fan", "key_stage3_bookshelf" },
                new[]
                {
                    new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Top Keyhole", requiredKeyId = "key_stage3_fan" },
                    new KeyholeRequirement { keyholeId = "bottom_keyhole", slotLabel = "Bottom Keyhole", requiredKeyId = "key_stage3_bookshelf" }
                },
                "",
                "Discover BOTH hidden keys (bookshelf & ceiling fan) and unlock both keyholes!",
                "Fan Key unlocks the TOP keyhole. Bookshelf Key unlocks the BOTTOM keyhole.",
                "All three currently available stages are completed!");
        }

        private static GameObject SpawnModel(string modelName, Vector3 pos, Quaternion rot, Vector3 scale,
            Dictionary<string, Material> mats, Dictionary<string, string> matOverrides = null, Transform parent = null)
        {
            string path = $"{ModelsRoot}/{modelName}.obj";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"Missing model at {path}");
                return new GameObject(modelName);
            }
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = modelName;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot;
            go.transform.localScale = scale;

            foreach (MeshRenderer mr in go.GetComponentsInChildren<MeshRenderer>(true))
            {
                string childName = mr.gameObject.name;
                int lastUnderscore = childName.LastIndexOf('_');
                string matKey = lastUnderscore >= 0 ? childName.Substring(lastUnderscore + 1) : childName;
                if (matOverrides != null && matOverrides.TryGetValue(matKey, out string overrideName))
                {
                    matKey = overrideName;
                }
                if (mats.TryGetValue(matKey, out Material m))
                {
                    Material[] arr = new Material[mr.sharedMaterials.Length];
                    for (int i = 0; i < arr.Length; i++) arr[i] = m;
                    mr.sharedMaterials = arr;
                }
            }
            return go;
        }

        private static void AddBoxColliderToBounds(GameObject go, bool isTrigger = false, float pad = 0.02f)
        {
            Renderer[] rends = go.GetComponentsInChildren<Renderer>();
            if (rends.Length == 0) return;

            Quaternion savedRot = go.transform.rotation;
            go.transform.rotation = Quaternion.identity;
            Physics.SyncTransforms();

            Bounds b = rends[0].bounds;
            for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);

            BoxCollider bc = go.GetComponent<BoxCollider>();
            if (bc == null) bc = go.AddComponent<BoxCollider>();
            bc.isTrigger = isTrigger;
            bc.center = go.transform.InverseTransformPoint(b.center);
            Vector3 localSize = go.transform.InverseTransformVector(b.size);
            bc.size = new Vector3(Mathf.Abs(localSize.x) + pad, Mathf.Abs(localSize.y) + pad, Mathf.Abs(localSize.z) + pad);

            go.transform.rotation = savedRot;
        }

        private static void SetupLightingAndVolume(int stageNum, Color keyColor, float keyIntensity, float pitchDeg, float yawDeg, Dictionary<string, Material> mats)
        {
            RenderSettings.skybox = mats["MysterySkybox"];
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = stageNum == 2 ? Palette.Hex("#36455A") : Palette.Hex("#4A4642");
            RenderSettings.ambientEquatorColor = stageNum == 2 ? Palette.Hex("#283240") : Palette.Hex("#38322E");
            RenderSettings.ambientGroundColor = Palette.Hex("#1A1715");
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 4.5f;
            RenderSettings.fogEndDistance = 16f;
            RenderSettings.fogColor = stageNum == 2 ? Palette.Hex("#1E2633") : Palette.Hex("#241F1B");

            // Key Directional Light
            GameObject dirGo = new GameObject("Directional_KeyLight");
            Light dir = dirGo.AddComponent<Light>();
            dir.type = LightType.Directional;
            dir.color = keyColor;
            dir.intensity = keyIntensity;
            dir.shadows = LightShadows.Soft;
            dirGo.transform.rotation = Quaternion.Euler(pitchDeg, yawDeg, 0f);

            // Warm interior fill point light
            GameObject fillGo = new GameObject("Room_CeilingLight");
            fillGo.transform.position = new Vector3(0f, 2.85f, 0f);
            Light fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = keyColor;
            fill.intensity = 4.5f;
            fill.range = 9.5f;
            fill.shadows = LightShadows.Soft;

            // Global Post-Processing Volume
            string profPath = $"Assets/Settings/MysteryRoom/Stage{stageNum}_VolumeProfile.asset";
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profPath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profPath);
            }
            profile.components.Clear();

            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.32f);

            var vig = profile.Add<Vignette>(true);
            vig.intensity.Override(0.24f);

            var colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.saturation.Override(8f);
            colorAdj.contrast.Override(6f);

            EditorUtility.SetDirty(profile);

            GameObject volGo = new GameObject("Global_Volume");
            Volume vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }

        private static GameObject CreateCoreManagers(bool includeInventory)
        {
            GameObject root = new GameObject("GameManagers");
            root.AddComponent<SaveManager>();
            var audio = root.AddComponent<AudioManager>();
            AudioClip bgm = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/Music_Suspenseful.ogg");
            AudioClip pickup = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/SFX_PositiveSound01.ogg");
            AudioClip unlock = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/SFX_AmbienceClose.ogg");
            audio.SetMusicClip(bgm);
            audio.SetClipOverrides(pickup, unlock, null);

            root.AddComponent<GameManager>();
            if (includeInventory)
            {
                GameObject invGo = new GameObject("StageInventory");
                invGo.AddComponent<InventoryManager>();
            }
            return root;
        }

        private static Camera CreatePlayerRig(Vector3 spawnPos, float yaw, UIManager ui, out PlayerController playerCtrl, out InteractionManager interMgr)
        {
            GameObject player = new GameObject("Player");
            player.transform.position = spawnPos;
            player.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 1.72f;
            cc.radius = 0.28f;
            cc.center = new Vector3(0f, 0.86f, 0f);
            cc.stepOffset = 0.35f;

            playerCtrl = player.AddComponent<PlayerController>();
            playerCtrl.BindJoystick(ui.Joystick);

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(player.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.56f, 0f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.08f;
            cam.fieldOfView = 62f;
            camGo.AddComponent<AudioListener>();
            var camData = camGo.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;

            CameraController camCtrl = camGo.AddComponent<CameraController>();
            camCtrl.BindPlayerBody(player.transform);

            interMgr = player.AddComponent<InteractionManager>();
            interMgr.BindCamera(cam, camCtrl);
            return cam;
        }

        private static UIManager CreateGameUI(bool isMainMenu)
        {
            // EventSystem with InputSystemUIInputModule (activeInputHandler == 1)
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            GameObject canvasGo = new GameObject("MysteryRoom_UICanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            UIManager ui = canvasGo.AddComponent<UIManager>();

            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            Sprite lockSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_lock.png");
            Sprite starSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_star.png");
            Sprite joyBgSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_joystick_bg.png");
            Sprite joyKnobSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_joystick_knob.png");

            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("defaultKeyIcon").objectReferenceValue = keyGoldSpr;

            // Local UI helper builders
            RectTransform MakeRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta)
            {
                GameObject go = new GameObject(name, typeof(RectTransform));
                go.transform.SetParent(parent, false);
                RectTransform rt = go.GetComponent<RectTransform>();
                rt.anchorMin = anchorMin;
                rt.anchorMax = anchorMax;
                rt.pivot = pivot;
                rt.anchoredPosition = anchoredPos;
                rt.sizeDelta = sizeDelta;
                return rt;
            }

            UnityEngine.UI.Image MakePanel(string name, Transform parent, Color col, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, bool raycast = true)
            {
                RectTransform rt = MakeRect(name, parent, anchorMin, anchorMax, new Vector2(0.5f, 0.5f), anchoredPos, sizeDelta);
                UnityEngine.UI.Image img = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
                img.color = col;
                img.raycastTarget = raycast;
                return img;
            }

            TextMeshProUGUI MakeText(string name, Transform parent, string text, float size, Color col, TextAlignmentOptions align, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
            {
                RectTransform rt = MakeRect(name, parent, anchorMin, anchorMax, new Vector2(0.5f, 0.5f), anchoredPos, sizeDelta);
                TextMeshProUGUI tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
                if (font != null) tmp.font = font;
                tmp.text = text;
                tmp.fontSize = size;
                tmp.color = col;
                tmp.alignment = align;
                tmp.raycastTarget = false;
                return tmp;
            }

            UnityEngine.UI.Button MakeButton(string name, Transform parent, string label, Color bgCol, Color txtCol, float fontSize, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
            {
                UnityEngine.UI.Image img = MakePanel(name, parent, bgCol, anchorMin, anchorMax, anchoredPos, sizeDelta, true);
                UnityEngine.UI.Button btn = img.gameObject.AddComponent<UnityEngine.UI.Button>();
                var colors = btn.colors;
                colors.highlightedColor = bgCol * 1.15f;
                colors.pressedColor = bgCol * 0.85f;
                btn.colors = colors;

                MakeText("Label", img.transform, label, fontSize, txtCol, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                return btn;
            }

            UnityEngine.UI.Slider MakeSlider(string name, Transform parent, Vector2 anchoredPos, string title)
            {
                RectTransform row = MakeRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, new Vector2(560f, 64f));
                MakeText("Title", row, title, 22f, Palette.IvoryText, TextAlignmentOptions.Left, new Vector2(0f, 0f), new Vector2(0.45f, 1f), Vector2.zero, Vector2.zero);

                RectTransform sRt = MakeRect("Slider", row, new Vector2(0.46f, 0.25f), new Vector2(1f, 0.75f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                UnityEngine.UI.Slider slider = sRt.gameObject.AddComponent<UnityEngine.UI.Slider>();
                UnityEngine.UI.Image bg = MakePanel("Background", sRt, Palette.SlateSurface, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false);
                RectTransform fillArea = MakeRect("Fill Area", sRt, new Vector2(0f, 0.1f), new Vector2(1f, 0.9f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                UnityEngine.UI.Image fill = MakePanel("Fill", fillArea, Palette.BrassAccent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false);
                RectTransform handleArea = MakeRect("Handle Slide Area", sRt, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
                UnityEngine.UI.Image handle = MakePanel("Handle", handleArea, Palette.IvoryText, new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, new Vector2(28f, 34f), true);

                slider.fillRect = fill.rectTransform;
                slider.handleRect = handle.rectTransform;
                slider.targetGraphic = handle;
                return slider;
            }

            // 1. MAIN MENU PANEL
            var mainMenu = MakePanel("MainMenuPanel", canvasGo.transform, new Color(Palette.ObsidianBg.r, Palette.ObsidianBg.g, Palette.ObsidianBg.b, 0.55f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false);
            so.FindProperty("mainMenuPanel").objectReferenceValue = mainMenu.gameObject;

            var menuCard = MakePanel("MenuCard", mainMenu.transform, new Color(Palette.CharcoalCard.r, Palette.CharcoalCard.g, Palette.CharcoalCard.b, 0.92f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680f, 680f), true);
            MakeText("GameTitle", menuCard.transform, "MYSTERY ROOM\n<size=32><color=#F2ECE1>HIDDEN KEY & LOCKER PUZZLE</color></size>", 52f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.05f, 0.68f), new Vector2(0.95f, 0.95f), Vector2.zero, Vector2.zero);

            so.FindProperty("playButton").objectReferenceValue = MakeButton("PlayButton", menuCard.transform, "PLAY", Palette.BrassAccent, Palette.ObsidianBg, 30f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(420f, 78f));
            so.FindProperty("mainSettingsButton").objectReferenceValue = MakeButton("SettingsButton", menuCard.transform, "SETTINGS", Palette.SlateSurface, Palette.IvoryText, 24f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -38f), new Vector2(420f, 68f));
            so.FindProperty("profileButton").objectReferenceValue = MakeButton("ProfileButton", menuCard.transform, "PROFILE", Palette.SlateSurface, Palette.IvoryText, 24f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -124f), new Vector2(420f, 68f));
            so.FindProperty("exitButton").objectReferenceValue = MakeButton("ExitButton", menuCard.transform, "EXIT", new Color(0.28f, 0.16f, 0.18f, 1f), Palette.IvoryText, 24f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -210f), new Vector2(420f, 68f));

            // 2. STAGE SELECT PANEL
            var stageSelect = MakePanel("StageSelectPanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            so.FindProperty("stageSelectPanel").objectReferenceValue = stageSelect.gameObject;
            var ssCard = MakePanel("StageSelectCard", stageSelect.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1340f, 720f), true);
            MakeText("Header", ssCard.transform, "SELECT MYSTERY ROOM", 40f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.1f, 0.82f), new Vector2(0.9f, 0.95f), Vector2.zero, Vector2.zero);

            string[] stageNames = { "STAGE 1\nSingle Key Parlor", "STAGE 2\nPassword Vault", "STAGE 3\nTwin-Key Study" };
            SerializedProperty stageBtnsProp = so.FindProperty("stageButtons");
            SerializedProperty stageLocksProp = so.FindProperty("stageLockOverlays");
            SerializedProperty stageBadgesProp = so.FindProperty("stageCompletedBadges");
            SerializedProperty stageStatusProp = so.FindProperty("stageStatusTexts");

            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * 410f;
                var cardBtn = MakeButton($"Stage{i + 1}Button", ssCard.transform, "", Palette.SlateSurface, Palette.IvoryText, 24f,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 10f), new Vector2(360f, 380f));
                stageBtnsProp.GetArrayElementAtIndex(i).objectReferenceValue = cardBtn;

                MakeText("StageTitle", cardBtn.transform, stageNames[i], 28f, Palette.IvoryText, TextAlignmentOptions.Center,
                    new Vector2(0.08f, 0.50f), new Vector2(0.92f, 0.90f), Vector2.zero, Vector2.zero);
                var statusTxt = MakeText("Status", cardBtn.transform, "UNLOCKED", 18f, Palette.BrassHighlight, TextAlignmentOptions.Center,
                    new Vector2(0.08f, 0.10f), new Vector2(0.92f, 0.30f), Vector2.zero, Vector2.zero);
                stageStatusProp.GetArrayElementAtIndex(i).objectReferenceValue = statusTxt;

                // Completed Badge
                var badge = MakePanel("CompletedBadge", cardBtn.transform, Palette.EmeraldSuccess, new Vector2(0.5f, 0.40f), new Vector2(0.5f, 0.40f), Vector2.zero, new Vector2(210f, 40f), false);
                MakeText("Txt", badge.transform, "COMPLETED", 16f, Palette.ObsidianBg, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                stageBadgesProp.GetArrayElementAtIndex(i).objectReferenceValue = badge.gameObject;

                // Lock Overlay
                var lockOv = MakePanel("LockOverlay", cardBtn.transform, new Color(0.06f, 0.08f, 0.11f, 0.78f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false);
                var lockIconImg = MakePanel("LockIcon", lockOv.transform, Color.white, new Vector2(0.5f, 0.58f), new Vector2(0.5f, 0.58f), Vector2.zero, new Vector2(84f, 84f), false);
                lockIconImg.sprite = lockSpr;
                lockIconImg.preserveAspect = true;
                stageLocksProp.GetArrayElementAtIndex(i).objectReferenceValue = lockOv.gameObject;
            }
            so.FindProperty("stageSelectBackButton").objectReferenceValue = MakeButton("BackButton", ssCard.transform, "BACK", Palette.ObsidianBg, Palette.IvoryText, 24f,
                new Vector2(0.5f, 0.10f), new Vector2(0.5f, 0.10f), Vector2.zero, new Vector2(260f, 64f));

            // 3. IN-GAME HUD PANEL
            var hud = MakePanel("HUDPanel", canvasGo.transform, Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false);
            so.FindProperty("hudPanel").objectReferenceValue = hud.gameObject;

            // Crosshair
            var crosshair = MakePanel("Crosshair", hud.transform, new Color(1f, 1f, 1f, 0.85f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, 10f), false);

            // Top-Left Stage Badge
            var topLeft = MakePanel("TopLeftStageCard", hud.transform, new Color(Palette.ObsidianBg.r, Palette.ObsidianBg.g, Palette.ObsidianBg.b, 0.82f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(290f, -72f), new Vector2(520f, 98f), false);
            so.FindProperty("stageHeaderText").objectReferenceValue = MakeText("StageHeader", topLeft.transform, "STAGE 1", 24f, Palette.BrassAccent, TextAlignmentOptions.Left,
                new Vector2(0.05f, 0.52f), new Vector2(0.95f, 0.94f), Vector2.zero, Vector2.zero);
            so.FindProperty("objectiveText").objectReferenceValue = MakeText("Objective", topLeft.transform, "Explore the room...", 16f, Palette.IvoryText, TextAlignmentOptions.Left,
                new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.52f), Vector2.zero, Vector2.zero);

            // Top-Right Utility Buttons
            so.FindProperty("hintButton").objectReferenceValue = MakeButton("HintButton", hud.transform, "HINT", Palette.CharcoalCard, Palette.BrassHighlight, 20f,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-330f, -54f), new Vector2(126f, 58f));
            so.FindProperty("hudSettingsButton").objectReferenceValue = MakeButton("HudSettingsButton", hud.transform, "SETTINGS", Palette.CharcoalCard, Palette.IvoryText, 18f,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-194f, -54f), new Vector2(128f, 58f));
            so.FindProperty("pauseButton").objectReferenceValue = MakeButton("PauseButton", hud.transform, "PAUSE", Palette.CharcoalCard, Palette.IvoryText, 20f,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-68f, -54f), new Vector2(110f, 58f));

            // Bottom-Left Mobile Joystick
            var joyBgImg = MakePanel("MobileJoystick", hud.transform, Color.white, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(170f, 170f), new Vector2(220f, 220f), true);
            joyBgImg.sprite = joyBgSpr;
            var joyKnobImg = MakePanel("Knob", joyBgImg.transform, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96f, 96f), false);
            joyKnobImg.sprite = joyKnobSpr;
            MobileJoystick joy = joyBgImg.gameObject.AddComponent<MobileJoystick>();
            joy.BindParts(joyBgImg.rectTransform, joyKnobImg.rectTransform, 64f);
            so.FindProperty("mobileJoystick").objectReferenceValue = joy;

            // Bottom-Center Inventory Toggle + Drawer
            var invToggle = MakeButton("InventoryToggleButton", hud.transform, "INVENTORY", Palette.CharcoalCard, Palette.BrassAccent, 18f,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 134f), new Vector2(190f, 44f));
            so.FindProperty("inventoryToggleButton").objectReferenceValue = invToggle;

            var invDrawer = MakePanel("InventoryDrawer", hud.transform, new Color(Palette.ObsidianBg.r, Palette.ObsidianBg.g, Palette.ObsidianBg.b, 0.85f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 62f), new Vector2(560f, 92f), true);
            HorizontalLayoutGroup hlg = invDrawer.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.padding = new RectOffset(14, 14, 8, 8);
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            so.FindProperty("inventoryDrawer").objectReferenceValue = invDrawer.gameObject;
            so.FindProperty("inventorySlotsRoot").objectReferenceValue = invDrawer.transform;

            // Bottom-Right Interact Button
            var interBtn = MakeButton("InteractButton", hud.transform, "INTERACT", Palette.BrassAccent, Palette.ObsidianBg, 22f,
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-190f, 150f), new Vector2(280f, 92f));
            so.FindProperty("interactButton").objectReferenceValue = interBtn;
            so.FindProperty("interactButtonLabel").objectReferenceValue = interBtn.GetComponentInChildren<TextMeshProUGUI>();

            // Toast Notification Banner
            var toastBg = MakePanel("ToastBanner", hud.transform, new Color(Palette.CharcoalCard.r, Palette.CharcoalCard.g, Palette.CharcoalCard.b, 0.92f),
                new Vector2(0.5f, 0.82f), new Vector2(0.5f, 0.82f), Vector2.zero, new Vector2(760f, 64f), false);
            var toastTxt = MakeText("ToastText", toastBg.transform, "", 22f, Palette.IvoryText, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-24f, -8f));
            so.FindProperty("toastBanner").objectReferenceValue = toastBg.gameObject;
            so.FindProperty("toastBackground").objectReferenceValue = toastBg;
            so.FindProperty("toastText").objectReferenceValue = toastTxt;

            // 4. INSPECT PANEL
            var inspect = MakePanel("InspectPanel", canvasGo.transform, new Color(Palette.ObsidianBg.r, Palette.ObsidianBg.g, Palette.ObsidianBg.b, 0.35f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            so.FindProperty("inspectPanel").objectReferenceValue = inspect.gameObject;
            var inspectCard = MakePanel("InspectCard", inspect.transform, new Color(Palette.CharcoalCard.r, Palette.CharcoalCard.g, Palette.CharcoalCard.b, 0.94f),
                new Vector2(0.5f, 0.16f), new Vector2(0.5f, 0.16f), Vector2.zero, new Vector2(920f, 220f), true);
            so.FindProperty("inspectTitleText").objectReferenceValue = MakeText("Title", inspectCard.transform, "Object Name", 28f, Palette.BrassAccent, TextAlignmentOptions.Left,
                new Vector2(0.04f, 0.66f), new Vector2(0.76f, 0.92f), Vector2.zero, Vector2.zero);
            so.FindProperty("inspectBodyText").objectReferenceValue = MakeText("Body", inspectCard.transform, "Details...", 21f, Palette.IvoryText, TextAlignmentOptions.TopLeft,
                new Vector2(0.04f, 0.12f), new Vector2(0.76f, 0.64f), Vector2.zero, Vector2.zero);
            so.FindProperty("inspectCloseButton").objectReferenceValue = MakeButton("CloseInspectButton", inspectCard.transform, "CLOSE", Palette.BrassAccent, Palette.ObsidianBg, 22f,
                new Vector2(0.88f, 0.5f), new Vector2(0.88f, 0.5f), Vector2.zero, new Vector2(160f, 68f));

            // 5. KEYPAD PANEL (Stage 2)
            var keypad = MakePanel("KeypadPanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            so.FindProperty("keypadPanel").objectReferenceValue = keypad.gameObject;
            var kpCard = MakePanel("KeypadCard", keypad.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(540f, 780f), true);
            MakeText("KpTitle", kpCard.transform, "LOCKER PASSWORD", 28f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.05f, 0.86f), new Vector2(0.95f, 0.96f), Vector2.zero, Vector2.zero);
            var kpScreen = MakePanel("Screen", kpCard.transform, Palette.ObsidianBg, new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.75f), Vector2.zero, new Vector2(440f, 82f), false);
            so.FindProperty("keypadDisplayText").objectReferenceValue = MakeText("Digits", kpScreen.transform, "_ _ _ _ _ _", 40f, Palette.BrassHighlight, TextAlignmentOptions.Center,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            so.FindProperty("keypadFeedbackText").objectReferenceValue = MakeText("Feedback", kpCard.transform, "Locker Clue: 123_56", 19f, Palette.PewterText, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.60f), new Vector2(0.94f, 0.68f), Vector2.zero, Vector2.zero);

            SerializedProperty kpDigitsProp = so.FindProperty("keypadDigitButtons");
            // 1-9 grid
            for (int d = 1; d <= 9; d++)
            {
                int row = (d - 1) / 3;
                int col = (d - 1) % 3;
                float x = (col - 1) * 145f;
                float y = 24f - row * 94f;
                kpDigitsProp.GetArrayElementAtIndex(d).objectReferenceValue = MakeButton($"Btn_{d}", kpCard.transform, d.ToString(), Palette.SlateSurface, Palette.IvoryText, 28f,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(126f, 78f));
            }
            so.FindProperty("keypadClearButton").objectReferenceValue = MakeButton("Btn_CLR", kpCard.transform, "CLR", new Color(0.32f, 0.2f, 0.22f, 1f), Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-145f, -258f), new Vector2(126f, 78f));
            kpDigitsProp.GetArrayElementAtIndex(0).objectReferenceValue = MakeButton("Btn_0", kpCard.transform, "0", Palette.SlateSurface, Palette.IvoryText, 28f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -258f), new Vector2(126f, 78f));
            so.FindProperty("keypadBackspaceButton").objectReferenceValue = MakeButton("Btn_DEL", kpCard.transform, "DEL", Palette.SlateSurface, Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(145f, -258f), new Vector2(126f, 78f));
            kpCard.rectTransform.sizeDelta = new Vector2(540f, 780f);
            so.FindProperty("keypadSubmitButton").objectReferenceValue = MakeButton("Btn_Unlock", kpCard.transform, "UNLOCK", Palette.EmeraldSuccess, Palette.ObsidianBg, 24f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-78f, -346f), new Vector2(260f, 66f));
            so.FindProperty("keypadCloseButton").objectReferenceValue = MakeButton("Btn_CloseKp", kpCard.transform, "CLOSE", Palette.ObsidianBg, Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(145f, -346f), new Vector2(140f, 66f));

            // 6. PAUSE PANEL
            var pause = MakePanel("PausePanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            so.FindProperty("pausePanel").objectReferenceValue = pause.gameObject;
            var pauseCard = MakePanel("PauseCard", pause.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 520f), true);
            MakeText("PauseHeader", pauseCard.transform, "PAUSED", 38f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.1f, 0.78f), new Vector2(0.9f, 0.94f), Vector2.zero, Vector2.zero);
            so.FindProperty("resumeButton").objectReferenceValue = MakeButton("ResumeButton", pauseCard.transform, "RESUME", Palette.BrassAccent, Palette.ObsidianBg, 24f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 68f), new Vector2(360f, 68f));
            so.FindProperty("restartButton").objectReferenceValue = MakeButton("RestartButton", pauseCard.transform, "RESTART STAGE", Palette.SlateSurface, Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -14f), new Vector2(360f, 64f));
            so.FindProperty("pauseSettingsButton").objectReferenceValue = MakeButton("PauseSettingsButton", pauseCard.transform, "SETTINGS", Palette.SlateSurface, Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -92f), new Vector2(360f, 64f));
            so.FindProperty("pauseMainMenuButton").objectReferenceValue = MakeButton("PauseMainMenuButton", pauseCard.transform, "MAIN MENU", new Color(0.28f, 0.18f, 0.2f, 1f), Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -170f), new Vector2(360f, 64f));

            // 7. SETTINGS PANEL
            var settings = MakePanel("SettingsPanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            so.FindProperty("settingsPanel").objectReferenceValue = settings.gameObject;
            var setCard = MakePanel("SettingsCard", settings.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680f, 480f), true);
            MakeText("SettingsHeader", setCard.transform, "SETTINGS", 36f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.1f, 0.80f), new Vector2(0.9f, 0.94f), Vector2.zero, Vector2.zero);
            var musSlider = MakeSlider("MusicRow", setCard.transform, new Vector2(0f, 64f), "Music Volume");
            var sfxSlider = MakeSlider("SfxRow", setCard.transform, new Vector2(0f, -14f), "SFX Volume");
            var sensSlider = MakeSlider("SensRow", setCard.transform, new Vector2(0f, -92f), "Look Sensitivity");
            sensSlider.minValue = 0.4f;
            sensSlider.maxValue = 2.2f;
            sensSlider.value = 1.0f;
            so.FindProperty("musicSlider").objectReferenceValue = musSlider;
            so.FindProperty("sfxSlider").objectReferenceValue = sfxSlider;
            so.FindProperty("sensitivitySlider").objectReferenceValue = sensSlider;
            so.FindProperty("settingsCloseButton").objectReferenceValue = MakeButton("CloseSettings", setCard.transform, "DONE", Palette.BrassAccent, Palette.ObsidianBg, 24f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -180f), new Vector2(260f, 62f));

            // 8. PROFILE PANEL
            var profile = MakePanel("ProfilePanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            so.FindProperty("profilePanel").objectReferenceValue = profile.gameObject;
            var profCard = MakePanel("ProfileCard", profile.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680f, 520f), true);
            MakeText("ProfHeader", profCard.transform, "DETECTIVE PROFILE", 34f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.1f, 0.82f), new Vector2(0.9f, 0.95f), Vector2.zero, Vector2.zero);

            var inputBg = MakePanel("NameInput", profCard.transform, Palette.ObsidianBg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 92f), new Vector2(460f, 58f), true);
            TMP_InputField nameInput = inputBg.gameObject.AddComponent<TMP_InputField>();
            RectTransform textArea = MakeRect("TextArea", inputBg.transform, new Vector2(0.04f, 0.1f), new Vector2(0.96f, 0.9f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            TextMeshProUGUI inputTxt = MakeText("Text", textArea, "Detective", 24f, Palette.IvoryText, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            nameInput.textViewport = textArea;
            nameInput.textComponent = inputTxt;
            so.FindProperty("playerNameInput").objectReferenceValue = nameInput;

            so.FindProperty("profileSummaryText").objectReferenceValue = MakeText("Summary", profCard.transform, "Completed: 0 / 3", 22f, Palette.IvoryText, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.40f), new Vector2(0.92f, 0.58f), Vector2.zero, Vector2.zero);
            so.FindProperty("cloudStatusText").objectReferenceValue = MakeText("CloudStatus", profCard.transform, "Local Save Active", 18f, Palette.PewterText, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.28f), new Vector2(0.92f, 0.40f), Vector2.zero, Vector2.zero);

            so.FindProperty("cloudSyncButton").objectReferenceValue = MakeButton("CloudSyncBtn", profCard.transform, "SYNC CLOUD", Palette.SlateSurface, Palette.IvoryText, 20f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-130f, -120f), new Vector2(220f, 58f));
            so.FindProperty("resetProgressButton").objectReferenceValue = MakeButton("ResetBtn", profCard.transform, "RESET SAVE", new Color(0.45f, 0.18f, 0.2f, 1f), Palette.IvoryText, 20f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(130f, -120f), new Vector2(220f, 58f));
            so.FindProperty("profileCloseButton").objectReferenceValue = MakeButton("CloseProfBtn", profCard.transform, "CLOSE", Palette.BrassAccent, Palette.ObsidianBg, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -196f), new Vector2(240f, 58f));

            // 9. STAGE COMPLETED PANEL
            var complete = MakePanel("StageCompletePanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            so.FindProperty("stageCompletePanel").objectReferenceValue = complete.gameObject;
            var compCard = MakePanel("CompleteCard", complete.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 580f), true);
            so.FindProperty("completeTitleText").objectReferenceValue = MakeText("CompleteTitle", compCard.transform, "STAGE COMPLETED!", 44f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.78f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);

            SerializedProperty starsProp = so.FindProperty("rewardStars");
            for (int s = 0; s < 3; s++)
            {
                var starImg = MakePanel($"RewardStar_{s + 1}", compCard.transform, Palette.BrassAccent,
                    new Vector2(0.5f, 0.64f), new Vector2(0.5f, 0.64f), new Vector2((s - 1) * 104f, 0f), new Vector2(78f, 78f), false);
                starImg.sprite = starSpr;
                starImg.preserveAspect = true;
                starsProp.GetArrayElementAtIndex(s).objectReferenceValue = starImg.rectTransform;
            }

            so.FindProperty("completeMessageText").objectReferenceValue = MakeText("CompleteMsg", compCard.transform, "Stage unlocked!", 24f, Palette.IvoryText, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.36f), new Vector2(0.92f, 0.54f), Vector2.zero, Vector2.zero);
            so.FindProperty("completeStatsText").objectReferenceValue = MakeText("CompleteStats", compCard.transform, "Clear Time: 00:00", 20f, Palette.PewterText, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.24f), new Vector2(0.92f, 0.36f), Vector2.zero, Vector2.zero);

            var nextBtn = MakeButton("NextStageButton", compCard.transform, "NEXT STAGE", Palette.EmeraldSuccess, Palette.ObsidianBg, 24f,
                new Vector2(0.5f, 0.12f), new Vector2(0.5f, 0.12f), new Vector2(-180f, 0f), new Vector2(240f, 66f));
            so.FindProperty("nextStageButton").objectReferenceValue = nextBtn;
            so.FindProperty("nextStageButtonLabel").objectReferenceValue = nextBtn.GetComponentInChildren<TextMeshProUGUI>();
            so.FindProperty("replayStageButton").objectReferenceValue = MakeButton("ReplayButton", compCard.transform, "REPLAY", Palette.SlateSurface, Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.12f), new Vector2(0.5f, 0.12f), new Vector2(60f, 0f), new Vector2(180f, 66f));
            so.FindProperty("completeMainMenuButton").objectReferenceValue = MakeButton("CompleteMenuButton", compCard.transform, "MENU", Palette.ObsidianBg, Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.12f), new Vector2(0.5f, 0.12f), new Vector2(260f, 0f), new Vector2(160f, 66f));

            so.ApplyModifiedPropertiesWithoutUndo();
            return ui;
        }

        private static void BuildMainMenuScene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: false);
            SetupLightingAndVolume(1, Palette.Stage1KeyLight, 1.15f, 42f, -35f, mats);

            // Showcase parlor room behind menu
            SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage1_Floor" }, { "RoomWall", "Stage1_Wall" }, { "RoomCeiling", "Stage1_Ceiling" }, { "RoomTrim", "Stage1_Trim" }
            });
            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.2f), Quaternion.identity, Vector3.one, mats);
            SpawnModel("WoodenTable", new Vector3(0f, 0f, 0.6f), Quaternion.identity, Vector3.one, mats);
            SpawnModel("FlowerVase", new Vector3(0.15f, 0.785f, 0.6f), Quaternion.identity, Vector3.one, mats);
            SpawnModel("LockerBody", new Vector3(2.2f, 0f, 2.5f), Quaternion.Euler(0f, -155f, 0f), Vector3.one, mats);
            SpawnModel("Armchair", new Vector3(-1.8f, 0f, 1.4f), Quaternion.Euler(0f, 130f, 0f), Vector3.one, mats);
            SpawnModel("FloorLamp", new Vector3(-2.6f, 0f, 2.4f), Quaternion.identity, Vector3.one, mats);

            GameObject camGo = new GameObject("MenuCamera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            camGo.AddComponent<AudioListener>();
            var camData = camGo.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camGo.AddComponent<MenuCameraOrbit>();

            CreateGameUI(isMainMenu: true);
            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/MainMenu.unity");
        }

        private static void BuildStage1Scene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(1, Palette.Stage1KeyLight, 1.20f, 42f, -35f, mats);
            UIManager ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.1f), 0f, ui, out _, out _);

            // Room Shell with wall/floor colliders
            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage1_Floor" }, { "RoomWall", "Stage1_Wall" }, { "RoomCeiling", "Stage1_Ceiling" }, { "RoomTrim", "Stage1_Trim" }
            });
            foreach (MeshCollider mcTarget in room.GetComponentsInChildren<MeshCollider>()) Object.DestroyImmediate(mcTarget);
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>())
            {
                mr.gameObject.AddComponent<MeshCollider>();
            }

            // Furniture & Decorative Objects (all interactive!)
            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.25f), Quaternion.identity, Vector3.one, mats);

            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.35f, 0f, 0.55f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table);
            table.AddComponent<InteractiveObject>().ConfigureBasic("Wooden Table", "Inspect Table", "A sturdy oak parlor table. A ceramic flower vase rests on top.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            GameObject vase = SpawnModel("FlowerVase", new Vector3(-0.10f, 0.788f, 0.62f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(vase);
            vase.AddComponent<InteractiveObject>().ConfigureBasic("Flower Vase", "Inspect Vase", "A glazed ceramic flower vase. Look carefully just behind its base!", true, 3.0f, new Vector3(0f, 0.28f, 0.65f));

            // Hidden Key tucked behind the Flower Vase (not obvious from spawn at -Z!)
            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject hiddenKey = SpawnModel("MysteryKey", new Vector3(-0.08f, 0.80f, 0.80f), Quaternion.Euler(0f, 40f, 0f), Vector3.one * 1.15f, mats);
            hiddenKey.name = "Key_Stage1_Vase";
            AddBoxColliderToBounds(hiddenKey, false, 0.08f);
            hiddenKey.AddComponent<KeyItem>().ConfigureKey("key_stage1_vase", "Brass Parlor Key", "A brass key hidden behind the flower vase.", keyGoldSpr, Palette.KeyGold);

            GameObject armchair = SpawnModel("Armchair", new Vector3(-2.1f, 0f, 1.3f), Quaternion.Euler(0f, 125f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(armchair);
            armchair.AddComponent<InteractiveObject>().ConfigureBasic("Armchair", "Inspect Armchair", "A plush reading armchair angled toward the window.", true, 3.0f, new Vector3(0f, 0.45f, 1.1f));

            GameObject lamp = SpawnModel("FloorLamp", new Vector3(-2.65f, 0f, 2.5f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(lamp);
            lamp.AddComponent<InteractiveObject>().ConfigureBasic("Floor Lamp", "Inspect Lamp", "A warm brass floor lamp illuminating the parlor corner.", true, 3.0f, new Vector3(0f, 0.45f, 1.0f));

            GameObject painting = SpawnModel("FramedPicture", new Vector3(-0.6f, 1.85f, 3.45f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(painting);
            painting.AddComponent<InteractiveObject>().ConfigureBasic("Framed Painting", "Inspect Painting", "An old oil landscape overlooking a quiet coastal cliff.", true, 3.5f, new Vector3(0f, 0.05f, 0.9f));

            // Stage 1 Locker (Single Top Keyhole)
            GameObject lockerRoot = new GameObject("Stage1_Locker");
            lockerRoot.transform.position = new Vector3(2.15f, 0f, 2.35f);
            lockerRoot.transform.rotation = Quaternion.Euler(0f, 195f, 0f);
            SpawnModel("LockerBody", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, lockerRoot.transform);
            BoxCollider l1Col = lockerRoot.AddComponent<BoxCollider>();
            l1Col.center = new Vector3(0f, 0.94f, -0.02f);
            l1Col.size = new Vector3(0.76f, 1.88f, 0.52f);

            GameObject doorPivot = new GameObject("DoorPivot");
            doorPivot.transform.SetParent(lockerRoot.transform, false);
            doorPivot.transform.localPosition = new Vector3(-0.35f, 0f, 0.275f);
            SpawnModel("LockerDoor", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, doorPivot.transform);

            // Top Keyhole mounted on the upper section of the door
            GameObject keyholeGo = SpawnModel("KeyholePlate", new Vector3(0.54f, 1.40f, 0.036f), Quaternion.identity, Vector3.one * 1.15f, mats, null, doorPivot.transform);
            keyholeGo.name = "TopKeyhole";
            BoxCollider khCol = keyholeGo.AddComponent<BoxCollider>();
            khCol.size = new Vector3(0.22f, 0.28f, 0.14f);
            Transform insertAnchor = new GameObject("KeyInsertAnchor").transform;
            insertAnchor.SetParent(keyholeGo.transform, false);
            insertAnchor.localPosition = new Vector3(0f, 0.012f, 0.012f);

            LockerController lockerCtrl = lockerRoot.AddComponent<LockerController>();
            KeyholeController khCtrl = keyholeGo.AddComponent<KeyholeController>();
            GameObject keyModelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelsRoot}/MysteryKey.obj");
            khCtrl.ConfigureKeyhole("top_keyhole", "Top Keyhole", "key_stage1_vase", lockerCtrl, insertAnchor, keyModelPrefab);
            lockerCtrl.ConfigureLocker(PuzzleType.SingleKey, doorPivot.transform, new List<KeyholeController> { khCtrl }, null);

            // StageManager wiring
            GameObject smGo = new GameObject("StageManager");
            StageManager sm = smGo.AddComponent<StageManager>();
            StageConfig cfg = AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage1Config.asset");
            sm.Configure(cfg, lockerCtrl);

            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage1_Room.unity");
        }

        private static void BuildStage2Scene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(2, Palette.Stage2KeyLight, 1.25f, 50f, 40f, mats);
            UIManager ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.1f), 0f, ui, out _, out _);

            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage2_Floor" }, { "RoomWall", "Stage2_Wall" }, { "RoomCeiling", "Stage2_Ceiling" }, { "RoomTrim", "Stage2_Trim" }
            });
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>()) mr.gameObject.AddComponent<MeshCollider>();

            // Table + Cup + Password Clue Note
            GameObject table = SpawnModel("WoodenTable", new Vector3(-1.35f, 0f, 0.85f), Quaternion.Euler(0f, 22f, 0f), Vector3.one, mats, new Dictionary<string, string>
            {
                { "WoodPrimary", "WoodDark" }, { "WoodTrim", "LockerTrim" }
            });
            AddBoxColliderToBounds(table);
            table.AddComponent<InteractiveObject>().ConfigureBasic("Slate Study Table", "Inspect Table", "A dark mahogany desk holding a coffee cup and a folded clue note.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            GameObject cup = SpawnModel("CeramicCup", new Vector3(-1.45f, 0.788f, 0.90f), Quaternion.Euler(0f, -35f, 0f), Vector3.one * 1.15f, mats);
            AddBoxColliderToBounds(cup, false, 0.05f);
            cup.AddComponent<InteractiveObject>().ConfigureBasic("Ceramic Cup", "Inspect Cup", "A warm ceramic mug. Right beside it lies a folded password clue!", true, 3.0f, new Vector3(0f, 0.22f, 0.55f));

            // Clue Note right beside the Cup indicating the missing digit 4
            GameObject clueGo = SpawnModel("ClueNote", new Vector3(-1.18f, 0.790f, 0.80f), Quaternion.Euler(0f, -15f, 0f), Vector3.one * 1.25f, mats);
            AddBoxColliderToBounds(clueGo, false, 0.06f);
            GameObject clueTextGo = new GameObject("ClueWorldText");
            clueTextGo.transform.SetParent(clueGo.transform, false);
            clueTextGo.transform.localPosition = new Vector3(0f, 0.014f, 0f);
            clueTextGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            TextMeshPro clueTmp = clueTextGo.AddComponent<TextMeshPro>();
            clueTmp.fontSize = 0.24f;
            clueTmp.alignment = TextAlignmentOptions.Center;
            clueTmp.color = Palette.ObsidianBg;
            clueTmp.rectTransform.sizeDelta = new Vector2(0.16f, 0.18f);
            clueGo.AddComponent<ClueObject>().ConfigureClue("Password Clue Note", "CODE:\n_ = 4", "A note beside the cup reads:\n\"Missing digit in 123_56 is 4.\"", clueTmp);

            // Decorative Props
            GameObject lamp = SpawnModel("FloorLamp", new Vector3(2.4f, 0f, 2.6f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(lamp);
            lamp.AddComponent<InteractiveObject>().ConfigureBasic("Vault Lamp", "Inspect Lamp", "A standing brass lamp casting light across the vault room.", true, 3.0f, new Vector3(0f, 0.45f, 1.0f));

            GameObject painting = SpawnModel("FramedPicture", new Vector3(0f, 1.9f, 3.45f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(painting);
            painting.AddComponent<InteractiveObject>().ConfigureBasic("Blueprint Frame", "Inspect Frame", "A framed schematic of a 6-digit combination vault.", true, 3.5f, new Vector3(0f, 0.05f, 0.9f));

            // Stage 2 Password Locker (displays 123_56)
            GameObject lockerRoot = new GameObject("Stage2_PasswordLocker");
            lockerRoot.transform.position = new Vector3(1.55f, 0f, 2.30f);
            lockerRoot.transform.rotation = Quaternion.Euler(0f, 198f, 0f);
            SpawnModel("LockerBody", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, lockerRoot.transform);
            BoxCollider l2Col = lockerRoot.AddComponent<BoxCollider>();
            l2Col.center = new Vector3(0f, 0.94f, -0.02f);
            l2Col.size = new Vector3(0.76f, 1.88f, 0.52f);

            GameObject doorPivot = new GameObject("DoorPivot");
            doorPivot.transform.SetParent(lockerRoot.transform, false);
            doorPivot.transform.localPosition = new Vector3(-0.35f, 0f, 0.275f);
            SpawnModel("LockerDoor", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, doorPivot.transform);

            GameObject keypadGo = SpawnModel("KeypadUnit", new Vector3(0.46f, 1.22f, 0.042f), Quaternion.identity, Vector3.one * 1.25f, mats, null, doorPivot.transform);
            BoxCollider kpCol = keypadGo.AddComponent<BoxCollider>();
            kpCol.size = new Vector3(0.30f, 0.38f, 0.14f);

            GameObject lcdTextGo = new GameObject("KeypadWorldDisplay");
            lcdTextGo.transform.SetParent(keypadGo.transform, false);
            lcdTextGo.transform.localPosition = new Vector3(0f, 0.095f, 0.027f);
            lcdTextGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMeshPro lcdTmp = lcdTextGo.AddComponent<TextMeshPro>();
            lcdTmp.fontSize = 0.32f;
            lcdTmp.alignment = TextAlignmentOptions.Center;
            lcdTmp.rectTransform.sizeDelta = new Vector2(0.18f, 0.06f);

            LockerController lockerCtrl = lockerRoot.AddComponent<LockerController>();
            PasswordLockController passCtrl = keypadGo.AddComponent<PasswordLockController>();
            passCtrl.ConfigurePasswordLock("123456", "123_56", lockerCtrl, lcdTmp);
            lockerCtrl.ConfigureLocker(PuzzleType.Password, doorPivot.transform, null, passCtrl);

            GameObject smGo = new GameObject("StageManager");
            StageManager sm = smGo.AddComponent<StageManager>();
            sm.Configure(AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage2Config.asset"), lockerCtrl);

            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage2_Room.unity");
        }

        private static void BuildStage3Scene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(3, Palette.Stage3KeyLight, 1.18f, 38f, -45f, mats);
            UIManager ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.1f), 0f, ui, out _, out _);

            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage3_Floor" }, { "RoomWall", "Stage3_Wall" }, { "RoomCeiling", "Stage3_Ceiling" }, { "RoomTrim", "Stage3_Trim" }
            });
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>()) mr.gameObject.AddComponent<MeshCollider>();

            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.1f), Quaternion.identity, Vector3.one, mats);

            // Bookshelf with Books
            GameObject shelf = SpawnModel("Bookshelf", new Vector3(-2.65f, 0f, 1.65f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats, new Dictionary<string, string>
            {
                { "WoodPrimary", "WoodDark" }
            });
            AddBoxColliderToBounds(shelf);
            shelf.AddComponent<InteractiveObject>().ConfigureBasic("Wooden Bookshelf", "Inspect Bookshelf", "A tall mahogany bookshelf filled with leather-bound volumes. Check between the books!", true, 3.2f, new Vector3(0f, 0.25f, 1.0f));

            string[] bookMats = { "BookCover", "BookCoverAlt1", "BookCoverAlt2" };
            for (int b = 0; b < 6; b++)
            {
                float bz = 1.25f + b * 0.12f;
                float by = (b < 3) ? 1.06f : 1.52f;
                GameObject book = SpawnModel("Book", new Vector3(-2.60f, by, bz), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats, new Dictionary<string, string>
                {
                    { "BookCover", bookMats[b % bookMats.Length] }
                });
                AddBoxColliderToBounds(book, false, 0.02f);
                book.AddComponent<InteractiveObject>().ConfigureBasic($"Leather Book #{b + 1}", "Inspect Book", "A heavy antique mystery tome. Look closely along the shelf behind the books!", true, 3.0f, new Vector3(0f, 0.15f, 0.55f));
            }

            // Hidden Key #1 near the Bookshelf -> unlocks BOTTOM keyhole!
            Sprite keySilverSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_silver.png");
            GameObject shelfKey = SpawnModel("MysteryKey", new Vector3(-2.50f, 1.075f, 1.98f), Quaternion.Euler(0f, 65f, 0f), Vector3.one * 1.18f, mats, new Dictionary<string, string>
            {
                { "KeyMetal", "KeySilver" }
            });
            shelfKey.name = "Key_Stage3_Bookshelf";
            AddBoxColliderToBounds(shelfKey, false, 0.08f);
            shelfKey.AddComponent<KeyItem>().ConfigureKey("key_stage3_bookshelf", "Bookshelf Silver Key", "A silver key discovered on the bookshelf. Fits the BOTTOM keyhole.", keySilverSpr, Palette.KeySilver);

            // Ceiling Fan overhead + Step Stool beneath for easy reach & clear sightline
            GameObject fanHub = SpawnModel("CeilingFanHub", new Vector3(0.35f, 3.28f, 0.35f), Quaternion.identity, Vector3.one, mats);
            GameObject fanBlades = SpawnModel("CeilingFanBlades", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, fanHub.transform);
            BoxCollider fanCol = fanHub.AddComponent<BoxCollider>();
            fanCol.center = new Vector3(0f, -0.32f, 0f);
            fanCol.size = new Vector3(0.32f, 0.42f, 0.32f);
            fanHub.AddComponent<CeilingFanSpinner>().ConfigureFan(fanBlades.transform, 38f);

            GameObject stool = SpawnModel("StepStool", new Vector3(0.35f, 0f, 0.35f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(stool);
            stool.AddComponent<InteractiveObject>().ConfigureBasic("Wooden Step Stool", "Inspect Step Stool", "A sturdy wooden step stool placed directly beneath the ceiling fan. Look up!", true, 3.0f, new Vector3(0f, 0.35f, 0.8f));

            // Hidden Key #2 near the Ceiling Fan -> unlocks TOP keyhole!
            // Positioned visibly beside the ceiling fan housing so looking up from near/on the stool reaches it cleanly
            Sprite keyBrassSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_brass.png");
            GameObject fanKey = SpawnModel("MysteryKey", new Vector3(0.68f, 2.74f, 0.35f), Quaternion.Euler(0f, 15f, 25f), Vector3.one * 1.40f, mats, new Dictionary<string, string>
            {
                { "KeyMetal", "KeyBrass" }
            });
            fanKey.name = "Key_Stage3_Fan";
            AddBoxColliderToBounds(fanKey, false, 0.18f);
            KeyItem fanKeyItem = fanKey.AddComponent<KeyItem>();
            fanKeyItem.ConfigureKey("key_stage3_fan", "Ceiling Fan Brass Key", "A brass key perched near the ceiling fan motor. Fits the TOP keyhole.", keyBrassSpr, Palette.KeyBrass, 3.8f);

            // Decorative Study Table & Armchair
            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.9f, 0f, -0.8f), Quaternion.Euler(0f, 15f, 0f), Vector3.one, mats, new Dictionary<string, string>
            {
                { "WoodPrimary", "WoodDark" }
            });
            AddBoxColliderToBounds(table);
            table.AddComponent<InteractiveObject>().ConfigureBasic("Study Table", "Inspect Table", "An ornate mahogany study desk.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            GameObject lamp = SpawnModel("FloorLamp", new Vector3(2.55f, 0f, -1.85f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(lamp);
            lamp.AddComponent<InteractiveObject>().ConfigureBasic("Study Floor Lamp", "Inspect Lamp", "A classic brass study lamp.", true, 3.0f, new Vector3(0f, 0.45f, 1.0f));

            // Stage 3 Twin-Key Locker (TOP = Fan Key, BOTTOM = Bookshelf Key)
            GameObject lockerRoot = new GameObject("Stage3_TwinKeyLocker");
            lockerRoot.transform.position = new Vector3(2.15f, 0f, 2.25f);
            lockerRoot.transform.rotation = Quaternion.Euler(0f, 200f, 0f);
            SpawnModel("LockerBody", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, lockerRoot.transform);
            BoxCollider l3Col = lockerRoot.AddComponent<BoxCollider>();
            l3Col.center = new Vector3(0f, 0.94f, -0.02f);
            l3Col.size = new Vector3(0.76f, 1.88f, 0.52f);

            GameObject doorPivot = new GameObject("DoorPivot");
            doorPivot.transform.SetParent(lockerRoot.transform, false);
            doorPivot.transform.localPosition = new Vector3(-0.35f, 0f, 0.275f);
            SpawnModel("LockerDoor", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, doorPivot.transform);

            GameObject keyModelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelsRoot}/MysteryKey.obj");

            // TOP Keyhole -> Fan Key
            GameObject topKhGo = SpawnModel("KeyholePlate", new Vector3(0.54f, 1.42f, 0.036f), Quaternion.identity, Vector3.one * 1.18f, mats, null, doorPivot.transform);
            topKhGo.name = "TopKeyhole";
            topKhGo.AddComponent<BoxCollider>().size = new Vector3(0.22f, 0.28f, 0.14f);
            Transform topAnchor = new GameObject("TopKeyAnchor").transform;
            topAnchor.SetParent(topKhGo.transform, false);
            topAnchor.localPosition = new Vector3(0f, 0.012f, 0.012f);

            // BOTTOM Keyhole -> Bookshelf Key
            GameObject botKhGo = SpawnModel("KeyholePlate", new Vector3(0.54f, 0.58f, 0.036f), Quaternion.identity, Vector3.one * 1.18f, mats, null, doorPivot.transform);
            botKhGo.name = "BottomKeyhole";
            botKhGo.AddComponent<BoxCollider>().size = new Vector3(0.22f, 0.28f, 0.14f);
            Transform botAnchor = new GameObject("BottomKeyAnchor").transform;
            botAnchor.SetParent(botKhGo.transform, false);
            botAnchor.localPosition = new Vector3(0f, 0.012f, 0.012f);

            LockerController lockerCtrl = lockerRoot.AddComponent<LockerController>();
            KeyholeController topKh = topKhGo.AddComponent<KeyholeController>();
            KeyholeController botKh = botKhGo.AddComponent<KeyholeController>();

            topKh.ConfigureKeyhole("top_keyhole", "Top Keyhole", "key_stage3_fan", lockerCtrl, topAnchor, keyModelPrefab);
            botKh.ConfigureKeyhole("bottom_keyhole", "Bottom Keyhole", "key_stage3_bookshelf", lockerCtrl, botAnchor, keyModelPrefab);
            lockerCtrl.ConfigureLocker(PuzzleType.TwoKeys, doorPivot.transform, new List<KeyholeController> { topKh, botKh }, null);

            GameObject smGo = new GameObject("StageManager");
            StageManager sm = smGo.AddComponent<StageManager>();
            sm.Configure(AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage3Config.asset"), lockerCtrl);

            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage3_Room.unity");
        }

        private static void UpdateBuildSettings(bool includeStage2, bool includeStage3)
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene($"{ScenesRoot}/MainMenu.unity", true),
                new EditorBuildSettingsScene($"{ScenesRoot}/Stage1_Room.unity", true)
            };
            if (includeStage2) scenes.Add(new EditorBuildSettingsScene($"{ScenesRoot}/Stage2_Room.unity", true));
            if (includeStage3) scenes.Add(new EditorBuildSettingsScene($"{ScenesRoot}/Stage3_Room.unity", true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
