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
    public static partial class MysteryRoomSceneBuilder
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
            UpdateBuildSettings(1);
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
            UpdateBuildSettings(2);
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
            UpdateBuildSettings(3);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] Stage 3 built successfully.");
        }

        [MenuItem("MysteryRoom/4. Build Stage 4 (Vase Hidden Key)")]
        public static void BuildStage4Only()
        {
            EnsureFolders();
            var mats = CreateOrUpdateMaterials();
            CreateStageConfigs();
            BuildStage4Scene(mats);
            UpdateBuildSettings(4);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] Stage 4 built successfully.");
        }

        [MenuItem("MysteryRoom/5. Build Stages 5-10")]
        public static void BuildStages5To10()
        {
            EnsureFolders();
            ConfigureImportSettings();
            var mats = CreateOrUpdateMaterials();
            CreateStageConfigs();
            BuildStage5Scene(mats);
            BuildStage6Scene(mats);
            BuildStage7Scene(mats);
            BuildStage8Scene(mats);
            BuildStage9Scene(mats);
            BuildStage10Scene(mats);
            UpdateBuildSettings(10);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] Stages 5-10 built successfully.");
        }

        [MenuItem("MysteryRoom/6. Build Stages 11-20")]
        public static void BuildStages11To20()
        {
            EnsureFolders();
            ConfigureImportSettings();
            var mats = CreateOrUpdateMaterials();
            CreateStageConfigs();
            BuildStage11Scene(mats);
            BuildStage12Scene(mats);
            BuildStage13Scene(mats);
            BuildStage14Scene(mats);
            BuildStage15Scene(mats);
            BuildStage16Scene(mats);
            BuildStage17Scene(mats);
            BuildStage18Scene(mats);
            BuildStage19Scene(mats);
            BuildStage20Scene(mats);
            UpdateBuildSettings(20);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] Stages 11-20 built successfully.");
        }

        [MenuItem("MysteryRoom/7. Build Stages 21-40")]
        public static void BuildStages21To40()
        {
            EnsureFolders();
            ConfigureImportSettings();
            var mats = CreateOrUpdateMaterials();
            CreateStageConfigs();
            BuildStage21Scene(mats); BuildStage22Scene(mats); BuildStage23Scene(mats); BuildStage24Scene(mats);
            BuildStage25Scene(mats); BuildStage26Scene(mats); BuildStage27Scene(mats); BuildStage28Scene(mats);
            BuildStage29Scene(mats); BuildStage30Scene(mats); BuildStage31Scene(mats); BuildStage32Scene(mats);
            BuildStage33Scene(mats); BuildStage34Scene(mats); BuildStage35Scene(mats); BuildStage36Scene(mats);
            BuildStage37Scene(mats); BuildStage38Scene(mats); BuildStage39Scene(mats); BuildStage40Scene(mats);
            UpdateBuildSettings(40);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] Stages 21-40 built successfully.");
        }

        [MenuItem("MysteryRoom/8. Build Stages 41-70")]
        public static void BuildStages41To70()
        {
            Stage41To70AssetGenerator.EnsureStage41To70Assets();
            EnsureFolders();
            ConfigureImportSettings();
            var mats = CreateOrUpdateMaterials();
            CreateStageConfigs();
            BuildStage41Scene(mats); BuildStage42Scene(mats); BuildStage43Scene(mats); BuildStage44Scene(mats); BuildStage45Scene(mats);
            BuildStage46Scene(mats); BuildStage47Scene(mats); BuildStage48Scene(mats); BuildStage49Scene(mats); BuildStage50Scene(mats);
            BuildStage51Scene(mats); BuildStage52Scene(mats); BuildStage53Scene(mats); BuildStage54Scene(mats); BuildStage55Scene(mats);
            BuildStage56Scene(mats); BuildStage57Scene(mats); BuildStage58Scene(mats); BuildStage59Scene(mats); BuildStage60Scene(mats);
            BuildStage61Scene(mats); BuildStage62Scene(mats); BuildStage63Scene(mats); BuildStage64Scene(mats); BuildStage65Scene(mats);
            BuildStage66Scene(mats); BuildStage67Scene(mats); BuildStage68Scene(mats); BuildStage69Scene(mats); BuildStage70Scene(mats);
            UpdateBuildSettings(70);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] Stages 41-70 built successfully.");
        }

        [MenuItem("MysteryRoom/9. Build Stages 71-100")]
        public static void BuildStages71To100()
        {
            Stage71To100AssetGenerator.EnsureStage71To100Assets();
            EnsureFolders();
            ConfigureImportSettings();
            var mats = CreateOrUpdateMaterials();
            CreateStageConfigs();
            BuildStage71Scene(mats); BuildStage72Scene(mats); BuildStage73Scene(mats); BuildStage74Scene(mats); BuildStage75Scene(mats);
            BuildStage76Scene(mats); BuildStage77Scene(mats); BuildStage78Scene(mats); BuildStage79Scene(mats); BuildStage80Scene(mats);
            BuildStage81Scene(mats); BuildStage82Scene(mats); BuildStage83Scene(mats); BuildStage84Scene(mats); BuildStage85Scene(mats);
            BuildStage86Scene(mats); BuildStage87Scene(mats); BuildStage88Scene(mats); BuildStage89Scene(mats); BuildStage90Scene(mats);
            BuildStage91Scene(mats); BuildStage92Scene(mats); BuildStage93Scene(mats); BuildStage94Scene(mats); BuildStage95Scene(mats);
            BuildStage96Scene(mats); BuildStage97Scene(mats); BuildStage98Scene(mats); BuildStage99Scene(mats); BuildStage100Scene(mats);
            UpdateBuildSettings(100);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] Stages 71-100 built successfully.");
        }

        [MenuItem("MysteryRoom/Build All (Stages 1-100 + MainMenu)")]
        public static void BuildAll()
        {
            Stage71To100AssetGenerator.EnsureStage71To100Assets();
            EnsureFolders();
            ConfigureImportSettings();
            var mats = CreateOrUpdateMaterials();
            CreateStageConfigs();
            BuildMainMenuScene(mats);
            BuildStage1Scene(mats); BuildStage2Scene(mats); BuildStage3Scene(mats); BuildStage4Scene(mats); BuildStage5Scene(mats);
            BuildStage6Scene(mats); BuildStage7Scene(mats); BuildStage8Scene(mats); BuildStage9Scene(mats); BuildStage10Scene(mats);
            BuildStage11Scene(mats); BuildStage12Scene(mats); BuildStage13Scene(mats); BuildStage14Scene(mats); BuildStage15Scene(mats);
            BuildStage16Scene(mats); BuildStage17Scene(mats); BuildStage18Scene(mats); BuildStage19Scene(mats); BuildStage20Scene(mats);
            BuildStage21Scene(mats); BuildStage22Scene(mats); BuildStage23Scene(mats); BuildStage24Scene(mats); BuildStage25Scene(mats);
            BuildStage26Scene(mats); BuildStage27Scene(mats); BuildStage28Scene(mats); BuildStage29Scene(mats); BuildStage30Scene(mats);
            BuildStage31Scene(mats); BuildStage32Scene(mats); BuildStage33Scene(mats); BuildStage34Scene(mats); BuildStage35Scene(mats);
            BuildStage36Scene(mats); BuildStage37Scene(mats); BuildStage38Scene(mats); BuildStage39Scene(mats); BuildStage40Scene(mats);
            BuildStage41Scene(mats); BuildStage42Scene(mats); BuildStage43Scene(mats); BuildStage44Scene(mats); BuildStage45Scene(mats);
            BuildStage46Scene(mats); BuildStage47Scene(mats); BuildStage48Scene(mats); BuildStage49Scene(mats); BuildStage50Scene(mats);
            BuildStage51Scene(mats); BuildStage52Scene(mats); BuildStage53Scene(mats); BuildStage54Scene(mats); BuildStage55Scene(mats);
            BuildStage56Scene(mats); BuildStage57Scene(mats); BuildStage58Scene(mats); BuildStage59Scene(mats); BuildStage60Scene(mats);
            BuildStage61Scene(mats); BuildStage62Scene(mats); BuildStage63Scene(mats); BuildStage64Scene(mats); BuildStage65Scene(mats);
            BuildStage66Scene(mats); BuildStage67Scene(mats); BuildStage68Scene(mats); BuildStage69Scene(mats); BuildStage70Scene(mats);
            BuildStage71Scene(mats); BuildStage72Scene(mats); BuildStage73Scene(mats); BuildStage74Scene(mats); BuildStage75Scene(mats);
            BuildStage76Scene(mats); BuildStage77Scene(mats); BuildStage78Scene(mats); BuildStage79Scene(mats); BuildStage80Scene(mats);
            BuildStage81Scene(mats); BuildStage82Scene(mats); BuildStage83Scene(mats); BuildStage84Scene(mats); BuildStage85Scene(mats);
            BuildStage86Scene(mats); BuildStage87Scene(mats); BuildStage88Scene(mats); BuildStage89Scene(mats); BuildStage90Scene(mats);
            BuildStage91Scene(mats); BuildStage92Scene(mats); BuildStage93Scene(mats); BuildStage94Scene(mats); BuildStage95Scene(mats);
            BuildStage96Scene(mats); BuildStage97Scene(mats); BuildStage98Scene(mats); BuildStage99Scene(mats); BuildStage100Scene(mats);
            UpdateBuildSettings(100);
            AssetDatabase.SaveAssets();
            Debug.Log("[MysteryRoomSceneBuilder] All 100 stages and MainMenu built successfully.");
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

            MakeMat("Stage4_Floor", Palette.Hex("#BA936D"), 0f, 0.40f, "tex_wood_oak.png", 4f);
            MakeMat("Stage4_Wall", Palette.Stage4Wall, 0f, 0.18f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage4_Ceiling", Palette.Hex("#E3DCCE"), 0f, 0.14f);
            MakeMat("Stage4_Trim", Palette.Stage4Trim, 0f, 0.30f);

            MakeMat("Stage5_Floor", Palette.Hex("#9B7A62"), 0f, 0.40f, "tex_wood_oak.png", 4f);
            MakeMat("Stage5_Wall", Palette.Stage5Wall, 0f, 0.18f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage5_Ceiling", Palette.Hex("#EAE4D6"), 0f, 0.14f);
            MakeMat("Stage5_Trim", Palette.Stage5Trim, 0f, 0.34f);

            MakeMat("Stage6_Floor", Palette.Stage6Floor, 0.04f, 0.42f, "tex_slate_floor.png", 4f);
            MakeMat("Stage6_Wall", Palette.Stage6Wall, 0f, 0.22f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage6_Ceiling", Palette.Hex("#DCE4EA"), 0f, 0.14f);
            MakeMat("Stage6_Trim", Palette.Stage6Trim, 0.15f, 0.35f);

            MakeMat("Stage7_Floor", Palette.Hex("#A87354"), 0f, 0.42f, "tex_wood_mahogany.png", 4f);
            MakeMat("Stage7_Wall", Palette.Stage7Wall, 0f, 0.20f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage7_Ceiling", Palette.Hex("#DDD2BE"), 0f, 0.14f);
            MakeMat("Stage7_Trim", Palette.Stage7Trim, 0f, 0.32f);

            MakeMat("Stage8_Floor", Palette.Stage8Floor, 0.05f, 0.48f, "tex_slate_floor.png", 4f);
            MakeMat("Stage8_Wall", Palette.Stage8Wall, 0f, 0.24f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage8_Ceiling", Palette.Hex("#C7BFC9"), 0f, 0.16f);
            MakeMat("Stage8_Trim", Palette.Stage8Trim, 0.1f, 0.36f);

            MakeMat("Stage9_Floor", Palette.Stage9Floor, 0.1f, 0.50f, "tex_slate_floor.png", 4f);
            MakeMat("Stage9_Wall", Palette.Stage9Wall, 0.08f, 0.28f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage9_Ceiling", Palette.Hex("#323B46"), 0f, 0.16f);
            MakeMat("Stage9_Trim", Palette.Stage9Trim, 0.35f, 0.44f);

            MakeMat("Stage10_Floor", Palette.Stage10Floor, 0.06f, 0.58f, "tex_slate_floor.png", 4f);
            MakeMat("Stage10_Wall", Palette.Stage10Wall, 0f, 0.26f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage10_Ceiling", Palette.Hex("#B5CFE0"), 0f, 0.18f);
            MakeMat("Stage10_Trim", Palette.Stage10Trim, 0.15f, 0.38f);

            // Stages 11-20 Room Materials
            MakeMat("Stage11_Floor", Palette.Stage11Floor, 0f, 0.36f, "tex_wood_mahogany.png", 4f);
            MakeMat("Stage11_Wall", Palette.Stage11Wall, 0f, 0.18f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage11_Ceiling", Palette.Hex("#DED3BF"), 0f, 0.14f);
            MakeMat("Stage11_Trim", Palette.Stage11Trim, 0f, 0.30f);

            MakeMat("Stage12_Floor", Palette.Stage12Floor, 0.05f, 0.42f, "tex_slate_floor.png", 4f);
            MakeMat("Stage12_Wall", Palette.Stage12Wall, 0f, 0.20f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage12_Ceiling", Palette.Hex("#20242D"), 0f, 0.15f);
            MakeMat("Stage12_Trim", Palette.Stage12Trim, 0.1f, 0.32f);

            MakeMat("Stage13_Floor", Palette.Stage13Floor, 0.08f, 0.52f, "tex_slate_floor.png", 4f);
            MakeMat("Stage13_Wall", Palette.Stage13Wall, 0.02f, 0.25f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage13_Ceiling", Palette.Hex("#8FA4AE"), 0f, 0.18f);
            MakeMat("Stage13_Trim", Palette.Stage13Trim, 0.25f, 0.40f);

            MakeMat("Stage14_Floor", Palette.Stage14Floor, 0.15f, 0.56f, "tex_slate_floor.png", 4f);
            MakeMat("Stage14_Wall", Palette.Stage14Wall, 0.12f, 0.32f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage14_Ceiling", Palette.Hex("#212B39"), 0.1f, 0.22f);
            MakeMat("Stage14_Trim", Palette.Stage14Trim, 0.4f, 0.50f);

            MakeMat("Stage15_Floor", Palette.Hex("#9A7152"), 0f, 0.40f, "tex_wood_oak.png", 4f);
            MakeMat("Stage15_Wall", Palette.Stage15Wall, 0f, 0.18f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage15_Ceiling", Palette.Hex("#EAE1D2"), 0f, 0.14f);
            MakeMat("Stage15_Trim", Palette.Stage15Trim, 0f, 0.32f);

            MakeMat("Stage16_Floor", Palette.Hex("#784852"), 0f, 0.42f, "tex_wood_mahogany.png", 4f);
            MakeMat("Stage16_Wall", Palette.Stage16Wall, 0f, 0.20f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage16_Ceiling", Palette.Hex("#E3D3C8"), 0f, 0.14f);
            MakeMat("Stage16_Trim", Palette.Stage16Trim, 0f, 0.34f);

            MakeMat("Stage17_Floor", Palette.Stage17Floor, 0f, 0.36f, "tex_wood_oak.png", 4f);
            MakeMat("Stage17_Wall", Palette.Stage17Wall, 0f, 0.20f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage17_Ceiling", Palette.Hex("#DDD6C8"), 0f, 0.14f);
            MakeMat("Stage17_Trim", Palette.Stage17Trim, 0f, 0.32f);

            MakeMat("Stage18_Floor", Palette.Stage18Floor, 0.12f, 0.54f, "tex_slate_floor.png", 4f);
            MakeMat("Stage18_Wall", Palette.Stage18Wall, 0.08f, 0.28f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage18_Ceiling", Palette.Hex("#2F3D4D"), 0f, 0.20f);
            MakeMat("Stage18_Trim", Palette.Stage18Trim, 0.3f, 0.45f);

            MakeMat("Stage19_Floor", Palette.Stage19Floor, 0f, 0.24f, "tex_slate_floor.png", 4f);
            MakeMat("Stage19_Wall", Palette.Stage19Wall, 0f, 0.20f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage19_Ceiling", Palette.Hex("#8E7757"), 0f, 0.15f);
            MakeMat("Stage19_Trim", Palette.Stage19Trim, 0f, 0.26f);

            MakeMat("Stage20_Floor", Palette.Stage20Floor, 0.18f, 0.56f, "tex_slate_floor.png", 4f);
            MakeMat("Stage20_Wall", Palette.Stage20Wall, 0.12f, 0.34f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage20_Ceiling", Palette.Hex("#1E2836"), 0.1f, 0.25f);
            MakeMat("Stage20_Trim", Palette.Stage20Trim, 0.42f, 0.52f);

            // Stages 21-40 Room & Prop Materials
            MakeMat("Stage21_Floor", Palette.Hex("#36312C"), 0.04f, 0.30f, "tex_slate_floor.png", 4f);
            MakeMat("Stage21_Wall", Palette.Hex("#47423B"), 0f, 0.22f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage21_Ceiling", Palette.Hex("#282420"), 0f, 0.15f);
            MakeMat("Stage21_Trim", Palette.Hex("#6C5840"), 0.25f, 0.38f);

            MakeMat("Stage22_Floor", Palette.Hex("#232A34"), 0.14f, 0.50f, "tex_slate_floor.png", 4f);
            MakeMat("Stage22_Wall", Palette.Hex("#2F3A47"), 0.1f, 0.28f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage22_Ceiling", Palette.Hex("#1A2029"), 0.1f, 0.2f);
            MakeMat("Stage22_Trim", Palette.DangerRed, 0.35f, 0.48f);

            MakeMat("Stage23_Floor", Palette.Hex("#5B4333"), 0f, 0.38f, "tex_wood_mahogany.png", 4f);
            MakeMat("Stage23_Wall", Palette.Hex("#2D2C3A"), 0f, 0.20f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage23_Ceiling", Palette.Hex("#1E1D29"), 0f, 0.14f);
            MakeMat("Stage23_Trim", Palette.UvViolet, 0.25f, 0.40f);

            MakeMat("Stage24_Floor", Palette.Hex("#3E4A59"), 0.12f, 0.48f, "tex_slate_floor.png", 4f);
            MakeMat("Stage24_Wall", Palette.Hex("#526173"), 0.08f, 0.28f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage24_Ceiling", Palette.Hex("#2E3845"), 0.08f, 0.22f);
            MakeMat("Stage24_Trim", Palette.BrassAccent, 0.4f, 0.55f);

            MakeMat("Stage25_Floor", Palette.Hex("#292C38"), 0.08f, 0.56f, "tex_slate_floor.png", 4f);
            MakeMat("Stage25_Wall", Palette.Hex("#3D4254"), 0.05f, 0.30f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage25_Ceiling", Palette.Hex("#202430"), 0.05f, 0.22f);
            MakeMat("Stage25_Trim", Palette.HoloCyan, 0.35f, 0.50f);

            MakeMat("Stage26_Floor", Palette.Hex("#4D352B"), 0f, 0.38f, "tex_wood_mahogany.png", 4f);
            MakeMat("Stage26_Wall", Palette.Hex("#5B3D38"), 0f, 0.22f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage26_Ceiling", Palette.Hex("#352420"), 0f, 0.16f);
            MakeMat("Stage26_Trim", Palette.BrassAccent, 0.3f, 0.42f);

            MakeMat("Stage27_Floor", Palette.Hex("#181A1E"), 0.04f, 0.30f, "tex_slate_floor.png", 4f);
            MakeMat("Stage27_Wall", Palette.Hex("#22252B"), 0f, 0.18f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage27_Ceiling", Palette.Hex("#121317"), 0f, 0.12f);
            MakeMat("Stage27_Trim", Palette.DangerRed, 0.25f, 0.35f);

            MakeMat("Stage28_Floor", Palette.Hex("#2B3D3A"), 0.08f, 0.52f, "tex_slate_floor.png", 4f);
            MakeMat("Stage28_Wall", Palette.Hex("#D8E6E2"), 0f, 0.24f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage28_Ceiling", Palette.Hex("#B8C9C4"), 0f, 0.18f);
            MakeMat("Stage28_Trim", Palette.EmeraldSuccess, 0.25f, 0.42f);

            MakeMat("Stage29_Floor", Palette.Hex("#4C382B"), 0f, 0.38f, "tex_wood_oak.png", 4f);
            MakeMat("Stage29_Wall", Palette.Hex("#6B422D"), 0f, 0.24f, "tex_wood_mahogany.png", 3f);
            MakeMat("Stage29_Ceiling", Palette.Hex("#36261E"), 0f, 0.18f);
            MakeMat("Stage29_Trim", Palette.BrassAccent, 0.55f, 0.55f);

            MakeMat("Stage30_Floor", Palette.Hex("#6D5B45"), 0f, 0.25f, "tex_slate_floor.png", 4f);
            MakeMat("Stage30_Wall", Palette.Hex("#8B7558"), 0f, 0.18f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage30_Ceiling", Palette.Hex("#544533"), 0f, 0.15f);
            MakeMat("Stage30_Trim", Palette.MansionGold, 0.65f, 0.60f);

            MakeMat("Stage31_Floor", Palette.Hex("#27233E"), 0.08f, 0.48f, "tex_slate_floor.png", 4f);
            MakeMat("Stage31_Wall", Palette.Hex("#393359"), 0.05f, 0.24f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage31_Ceiling", Palette.Hex("#1D1930"), 0.05f, 0.2f);
            MakeMat("Stage31_Trim", Palette.HoloCyan, 0.4f, 0.55f);

            MakeMat("Stage32_Floor", Palette.Hex("#1E242E"), 0.15f, 0.55f, "tex_slate_floor.png", 4f);
            MakeMat("Stage32_Wall", Palette.Hex("#2B3340"), 0.12f, 0.32f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage32_Ceiling", Palette.Hex("#151A22"), 0.1f, 0.25f);
            MakeMat("Stage32_Trim", Palette.DangerRed, 0.45f, 0.6f);

            MakeMat("Stage33_Floor", Palette.Hex("#43413E"), 0.06f, 0.35f, "tex_slate_floor.png", 4f);
            MakeMat("Stage33_Wall", Palette.Hex("#5A5650"), 0.04f, 0.22f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage33_Ceiling", Palette.Hex("#302E2B"), 0.04f, 0.15f);
            MakeMat("Stage33_Trim", Palette.GoldAccent, 0.35f, 0.48f);

            MakeMat("Stage34_Floor", Palette.Hex("#3A3F42"), 0.05f, 0.34f, "tex_slate_floor.png", 4f);
            MakeMat("Stage34_Wall", Palette.Hex("#52585D"), 0.04f, 0.20f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage34_Ceiling", Palette.Hex("#2D3135"), 0.04f, 0.15f);
            MakeMat("Stage34_Trim", Palette.SilverChrome, 0.5f, 0.5f);

            MakeMat("Stage35_Floor", Palette.Hex("#183645"), 0.10f, 0.56f, "tex_slate_floor.png", 4f);
            MakeMat("Stage35_Wall", Palette.Hex("#224D61"), 0.08f, 0.35f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage35_Ceiling", Palette.Hex("#112833"), 0.08f, 0.25f);
            MakeMat("Stage35_Trim", Palette.HoloCyan, 0.4f, 0.6f);

            MakeMat("Stage36_Floor", Palette.Hex("#192231"), 0.18f, 0.60f, "tex_slate_floor.png", 4f);
            MakeMat("Stage36_Wall", Palette.Hex("#243147"), 0.15f, 0.38f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage36_Ceiling", Palette.Hex("#111824"), 0.12f, 0.28f);
            MakeMat("Stage36_Trim", Palette.HoloCyan, 0.55f, 0.72f);

            MakeMat("Stage37_Floor", Palette.Hex("#543A2A"), 0f, 0.38f, "tex_wood_mahogany.png", 4f);
            MakeMat("Stage37_Wall", Palette.Hex("#6B6358"), 0f, 0.20f, "tex_plaster_cream.png", 3f);
            MakeMat("Stage37_Ceiling", Palette.Hex("#423D36"), 0f, 0.16f);
            MakeMat("Stage37_Trim", Palette.BrassAccent, 0.35f, 0.42f);

            MakeMat("Stage38_Floor", Palette.Hex("#232A3E"), 0.14f, 0.52f, "tex_slate_floor.png", 4f);
            MakeMat("Stage38_Wall", Palette.Hex("#313B57"), 0.1f, 0.30f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage38_Ceiling", Palette.Hex("#1A2030"), 0.1f, 0.24f);
            MakeMat("Stage38_Trim", Palette.UvViolet, 0.4f, 0.6f);

            MakeMat("Stage39_Floor", Palette.Hex("#36313E"), 0.1f, 0.45f, "tex_slate_floor.png", 4f);
            MakeMat("Stage39_Wall", Palette.Hex("#4B4557"), 0.08f, 0.25f, "tex_wall_slate_teal.png", 3f);
            MakeMat("Stage39_Ceiling", Palette.Hex("#27232E"), 0.06f, 0.2f);
            MakeMat("Stage39_Trim", Palette.GoldAccent, 0.4f, 0.5f);

            MakeMat("Stage40_Floor", Palette.Hex("#4A2F22"), 0.08f, 0.46f, "tex_wood_mahogany.png", 5f);
            MakeMat("Stage40_Wall", Palette.Hex("#5B4539"), 0.05f, 0.24f, "tex_plaster_cream.png", 4f);
            MakeMat("Stage40_Ceiling", Palette.Hex("#33251F"), 0.05f, 0.2f);
            MakeMat("Stage40_Trim", Palette.MansionGold, 0.78f, 0.72f);

            MakeMat("UvGlow", Palette.UvViolet, 0.2f, 0.6f, null, 1f, Palette.UvViolet * 1.4f);
            MakeMat("HoloGlow", Palette.HoloCyan, 0.3f, 0.75f, null, 1f, Palette.HoloCyan * 1.3f);
            MakeMat("DangerEmissive", Palette.DangerRed, 0.2f, 0.5f, null, 1f, Palette.DangerRed * 1.6f);
            MakeMat("MansionGoldMat", Palette.MansionGold, 0.9f, 0.85f, null, 1f, Palette.MansionGold * 0.4f);
            MakeMat("ShadowMat", Palette.Hex("#0B0C10"), 0.05f, 0.18f);
            MakeMat("ChemSulfur", Palette.Hex("#E8D33A"), 0.1f, 0.65f);
            MakeMat("ChemCobalt", Palette.Hex("#2F74DB"), 0.1f, 0.65f);
            MakeMat("ChemEmerald", Palette.Hex("#2FB86F"), 0.1f, 0.65f);
            MakeMat("ChemViolet", Palette.Hex("#8E4CE6"), 0.1f, 0.65f);
            MakeMat("ChemCrimson", Palette.Hex("#CF3344"), 0.1f, 0.65f);

            // Stage 41-70 New Asset Materials
            MakeMat("MuseumSandstone", Palette.MuseumSandstone, 0f, 0.25f, "tex_plaster_cream.png", 2f);
            MakeMat("VelvetCurtain", Palette.VelvetCurtain, 0f, 0.18f);
            MakeMat("GreenhouseMoss", Palette.GreenhouseMoss, 0f, 0.22f);
            MakeMat("PostOfficeTan", Palette.PostOfficeTan, 0f, 0.30f, "tex_wood_oak.png", 2f);
            MakeMat("VaultSteel", Palette.VaultSteel, 0.72f, 0.65f);
            MakeMat("CinemaSepia", Palette.CinemaSepia, 0f, 0.26f, "tex_wood_mahogany.png", 2f);
            MakeMat("OceanTeal", Palette.OceanTeal, 0.12f, 0.68f);
            MakeMat("CourtroomMahog", Palette.CourtroomMahog, 0f, 0.38f, "tex_wood_mahogany.png", 2f);
            MakeMat("CathedralViolet", Palette.CathedralViolet, 0.08f, 0.45f);
            MakeMat("ParallelCyan", Palette.ParallelCyan, 0.35f, 0.78f, null, 1f, Palette.ParallelCyan * 0.45f);
            MakeMat("HoloCyan", Palette.HoloCyan, 0.3f, 0.72f);
            MakeMat("SilverChrome", Palette.SilverChrome, 0.90f, 0.84f);
            MakeMat("GoldAccent", Palette.GoldAccent, 0.85f, 0.75f);

            // Stages 41-70 Distinct Room Themes
            Color[] themeColors =
            {
                Palette.MuseumSandstone, Palette.VelvetCurtain, Palette.Hex("#5E462C"), Palette.GreenhouseMoss, Palette.PostOfficeTan,
                Palette.Hex("#5E2936"), Palette.Hex("#283948"), Palette.Hex("#734E2E"), Palette.Hex("#363D49"), Palette.VaultSteel,
                Palette.Hex("#8B6F4B"), Palette.Hex("#2B485A"), Palette.Hex("#3F352E"), Palette.OceanTeal, Palette.Hex("#2F3340"),
                Palette.Hex("#3E4A5C"), Palette.Hex("#6B2D48"), Palette.Hex("#3A251E"), Palette.Hex("#4B4134"), Palette.Hex("#2D353C"),
                Palette.Hex("#4A2932"), Palette.CinemaSepia, Palette.Hex("#2E4A3F"), Palette.Hex("#1E4658"), Palette.CourtroomMahog,
                Palette.Hex("#1E2D3D"), Palette.CathedralViolet, Palette.Hex("#523C2C"), Palette.Hex("#2B3442"), Palette.Hex("#3C281E")
            };
            for (int st = 41; st <= 70; st++)
            {
                Color c = themeColors[st - 41];
                string floorTex = (st % 2 == 0) ? "tex_slate_floor.png" : "tex_wood_mahogany.png";
                string wallTex = (st % 3 == 0) ? "tex_wall_slate_teal.png" : "tex_plaster_cream.png";
                MakeMat($"Stage{st}_Floor", Color.Lerp(c, Color.black, 0.28f), 0.08f, 0.44f, floorTex, 4f);
                MakeMat($"Stage{st}_Wall", Color.Lerp(c, Palette.IvoryText, 0.16f), 0.04f, 0.24f, wallTex, 3f);
                MakeMat($"Stage{st}_Ceiling", Color.Lerp(c, Color.black, 0.45f), 0.04f, 0.18f);
                MakeMat($"Stage{st}_Trim", Color.Lerp(c, Palette.BrassAccent, 0.45f), 0.42f, 0.56f);
            }

            // Stages 71-100 Distinct Material & Color Themes
            MakeMat("VelvetCurtain", Palette.VelvetCurtain, 0.05f, 0.30f);
            MakeMat("BookPurple", Palette.BookPurple, 0f, 0.32f);
            Color[] theme71To100 =
            {
                Palette.DetectiveAmber, Palette.RangeSteel, Palette.LabEmerald, Palette.TempleGold, Palette.PirateRum,
                Palette.MagicianPlum, Palette.RailwayRust, Palette.MuseumSandstone, Palette.SubmarineNavy, Palette.VaultSteel,
                Palette.Hex("#39274D"), Palette.RangeSteel, Palette.PharaohSand, Palette.Hex("#472C22"), Palette.LabEmerald,
                Palette.Hex("#3A352E"), Palette.CrystalMagenta, Palette.SubmarineNavy, Palette.CathedralViolet, Palette.RangeSteel,
                Palette.CastleCrimson, Palette.CyberNeon, Palette.Hex("#1E3C45"), Palette.PharaohSand, Palette.Hex("#253D4D"),
                Palette.VaultSteel, Palette.Hex("#2B382D"), Palette.Hex("#2C5546"), Palette.CyberNeon, Palette.OriginObsidian
            };
            for (int st = 71; st <= 100; st++)
            {
                Color c = theme71To100[st - 71];
                string floorTex = (st % 2 == 0) ? "tex_slate_floor.png" : "tex_wood_mahogany.png";
                string wallTex = (st % 3 == 0) ? "tex_wall_slate_teal.png" : "tex_plaster_cream.png";
                MakeMat($"Stage{st}_Floor", Color.Lerp(c, Color.black, 0.30f), 0.10f, 0.48f, floorTex, 4f);
                MakeMat($"Stage{st}_Wall", Color.Lerp(c, Palette.IvoryText, 0.18f), 0.04f, 0.28f, wallTex, 3f);
                MakeMat($"Stage{st}_Ceiling", Color.Lerp(c, Color.black, 0.48f), 0.05f, 0.20f);
                MakeMat($"Stage{st}_Trim", Color.Lerp(c, Palette.BrassAccent, 0.50f), 0.46f, 0.60f);
            }

            // Stage 7-20 special props
            MakeMat("BookRed", Palette.BookRed, 0f, 0.32f);
            MakeMat("BookBlue", Palette.BookBlue, 0f, 0.32f);
            MakeMat("BookGreen", Palette.BookGreen, 0f, 0.32f);
            MakeMat("BookYellow", Palette.BookYellow, 0f, 0.32f);
            MakeMat("BookPurple", Palette.BookPurple, 0f, 0.32f);
            MakeMat("MirrorGlass", Palette.Hex("#BBD4E8"), 0.92f, 0.96f, null, 1f, new Color(0.08f, 0.11f, 0.14f));
            MakeMat("FlameGlow", Palette.FlameOrange, 0f, 0.2f, null, 1f, new Color(1.6f, 0.85f, 0.25f));
            MakeMat("WireGreen", Palette.WireGreen, 0.1f, 0.45f);
            MakeMat("WireRed", Palette.WireRed, 0.1f, 0.45f);
            MakeMat("WireBlue", Palette.WireBlue, 0.1f, 0.45f);
            MakeMat("LedIndicator", Palette.CrimsonAlert, 0.1f, 0.75f);

            Material waterMat = MakeMat("WaterBlue", Palette.WaterBlue, 0.08f, 0.90f, null, 1f, new Color(0.05f, 0.18f, 0.28f));
            waterMat.SetFloat("_Surface", 1f);
            waterMat.SetFloat("_Blend", 0f);
            waterMat.SetOverrideTag("RenderType", "Transparent");
            waterMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            waterMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            waterMat.SetInt("_ZWrite", 0);
            waterMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            waterMat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            EditorUtility.SetDirty(waterMat);

            Material iceMat = MakeMat("IceCrystal", Palette.IceCrystal, 0.05f, 0.92f, null, 1f, new Color(0.08f, 0.18f, 0.26f));
            iceMat.SetFloat("_Surface", 1f);
            iceMat.SetFloat("_Blend", 0f);
            iceMat.SetOverrideTag("RenderType", "Transparent");
            iceMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            iceMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            iceMat.SetInt("_ZWrite", 0);
            iceMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            iceMat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            EditorUtility.SetDirty(iceMat);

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
                "Stage 3 Cleared! Stage 4 is now unlocked.");

            CreateCfg("Stage4Config", 4, "Stage 4 - The Vase Chamber", "Stage4_Room", PuzzleType.SingleKey,
                new[] { "key_stage4_vase" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Top Keyhole", requiredKeyId = "key_stage4_vase" } },
                "",
                "Search the chamber, check the flower vase on the table, and unlock the locker.",
                "Approach the flower vase on the wooden table and interact to move it.",
                "Stage 4 Cleared! Stage 5 is now unlocked.");

            CreateCfg("Stage5Config", 5, "Stage 5 - Clock Secret Room", "Stage5_Room", PuzzleType.Password,
                new string[0], new KeyholeRequirement[0],
                "0835",
                "Inspect the antique wall clock and enter the 4-digit time code on the locker.",
                "Look closely at the wall clock hands and face — convert the time into 4 digits.",
                "Stage 5 Cleared! Stage 6 is now unlocked.");

            CreateCfg("Stage6Config", 6, "Stage 6 - Turn The Fan Room", "Stage6_Room", PuzzleType.SingleKey,
                new[] { "key_stage6_fan" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Top Keyhole", requiredKeyId = "key_stage6_fan" } },
                "",
                "Find a way to turn ON the ceiling fan, collect the dropped key, and unlock the locker.",
                "Locate the wall-mounted fan switch and turn the ceiling fan ON.",
                "Stage 6 Cleared! Stage 7 is now unlocked.");

            CreateCfg("Stage7Config", 7, "Stage 7 - Book Order Library", "Stage7_Room", PuzzleType.Password,
                new string[0], new KeyholeRequirement[0],
                "9247",
                "Inspect the colorful numbered books and clue paper on the table to unlock the keypad.",
                "Check all 4 numbered books on the bookshelf and read the order clue on the table.",
                "Stage 7 Cleared! Stage 8 is now unlocked.");

            CreateCfg("Stage8Config", 8, "Stage 8 - Mirror Password Room", "Stage8_Room", PuzzleType.Password,
                new string[0], new KeyholeRequirement[0],
                "5831",
                "Inspect the wall mirror carefully and enter the true 4-digit reflection code.",
                "Read the mirror clue in reverse order!",
                "Stage 8 Cleared! Stage 9 is now unlocked.");

            CreateCfg("Stage9Config", 9, "Stage 9 - Wire Connection Lab", "Stage9_Room", PuzzleType.Password,
                new string[0], new KeyholeRequirement[0],
                "2468",
                "Connect the colored wires in order (Green, Red, Blue) to power the keypad, then unlock.",
                "Connect Green → Red → Blue on the workbench to power the locker and reveal the clue.",
                "Stage 9 Cleared! Stage 10 is now unlocked.");

            CreateCfg("Stage10Config", 10, "Stage 10 - Frozen Key Finale", "Stage10_Room", PuzzleType.SingleKey,
                new[] { "key_stage10_final" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Final Keyhole", requiredKeyId = "key_stage10_final" } },
                "",
                "Find the matchbox, light the candle, melt the ice block, and unlock the locker.",
                "Collect the Matchbox, light & carry the Candle close to the Ice Block to free the Golden Key.",
                "Stage 10 Cleared! Stage 11 is now unlocked.");

            CreateCfg("Stage11Config", 11, "Stage 11 - Secret Bookshelf", "Stage11_Room", PuzzleType.SingleKey,
                new[] { "key_stage11_compartment" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = "key_stage11_compartment" } },
                "", "", "Arrange the 5 colored books in the clue order to slide open the secret compartment.",
                "Stage 11 Cleared! Stage 12 is now unlocked.");

            CreateCfg("Stage12Config", 12, "Stage 12 - Shadow & Light", "Stage12_Room", PuzzleType.Password,
                new string[0], new KeyholeRequirement[0],
                "4826", "", "Collect & switch ON the flashlight, then align the 3 objects to reveal the code.",
                "Stage 12 Cleared! Stage 13 is now unlocked.");

            CreateCfg("Stage13Config", 13, "Stage 13 - Water Pipe Utility", "Stage13_Room", PuzzleType.SingleKey,
                new[] { "key_stage13_water" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = "key_stage13_water" } },
                "", "", "Open all water valves to fill the transparent tank and free the Golden Key.",
                "Stage 13 Cleared! Stage 14 is now unlocked.");

            CreateCfg("Stage14Config", 14, "Stage 14 - Laser Mirror Lab", "Stage14_Room", PuzzleType.SingleKey,
                new string[0], new KeyholeRequirement[0],
                "", "", "Activate the laser source and rotate Mirrors 1-4 to strike the receiver.",
                "Stage 14 Cleared! Stage 15 is now unlocked.");

            CreateCfg("Stage15Config", 15, "Stage 15 - Chess Puzzle Room", "Stage15_Room", PuzzleType.SingleKey,
                new[] { "key_stage15_chess" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = "key_stage15_chess" } },
                "", "", "Move the Knight, Rook, and Bishop to the clue squares on the chessboard.",
                "Stage 15 Cleared! Stage 16 is now unlocked.");

            CreateCfg("Stage16Config", 16, "Stage 16 - Music Sequence Room", "Stage16_Room", PuzzleType.SingleKey,
                new[] { "key_stage16_music" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = "key_stage16_music" } },
                "", "", "Play the C -> E -> G -> C melody on the grand piano.",
                "Stage 16 Cleared! Stage 17 is now unlocked.");

            CreateCfg("Stage17Config", 17, "Stage 17 - Weight Balance Room", "Stage17_Room", PuzzleType.SingleKey,
                new[] { "key_stage17_balance" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = "key_stage17_balance" } },
                "", "", "Balance both sides at 7 kg using the weighted objects.",
                "Stage 17 Cleared! Stage 18 is now unlocked.");

            CreateCfg("Stage18Config", 18, "Stage 18 - Magnetic Maze", "Stage18_Room", PuzzleType.SingleKey,
                new[] { "key_stage18_maze" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = "key_stage18_maze" } },
                "", "", "Drive the steel ball through the glass magnetic maze to the finish goal.",
                "Stage 18 Cleared! Stage 19 is now unlocked.");

            CreateCfg("Stage19Config", 19, "Stage 19 - Ancient Symbol Temple", "Stage19_Room", PuzzleType.SingleKey,
                new string[0], new KeyholeRequirement[0],
                "", "", "Rotate the 3 stone wheels to Moon, Sun, Eye to open the secret stone door.",
                "Stage 19 Cleared! Stage 20 is now unlocked.");

            CreateCfg("Stage20Config", 20, "Stage 20 - Security Room Finale", "Stage20_Room", PuzzleType.Password,
                new string[0], new KeyholeRequirement[0],
                "4729", "", "Inspect all 4 CCTV camera feeds, enter the security code, and open the Final Locker!",
                "Stage 20 Cleared! Stage 21 is now unlocked.");

            CreateCfg("Stage21Config", 21, "Stage 21 - Moving Floor Trap", "Stage21_Room", PuzzleType.SingleKey,
                new[] { "key_stage21_trap" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = "key_stage21_trap" } },
                "", "", "Examine the wall symbol sequence and step across safe tiles in order.", "Stage 21 Cleared! Stage 22 is now unlocked.");

            CreateCfg("Stage22Config", 22, "Stage 22 - Time Bomb Puzzle", "Stage22_Room", PuzzleType.SingleKey,
                new[] { "key_stage22_bomb" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = "key_stage22_bomb" } },
                "", "", "Cut the 4 defusal wires in the document order before the countdown expires.", "Stage 22 Cleared! Stage 23 is now unlocked.");

            CreateCfg("Stage23Config", 23, "Stage 23 - Invisible Ink Mystery", "Stage23_Room", PuzzleType.Password,
                new string[0], new KeyholeRequirement[0],
                "7391", "", "Collect the UV Flashlight, uncover invisible cipher digits, and open the locker.", "Stage 23 Cleared! Stage 24 is now unlocked.");

            CreateCfg("Stage24Config", 24, "Stage 24 - Rotating Room", "Stage24_Room", PuzzleType.SingleKey,
                new[] { "key_stage24_rot" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = "key_stage24_rot" } },
                "", "", "Rotate the room through the clue sequence (90, 180, 270, 180) to guide the ball.", "Stage 24 Cleared! Stage 25 is now unlocked.");

            CreateCfg("Stage25Config", 25, "Stage 25 - Mirror Clone Mystery", "Stage25_Room", PuzzleType.SingleKey,
                new[] { Stage25MirrorCloneController.KeyId },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = Stage25MirrorCloneController.KeyId } },
                "", "", "Align the true reflection mirrors, open the secret door, and collect the key.", "Stage 25 Cleared! Stage 26 is now unlocked.");

            CreateCfg("Stage26Config", 26, "Stage 26 - Sound Detective", "Stage26_Room", PuzzleType.SingleKey,
                new[] { "key_stage26_sound" },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = "key_stage26_sound" } },
                "", "", "Listen to the recording and repeat the two speaker sequences.", "Stage 26 Cleared! Stage 27 is now unlocked.");

            CreateCfg("Stage27Config", 27, "Stage 27 - Shadow Man", "Stage27_Room", PuzzleType.SingleKey,
                new string[0], new KeyholeRequirement[0],
                "", "", "Evade the Shadow Creature using hiding spots and activate all 3 emergency breakers.", "Stage 27 Cleared! Stage 28 is now unlocked.");

            CreateCfg("Stage28Config", 28, "Stage 28 - Chemical Lab", "Stage28_Room", PuzzleType.SingleKey,
                new[] { Stage28ChemicalLabController.KeyId },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = Stage28ChemicalLabController.KeyId } },
                "", "", "Pour Sulfur, Cobalt, Emerald, and Violet into the mixing beaker.", "Stage 28 Cleared! Stage 29 is now unlocked.");

            CreateCfg("Stage29Config", 29, "Stage 29 - Train Escape", "Stage29_Room", PuzzleType.SingleKey,
                new string[0], new KeyholeRequirement[0],
                "", "", "Unlock the suitcase with clue 529, activate the train brake, and open the exit locker.", "Stage 29 Cleared! Stage 30 is now unlocked.");

            CreateCfg("Stage30Config", 30, "Stage 30 - Ancient Guardian", "Stage30_Room", PuzzleType.SingleKey,
                new string[0], new KeyholeRequirement[0],
                "", "", "Collect the 4 elemental symbols and complete the Guardian's rune sequence.", "Stage 30 Cleared! Stage 31 is now unlocked.");

            CreateCfg("Stage31Config", 31, "Stage 31 - Time Loop Room", "Stage31_Room", PuzzleType.Password,
                new string[0], new KeyholeRequirement[0],
                Stage31TimeLoopController.FinalPassword, "", "Discover clues across all 3 Time Loop phases to form the 4-digit code.", "Stage 31 Cleared! Stage 32 is now unlocked.");

            CreateCfg("Stage32Config", 32, "Stage 32 - Laser Security Maze", "Stage32_Room", PuzzleType.SingleKey,
                new[] { Stage32LaserCorridorController.KeycardId },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Keycard Reader", requiredKeyId = Stage32LaserCorridorController.KeycardId } },
                "", "", "Toggle the corridor switches to bypass the laser banks and claim the Security Keycard.", "Stage 32 Cleared! Stage 33 is now unlocked.");

            CreateCfg("Stage33Config", 33, "Stage 33 - Magnetic Crane", "Stage33_Room", PuzzleType.SingleKey,
                new[] { Stage33CraneController.KeyId },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = Stage33CraneController.KeyId } },
                "", "", "Operate the magnetic crane to stack all 3 crates onto the target platform.", "Stage 33 Cleared! Stage 34 is now unlocked.");

            CreateCfg("Stage34Config", 34, "Stage 34 - Prison Escape", "Stage34_Room", PuzzleType.SingleKey,
                new[] { Stage34PrisonController.SecurityKeyId },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = Stage34PrisonController.SecurityKeyId } },
                "", "", "Pry the loose cell panel with the spoon, evade the patrolling guard, and unlock the locker.", "Stage 34 Cleared! Stage 35 is now unlocked.");

            CreateCfg("Stage35Config", 35, "Stage 35 - Underwater Mystery", "Stage35_Room", PuzzleType.SingleKey,
                new[] { Stage35UnderwaterController.KeyId },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = Stage35UnderwaterController.KeyId } },
                "", "", "Manage your oxygen and configure valves B -> D -> A -> C to free the key.", "Stage 35 Cleared! Stage 36 is now unlocked.");

            CreateCfg("Stage36Config", 36, "Stage 36 - Hologram Puzzle", "Stage36_Room", PuzzleType.Password,
                new string[0], new KeyholeRequirement[0],
                Stage36HologramController.SecurityCode, "", "Align the 3 holographic shards to reveal the hidden code.", "Stage 36 Cleared! Stage 37 is now unlocked.");

            CreateCfg("Stage37Config", 37, "Stage 37 - Detective Crime Scene", "Stage37_Room", PuzzleType.SingleKey,
                new[] { Stage37CrimeBoardController.KeyId },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = Stage37CrimeBoardController.KeyId } },
                "", "", "Connect the true Suspect, Location, and Time on the Evidence Board to open the safe.", "Stage 37 Cleared! Stage 38 is now unlocked.");

            CreateCfg("Stage38Config", 38, "Stage 38 - Gravity Switch Room", "Stage38_Room", PuzzleType.SingleKey,
                new[] { Stage38GravityController.KeyId },
                new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Locker Keyhole", requiredKeyId = Stage38GravityController.KeyId } },
                "", "", "Shift gravity in sequence (Left -> Ceiling -> Right -> Floor) to retrieve the key.", "Stage 38 Cleared! Stage 39 is now unlocked.");

            CreateCfg("Stage39Config", 39, "Stage 39 - Multi-Room Mystery", "Stage39_Room", PuzzleType.SingleKey,
                new string[0], new KeyholeRequirement[0],
                "", "", "Solve Room 1 Symbols, Room 2 Laser Mirrors, and Room 3 Security Code in sequence.", "Stage 39 Cleared! Final Stage 40 is now unlocked.");

            CreateCfg("Stage40Config", 40, "Stage 40 - Ultimate Mystery Mansion", "Stage40_Room", PuzzleType.SingleKey,
                new string[0], new KeyholeRequirement[0],
                "", "", "Obtain all 4 Mansion Artifacts across the 4 wings and unlock the Grand Vault Locker.", "Stage 40 Cleared! Stage 41 is now unlocked.");

            (string title, PuzzleType pt, string keyId, string pwd, string hint, string win)[] cfg41To70 =
            {
                ("Stage 41 - The Forgotten Museum", PuzzleType.SingleKey, "key_stage41_museum", "", "Order 5 artifacts chronologically.", "Stage 41 Cleared! Stage 42 is now unlocked."),
                ("Stage 42 - The Puppet Master", PuzzleType.SingleKey, "key_stage42_puppet", "", "Pull the 3 puppet levers to match target poses.", "Stage 42 Cleared! Stage 43 is now unlocked."),
                ("Stage 43 - Clockmaker's Workshop", PuzzleType.SingleKey, "", "", "Install missing gears and synchronize directions.", "Stage 43 Cleared! Stage 44 is now unlocked."),
                ("Stage 44 - Secret Greenhouse", PuzzleType.SingleKey, "key_stage44_green", "", "Grow the mysterious plant step by step to unearth the key.", "Stage 44 Cleared! Stage 45 is now unlocked."),
                ("Stage 45 - Postman's Secret", PuzzleType.Password, "", "7359", "Deliver each letter to its rightful mailbox to decode 7359.", "Stage 45 Cleared! Stage 46 is now unlocked."),
                ("Stage 46 - The Tailor's Secret", PuzzleType.Password, "", "6294", "Stitch the pattern order to reveal code 6294.", "Stage 46 Cleared! Stage 47 is now unlocked."),
                ("Stage 47 - Lost Transmission", PuzzleType.Password, "", "5173", "Tune frequencies 88.5, 102.3, and 144.0 to decode 5173.", "Stage 47 Cleared! Stage 48 is now unlocked."),
                ("Stage 48 - Broken Toy Factory", PuzzleType.SingleKey, "key_stage48_toy", "", "Assemble the 3 toy parts and run the conveyor.", "Stage 48 Cleared! Stage 49 is now unlocked."),
                ("Stage 49 - The Fake Masterpiece", PuzzleType.Password, "", "4920", "Identify the authentic painting to uncover the wall safe.", "Stage 49 Cleared! Stage 50 is now unlocked."),
                ("Stage 50 - Impossible Bank Vault", PuzzleType.Password, "", "7384", "Disable both auxiliary security locks, then unlock the vault.", "Stage 50 Cleared! Stage 51 is now unlocked."),
                ("Stage 51 - The Buried Temple", PuzzleType.SingleKey, "key_stage51_temple", "", "Brush sand mounds, reconstruct map fragments, and dig.", "Stage 51 Cleared! Stage 52 is now unlocked."),
                ("Stage 52 - The Frozen Secret", PuzzleType.SingleKey, "key_stage52_ice", "", "Set heater temperature and water channel to melt the key block.", "Stage 52 Cleared! Stage 53 is now unlocked."),
                ("Stage 53 - Chessmaster's Room", PuzzleType.SingleKey, "key_stage53_chess", "", "Deliver checkmate in 2 moves under the move cap.", "Stage 53 Cleared! Stage 54 is now unlocked."),
                ("Stage 54 - The Aquarium Keeper", PuzzleType.SingleKey, "key_stage54_aqua", "", "Feed all fish their diet and align tank valves.", "Stage 54 Cleared! Stage 55 is now unlocked."),
                ("Stage 55 - The Endless Elevator", PuzzleType.SingleKey, "key_stage55_elev", "", "Visit deduced floors to unlock Secret Floor B9.", "Stage 55 Cleared! Stage 56 is now unlocked."),
                ("Stage 56 - The Last Lighthouse", PuzzleType.SingleKey, "", "", "Install lens & filter and sweep beam to all 3 coastal markers.", "Stage 56 Cleared! Stage 57 is now unlocked."),
                ("Stage 57 - Carnival of Lies", PuzzleType.SingleKey, "key_stage57_carnival", "", "Deduce the truthful statement vs liar to find the key booth.", "Stage 57 Cleared! Stage 58 is now unlocked."),
                ("Stage 58 - Blacksmith's Trial", PuzzleType.SingleKey, "key_stage58_forged", "", "Load ore + mold, heat furnace HIGH, hammer 3x, and quench.", "Stage 58 Cleared! Stage 59 is now unlocked."),
                ("Stage 59 - Language of Secrets", PuzzleType.Password, "", "8436", "Decode the 3 inscriptions into passphrase order.", "Stage 59 Cleared! Stage 60 is now unlocked."),
                ("Stage 60 - The Factory Shutdown", PuzzleType.SingleKey, "", "", "Route crate onto plate and shut down breakers in sequence.", "Stage 60 Cleared! Stage 61 is now unlocked."),
                ("Stage 61 - The Living Portraits", PuzzleType.SingleKey, "key_stage61_portrait", "", "Match all 5 props to portraits to reveal behind Portrait #3.", "Stage 61 Cleared! Stage 62 is now unlocked."),
                ("Stage 62 - The Silent Cinema", PuzzleType.Password, "", "8147", "Collect 4 reels, order Acts I-IV, and project the hidden code.", "Stage 62 Cleared! Stage 63 is now unlocked."),
                ("Stage 63 - Alchemist's Balance", PuzzleType.SingleKey, "key_stage63_alch", "", "Balance all 3 alchemy scales to synthesize the key.", "Stage 63 Cleared! Stage 64 is now unlocked."),
                ("Stage 64 - Mechanical Ocean", PuzzleType.SingleKey, "key_stage64_mech", "", "Adjust pipe valves to flood chambers A/B/C and float the key.", "Stage 64 Cleared! Stage 65 is now unlocked."),
                ("Stage 65 - The Final Verdict", PuzzleType.SingleKey, "key_stage65_verdict", "", "Link the contradiction & evidence to accuse the culprit.", "Stage 65 Cleared! Stage 66 is now unlocked."),
                ("Stage 66 - The Parallel Room", PuzzleType.Password, "", "4692", "Switch between Reality A & B to unlock bridge & combine digits.", "Stage 66 Cleared! Stage 67 is now unlocked."),
                ("Stage 67 - Cathedral of Codes", PuzzleType.SingleKey, "key_stage67_cathedral", "", "Set solar angle & align prisms onto the 3 floor symbols.", "Stage 67 Cleared! Stage 68 is now unlocked."),
                ("Stage 68 - Collector's Secret", PuzzleType.SingleKey, "", "", "Chain all 4 mansion artifacts across the 4 room alcoves.", "Stage 68 Cleared! Stage 69 is now unlocked."),
                ("Stage 69 - The Master Locksmith", PuzzleType.SingleKey, "key_stage69_master", "", "Unlock Mechanical, Symbol, Sequence, and Key locks in order.", "Stage 69 Cleared! Final Stage 70 is now unlocked."),
                ("Stage 70 - The Origin of Mystery", PuzzleType.SingleKey, "", "", "Conquer all 4 chambers, claim the 4 Artifacts, and open the Legendary Vault!", "Stage 70 Cleared! Stage 71 is now unlocked.")
            };
            for (int idx = 0; idx < cfg41To70.Length; idx++)
            {
                int sNum = 41 + idx;
                var info = cfg41To70[idx];
                string[] reqKeys = string.IsNullOrEmpty(info.keyId) ? new string[0] : new[] { info.keyId };
                KeyholeRequirement[] reqHoles = string.IsNullOrEmpty(info.keyId)
                    ? new KeyholeRequirement[0]
                    : new[] { new KeyholeRequirement { keyholeId = "top_keyhole", slotLabel = "Vault Keyhole", requiredKeyId = info.keyId } };
                CreateCfg($"Stage{sNum}Config", sNum, info.title, $"Stage{sNum}_Room", info.pt, reqKeys, reqHoles, info.pwd, "", info.hint, info.win);
            }

            (string title, int keyCount, string pwd, string hint, string win)[] cfg71To100 =
            {
                ("Stage 71 - The Detective's Room", 2, "", "Inspect the suspicious photo with the loupe and trace all 4 case clues.", "Stage 71 Cleared! Stage 72 is now unlocked."),
                ("Stage 72 - The Secret Shooting Room", 2, "", "Hit the target order on the control panel and search storage crates.", "Stage 72 Cleared! Stage 73 is now unlocked."),
                ("Stage 73 - The Mad Scientist", 2, "", "Solve the 4 blackboard equations and mix the 3 chemicals in order.", "Stage 73 Cleared! Stage 74 is now unlocked."),
                ("Stage 74 - The Temple Trap", 2, "", "Step on the 12 floor tiles in sequence and align the statue shadow.", "Stage 74 Cleared! Stage 75 is now unlocked."),
                ("Stage 75 - The Pirate's Treasure", 2, "", "Assemble the torn treasure map and fire the cannon at 3 targets.", "Stage 75 Cleared! Stage 76 is now unlocked."),
                ("Stage 76 - The Magician's Room", 2, "", "Memorize the 5 playing cards and track the key across 3 magic boxes.", "Stage 76 Cleared! Stage 77 is now unlocked."),
                ("Stage 77 - The Last Railway", 2, "", "Configure railway signal switches and solve the train number pattern.", "Stage 77 Cleared! Stage 78 is now unlocked."),
                ("Stage 78 - The Museum Heist", 2, "", "Bounce the laser into the glass sensor and certify the original painting.", "Stage 78 Cleared! Stage 79 is now unlocked."),
                ("Stage 79 - The Submarine Escape", 2, "", "Connect the submarine water pipes and compute oxygen + time code.", "Stage 79 Cleared! Stage 80 is now unlocked."),
                ("Stage 80 - The Double Vault", 2, "", "Combine Clock/Calendar/Calculator digits and guide the ball through the maze.", "Stage 80 Cleared! Stage 81 is now unlocked."),
                ("Stage 81 - Three Haunted Doors", 3, "", "Extinguish 5 candles in order, reverse the mirror door, and time the ghost shadow.", "Stage 81 Cleared! Stage 82 is now unlocked."),
                ("Stage 82 - The Target Master", 3, "", "Shoot the target symbol, math order, and align laser mirrors.", "Stage 82 Cleared! Stage 83 is now unlocked."),
                ("Stage 83 - Four Ancient Clues", 3, "8392", "Decode Scroll -> Book -> Statue for 3 keys, then enter final combo 8392.", "Stage 83 Cleared! Stage 84 is now unlocked."),
                ("Stage 84 - The Key Maker", 3, "", "Assemble metal shards, set furnace heat, and hammer the anvil in order.", "Stage 84 Cleared! Stage 85 is now unlocked."),
                ("Stage 85 - The Mathematics Lab", 3, "", "Solve the 3-step equation, number sequence, and mechanical scale balance.", "Stage 85 Cleared! Stage 86 is now unlocked."),
                ("Stage 86 - Mechanical Nightmare", 3, "", "Install missing gears, sort conveyor crates, and pull timed levers.", "Stage 86 Cleared! Stage 87 is now unlocked."),
                ("Stage 87 - The Crazy Carnival", 3, "", "Pop target balloon colors, land the 3 ring tosses, and stop the prize wheel.", "Stage 87 Cleared! Stage 88 is now unlocked."),
                ("Stage 88 - The Space Mission", 3, "", "Order the planets, zero-G dock the cores, and repair the circuit board.", "Stage 88 Cleared! Stage 89 is now unlocked."),
                ("Stage 89 - The Crystal Mystery", 3, "", "Tap crystal colors, reflect crystal beams, and replay the chime sequence.", "Stage 89 Cleared! Stage 90 is now unlocked."),
                ("Stage 90 - The Ultimate Prison", 3, "", "Spot CCTV blind spots, trace 4 clues, and cross the moving laser grid.", "Stage 90 Cleared! Stage 91 is now unlocked."),
                ("Stage 91 - King's Secret Castle", 4, "", "Solve chess mate, inspect paintings, slide stone blocks, and socket crown jewels.", "Stage 91 Cleared! Stage 92 is now unlocked."),
                ("Stage 92 - Cyber Security Vault", 3, "", "Decode 4 network clues, bridge the circuit board, and read CCTV code.", "Stage 92 Cleared! Stage 93 is now unlocked."),
                ("Stage 93 - Ghost Ship Mystery", 4, "", "Plot coordinates, turn ship helm, drain flooded engine pipes, and play sea notes.", "Stage 93 Cleared! Stage 94 is now unlocked."),
                ("Stage 94 - Pharaoh's Revenge", 3, "", "Sweep buried desert sand, decode hieroglyphs, and slide stone blocks.", "Stage 94 Cleared! Stage 95 is now unlocked."),
                ("Stage 95 - The Clone Experiment", 4, "", "Mirror shadow moves, activate clone switches, sync pods, and inspect storage.", "Stage 95 Cleared! Stage 96 is now unlocked."),
                ("Stage 96 - Four Master Locks", 4, "", "Solve math panel, shoot targets, search cabinets, and trace 4 linked clues.", "Stage 96 Cleared! Stage 97 is now unlocked."),
                ("Stage 97 - The Deadly Maze", 3, "", "Cross shifting maze walls, safe floor plates, and mirror route.", "Stage 97 Cleared! Stage 98 is now unlocked."),
                ("Stage 98 - Alchemist's Final Test", 4, "", "Balance scale, mix 4 elixirs, decode wall runes, and align 4 rotating rings.", "Stage 98 Cleared! Stage 99 is now unlocked."),
                ("Stage 99 - The AI Mastermind", 4, "", "Repeat AI numbers, shoot holo targets, wire grid, and solve 4 terminals.", "Stage 99 Cleared! Final Stage 100 is now unlocked."),
                ("Stage 100 - The Ultimate Escape", 4, "1947", "Claim all 4 Master Keys across the room, insert them, and unlock Master Code 1947!", "LEGENDARY ESCAPE! Congratulations! You have successfully completed all 100 stages.")
            };
            for (int idx = 0; idx < cfg71To100.Length; idx++)
            {
                int sNum = 71 + idx;
                var info = cfg71To100[idx];
                PuzzleType pt = info.keyCount switch { 2 => PuzzleType.TwoKeys, 3 => PuzzleType.ThreeKeys, _ => PuzzleType.FourKeys };
                var reqKeys = new string[info.keyCount];
                var reqHoles = new KeyholeRequirement[info.keyCount];
                for (int k = 0; k < info.keyCount; k++)
                {
                    reqKeys[k] = $"key_stage{sNum}_k{k + 1}";
                    reqHoles[k] = new KeyholeRequirement
                    {
                        keyholeId = $"hole_s{sNum}_{k + 1}",
                        slotLabel = $"Keyhole #{k + 1}",
                        requiredKeyId = reqKeys[k]
                    };
                }
                CreateCfg($"Stage{sNum}Config", sNum, info.title, $"Stage{sNum}_Room", pt, reqKeys, reqHoles, info.pwd, "", info.hint, info.win);
            }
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

        private static void AddHollowShelfCollider(GameObject shelf)
        {
            foreach (BoxCollider old in shelf.GetComponentsInChildren<BoxCollider>(true)) Object.DestroyImmediate(old);
            foreach (MeshRenderer mr in shelf.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (mr.GetComponent<MeshCollider>() == null) mr.gameObject.AddComponent<MeshCollider>();
            }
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

            // Warm interior fill point light (no shadow pass for smooth mobile FPS)
            GameObject fillGo = new GameObject("Room_CeilingLight");
            fillGo.transform.position = new Vector3(0f, 2.85f, 0f);
            Light fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = keyColor;
            fill.intensity = 4.5f;
            fill.range = 9.5f;
            fill.shadows = LightShadows.None;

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
            AudioClip victoryBgm = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/Music_Ethereal.ogg");
            AudioClip pickup = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/SFX_PositiveSound01.ogg");
            AudioClip unlock = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SourceFiles/SoundFX/SFX_AmbienceClose.ogg");
            audio.SetMusicClip(bgm, victoryBgm);
            audio.SetClipOverrides(pickup, unlock, null);

            root.AddComponent<GameManager>();
            root.AddComponent<CoinManager>();
            root.AddComponent<ClueManager>();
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
            Sprite trophySpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_trophy.png");
            Sprite badge70Spr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_badge_100.png");
            if (badge70Spr == null) badge70Spr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_badge_70.png");
            if (badge70Spr == null) badge70Spr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_badge_40.png");
            if (badge70Spr == null) badge70Spr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_badge_20.png");
            Sprite coinSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_coin.png");
            Sprite bulbSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_clue_bulb.png");
            Sprite joyBgSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_joystick_bg.png");
            Sprite joyKnobSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_joystick_knob.png");

            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("defaultKeyIcon").objectReferenceValue = keyGoldSpr;
            so.FindProperty("coinIconSprite").objectReferenceValue = coinSpr;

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
                var outline = img.gameObject.AddComponent<UnityEngine.UI.Outline>();
                outline.effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.55f);
                outline.effectDistance = new Vector2(2.5f, -2.5f);
                var colors = btn.colors;
                colors.highlightedColor = bgCol * 1.15f;
                colors.pressedColor = bgCol * 0.85f;
                btn.colors = colors;

                var labelTmp = MakeText("Label", img.transform, label, fontSize, txtCol, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                labelTmp.fontStyle = FontStyles.Bold;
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

            so.FindProperty("playButton").objectReferenceValue = MakeButton("PlayButton", menuCard.transform, "PLAY", Palette.BrassAccent, Palette.ObsidianBg, 34f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 64f), new Vector2(460f, 88f));
            so.FindProperty("mainSettingsButton").objectReferenceValue = MakeButton("SettingsButton", menuCard.transform, "SETTINGS", Palette.SlateSurface, Palette.IvoryText, 27f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -38f), new Vector2(460f, 76f));
            so.FindProperty("profileButton").objectReferenceValue = MakeButton("ProfileButton", menuCard.transform, "PROFILE", Palette.SlateSurface, Palette.IvoryText, 27f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -130f), new Vector2(460f, 76f));
            so.FindProperty("exitButton").objectReferenceValue = MakeButton("ExitButton", menuCard.transform, "EXIT", new Color(0.28f, 0.16f, 0.18f, 1f), Palette.IvoryText, 27f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -222f), new Vector2(460f, 76f));

            // 2. STAGE SELECT PANEL (Paginated 10 Stages per page: 2 rows x 5 columns across 4 pages)
            var stageSelect = MakePanel("StageSelectPanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            so.FindProperty("stageSelectPanel").objectReferenceValue = stageSelect.gameObject;
            var ssCard = MakePanel("StageSelectCard", stageSelect.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1740f, 920f), true);
            ssCard.gameObject.AddComponent<UnityEngine.UI.Outline>().effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.5f);
            var ssHeaderTxt = MakeText("Header", ssCard.transform, "STAGES 1 – 10", 42f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.22f, 0.87f), new Vector2(0.78f, 0.97f), Vector2.zero, Vector2.zero);
            ssHeaderTxt.fontStyle = FontStyles.Bold;
            so.FindProperty("stageSelectPageLabel").objectReferenceValue = ssHeaderTxt;
            so.FindProperty("stageSelectPage1Button").objectReferenceValue = MakeButton("Page1Btn", ssCard.transform, "<  PREV 10", Palette.SlateSurface, Palette.IvoryText, 24f,
                new Vector2(0.13f, 0.915f), new Vector2(0.13f, 0.915f), Vector2.zero, new Vector2(250f, 72f));
            so.FindProperty("stageSelectPage2Button").objectReferenceValue = MakeButton("Page2Btn", ssCard.transform, "NEXT 10  >", Palette.BrassAccent, Palette.ObsidianBg, 24f,
                new Vector2(0.87f, 0.915f), new Vector2(0.87f, 0.915f), Vector2.zero, new Vector2(250f, 72f));

            string[] stageNames =
            {
                "STAGE 1\nParlor Key", "STAGE 2\nPassword Vault", "STAGE 3\nTwin-Key Study",
                "STAGE 4\nVase Chamber", "STAGE 5\nClock Secret", "STAGE 6\nTurn The Fan",
                "STAGE 7\nBook Order", "STAGE 8\nMirror Code", "STAGE 9\nWire Lab",
                "STAGE 10\nFrozen Key", "STAGE 11\nSecret Shelf", "STAGE 12\nShadow Light",
                "STAGE 13\nWater Pipe", "STAGE 14\nLaser Mirror", "STAGE 15\nChess Room",
                "STAGE 16\nPiano Room", "STAGE 17\nBalance Scale", "STAGE 18\nMagnetic Maze",
                "STAGE 19\nSymbol Temple", "STAGE 20\nSecurity Finale",
                "STAGE 21\nFloor Trap", "STAGE 22\nTime Bomb", "STAGE 23\nInvisible Ink",
                "STAGE 24\nRotating Room", "STAGE 25\nMirror Clone", "STAGE 26\nSound Clue",
                "STAGE 27\nShadow Man", "STAGE 28\nChemical Lab", "STAGE 29\nTrain Escape",
                "STAGE 30\nGuardian", "STAGE 31\nTime Loop", "STAGE 32\nLaser Maze",
                "STAGE 33\nMagnet Crane", "STAGE 34\nPrison Escape", "STAGE 35\nUnderwater",
                "STAGE 36\nHologram", "STAGE 37\nCrime Scene", "STAGE 38\nGravity Switch",
                "STAGE 39\nMulti-Room", "STAGE 40\nMystery Mansion",
                "STAGE 41\nOld Museum", "STAGE 42\nPuppet Stage", "STAGE 43\nClockmaker", "STAGE 44\nGreenhouse", "STAGE 45\nPost Office",
                "STAGE 46\nTailor Room", "STAGE 47\nRadio Code", "STAGE 48\nToy Factory", "STAGE 49\nArt Gallery", "STAGE 50\nBank Vault",
                "STAGE 51\nBuried Temple", "STAGE 52\nFrozen Secret", "STAGE 53\nChessmaster", "STAGE 54\nAquarium", "STAGE 55\nElevator",
                "STAGE 56\nLighthouse", "STAGE 57\nCarnival", "STAGE 58\nBlacksmith", "STAGE 59\nRune Library", "STAGE 60\nFactory Stop",
                "STAGE 61\nPortraits", "STAGE 62\nSilent Cinema", "STAGE 63\nAlchemist", "STAGE 64\nMech Ocean", "STAGE 65\nFinal Verdict",
                "STAGE 66\nParallel Room", "STAGE 67\nCathedral", "STAGE 68\nCollector", "STAGE 69\nLocksmith", "STAGE 70\nOrigin Boss",
                "STAGE 71\nDetective", "STAGE 72\nShooting Range", "STAGE 73\nMad Scientist", "STAGE 74\nTemple Trap", "STAGE 75\nPirate Cabin",
                "STAGE 76\nMagician", "STAGE 77\nLast Railway", "STAGE 78\nMuseum Heist", "STAGE 79\nSubmarine", "STAGE 80\nDouble Vault",
                "STAGE 81\nHaunted Doors", "STAGE 82\nTarget Master", "STAGE 83\nAncient Clues", "STAGE 84\nKey Maker", "STAGE 85\nMath Lab",
                "STAGE 86\nMech Room", "STAGE 87\nCrazy Carnival", "STAGE 88\nSpace Mission", "STAGE 89\nCrystal Cave", "STAGE 90\nUltimate Prison",
                "STAGE 91\nKing's Castle", "STAGE 92\nCyber Vault", "STAGE 93\nGhost Ship", "STAGE 94\nPharaoh", "STAGE 95\nClone Lab",
                "STAGE 96\nFour Locks", "STAGE 97\nDeadly Maze", "STAGE 98\nAlchemist", "STAGE 99\nAI Mastermind", "STAGE 100\nUltimate Escape"
            };
            SerializedProperty stageBtnsProp = so.FindProperty("stageButtons");
            SerializedProperty stageLocksProp = so.FindProperty("stageLockOverlays");
            SerializedProperty stageBadgesProp = so.FindProperty("stageCompletedBadges");
            SerializedProperty stageStatusProp = so.FindProperty("stageStatusTexts");
            stageBtnsProp.arraySize = 100;
            stageLocksProp.arraySize = 100;
            stageBadgesProp.arraySize = 100;
            stageStatusProp.arraySize = 100;

            for (int i = 0; i < 100; i++)
            {
                int slotIdx = i % 10;
                int col = slotIdx % 5;
                int row = slotIdx / 5;
                float x = (col - 2f) * 332f;
                float y = 148f - row * 268f;
                var cardBtn = MakeButton($"Stage{i + 1}Button", ssCard.transform, "", Palette.SlateSurface, Palette.IvoryText, 24f,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(314f, 240f));
                stageBtnsProp.GetArrayElementAtIndex(i).objectReferenceValue = cardBtn;

                var titleTxt = MakeText("StageTitle", cardBtn.transform, stageNames[i], 24f, Palette.IvoryText, TextAlignmentOptions.Center,
                    new Vector2(0.05f, 0.45f), new Vector2(0.95f, 0.94f), Vector2.zero, Vector2.zero);
                titleTxt.fontStyle = FontStyles.Bold;
                var statusTxt = MakeText("Status", cardBtn.transform, "TAP TO PLAY", 17f, Palette.BrassHighlight, TextAlignmentOptions.Center,
                    new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.28f), Vector2.zero, Vector2.zero);
                stageStatusProp.GetArrayElementAtIndex(i).objectReferenceValue = statusTxt;

                var badge = MakePanel("CompletedBadge", cardBtn.transform, Palette.EmeraldSuccess, new Vector2(0.5f, 0.24f), new Vector2(0.5f, 0.24f), Vector2.zero, new Vector2(210f, 42f), false);
                var bTxt = MakeText("Txt", badge.transform, "COMPLETED", 16f, Palette.ObsidianBg, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                bTxt.fontStyle = FontStyles.Bold;
                stageBadgesProp.GetArrayElementAtIndex(i).objectReferenceValue = badge.gameObject;

                var lockOv = MakePanel("LockOverlay", cardBtn.transform, new Color(0.06f, 0.08f, 0.11f, 0.80f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false);
                var lockIconImg = MakePanel("LockIcon", lockOv.transform, Color.white, new Vector2(0.5f, 0.56f), new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(64f, 64f), false);
                lockIconImg.sprite = lockSpr;
                lockIconImg.preserveAspect = true;
                stageLocksProp.GetArrayElementAtIndex(i).objectReferenceValue = lockOv.gameObject;
                if (i >= 10) cardBtn.gameObject.SetActive(false);
            }
            so.FindProperty("stageSelectBackButton").objectReferenceValue = MakeButton("BackButton", ssCard.transform, "BACK", Palette.ObsidianBg, Palette.IvoryText, 27f,
                new Vector2(0.5f, 0.075f), new Vector2(0.5f, 0.075f), Vector2.zero, new Vector2(360f, 76f));

            // 3. IN-GAME HUD PANEL (Mobile SafeArea aware)
            var hud = MakePanel("HUDPanel", canvasGo.transform, Color.clear, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false);
            hud.gameObject.AddComponent<SafeAreaFitter>();
            so.FindProperty("hudPanel").objectReferenceValue = hud.gameObject;

            // Crosshair
            var crosshair = MakePanel("Crosshair", hud.transform, new Color(1f, 1f, 1f, 0.90f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(12f, 12f), false);

            // Top-Left Stage Badge (Stage number & name only — larger bold mobile typography)
            var topLeft = MakePanel("TopLeftStageCard", hud.transform, new Color(Palette.ObsidianBg.r, Palette.ObsidianBg.g, Palette.ObsidianBg.b, 0.88f),
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(328f, -56f), new Vector2(616f, 78f), false);
            var tlOut = topLeft.gameObject.AddComponent<UnityEngine.UI.Outline>();
            tlOut.effectColor = new Color(Palette.BrassAccent.r, Palette.BrassAccent.g, Palette.BrassAccent.b, 0.65f);
            tlOut.effectDistance = new Vector2(2f, -2f);
            var hdrTxt = MakeText("StageHeader", topLeft.transform, "STAGE 1", 30f, Palette.BrassAccent, TextAlignmentOptions.MidlineLeft,
                new Vector2(0.05f, 0.08f), new Vector2(0.96f, 0.92f), Vector2.zero, Vector2.zero);
            hdrTxt.fontStyle = FontStyles.Bold;
            so.FindProperty("stageHeaderText").objectReferenceValue = hdrTxt;
            so.FindProperty("objectiveText").objectReferenceValue = null;

            // Top-Right Utility Buttons + Clue Purchase Button (clear of enlarged Top-Right CoinCounterBadge)
            var clueBtn = MakeButton("ClueButton", hud.transform, "     CLUE - 100 COINS", Palette.CharcoalCard, Palette.BrassHighlight, 21f,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-446f, -56f), new Vector2(320f, 74f));
            var clueBtnIcon = MakePanel("BulbIcon", clueBtn.transform, Color.white,
                new Vector2(0.05f, 0.16f), new Vector2(0.18f, 0.84f), Vector2.zero, Vector2.zero, false);
            clueBtnIcon.sprite = bulbSpr;
            clueBtnIcon.preserveAspect = true;
            so.FindProperty("clueButton").objectReferenceValue = clueBtn;

            so.FindProperty("pauseButton").objectReferenceValue = MakeButton("PauseButton", hud.transform, "PAUSE", Palette.CharcoalCard, Palette.IvoryText, 21f,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-112f, -138f), new Vector2(176f, 64f));
            so.FindProperty("hudSettingsButton").objectReferenceValue = MakeButton("HudSettingsButton", hud.transform, "SETTINGS", Palette.CharcoalCard, Palette.IvoryText, 20f,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-304f, -138f), new Vector2(188f, 64f));
            so.FindProperty("hintButton").objectReferenceValue = null;

            // Bottom-Left Mobile Joystick
            var joyBgImg = MakePanel("MobileJoystick", hud.transform, Color.white, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(180f, 180f), new Vector2(244f, 244f), true);
            joyBgImg.sprite = joyBgSpr;
            var joyKnobImg = MakePanel("Knob", joyBgImg.transform, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(108f, 108f), false);
            joyKnobImg.sprite = joyKnobSpr;
            MobileJoystick joy = joyBgImg.gameObject.AddComponent<MobileJoystick>();
            joy.BindParts(joyBgImg.rectTransform, joyKnobImg.rectTransform, 70f);
            so.FindProperty("mobileJoystick").objectReferenceValue = joy;

            // Bottom-Center Inventory Toggle + Drawer
            var invToggle = MakeButton("InventoryToggleButton", hud.transform, "INVENTORY", Palette.CharcoalCard, Palette.BrassAccent, 22f,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 146f), new Vector2(256f, 58f));
            so.FindProperty("inventoryToggleButton").objectReferenceValue = invToggle;

            var invDrawer = MakePanel("InventoryDrawer", hud.transform, new Color(Palette.ObsidianBg.r, Palette.ObsidianBg.g, Palette.ObsidianBg.b, 0.85f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 64f), new Vector2(580f, 96f), true);
            HorizontalLayoutGroup hlg = invDrawer.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.padding = new RectOffset(14, 14, 8, 8);
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            so.FindProperty("inventoryDrawer").objectReferenceValue = invDrawer.gameObject;
            so.FindProperty("inventorySlotsRoot").objectReferenceValue = invDrawer.transform;

            // Bottom-Right Interact Button
            var interBtn = MakeButton("InteractButton", hud.transform, "INTERACT", Palette.BrassAccent, Palette.ObsidianBg, 26f,
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-196f, 152f), new Vector2(328f, 112f));
            so.FindProperty("interactButton").objectReferenceValue = interBtn;
            so.FindProperty("interactButtonLabel").objectReferenceValue = interBtn.GetComponentInChildren<TextMeshProUGUI>();

            // Toast Notification Banner (positioned safely below all top-center stage HUD cards)
            var toastBg = MakePanel("ToastBanner", hud.transform, new Color(Palette.CharcoalCard.r, Palette.CharcoalCard.g, Palette.CharcoalCard.b, 0.92f),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -228f), new Vector2(760f, 64f), false);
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

            so.FindProperty("completeMessageText").objectReferenceValue = MakeText("CompleteMsg", compCard.transform, "Stage unlocked!", 23f, Palette.IvoryText, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.39f), new Vector2(0.92f, 0.55f), Vector2.zero, Vector2.zero);
            so.FindProperty("completeCoinRewardText").objectReferenceValue = MakeText("CompleteCoins", compCard.transform, "+50 GOLD COINS REWARDED!", 21f, Palette.BrassHighlight, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.31f), new Vector2(0.92f, 0.40f), Vector2.zero, Vector2.zero);
            so.FindProperty("completeStatsText").objectReferenceValue = MakeText("CompleteStats", compCard.transform, "Clear Time: 00:00", 19f, Palette.PewterText, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.31f), Vector2.zero, Vector2.zero);

            var nextBtn = MakeButton("NextStageButton", compCard.transform, "NEXT STAGE", Palette.EmeraldSuccess, Palette.ObsidianBg, 26f,
                new Vector2(0.5f, 0.12f), new Vector2(0.5f, 0.12f), new Vector2(-196f, 0f), new Vector2(272f, 76f));
            so.FindProperty("nextStageButton").objectReferenceValue = nextBtn;
            so.FindProperty("nextStageButtonLabel").objectReferenceValue = nextBtn.GetComponentInChildren<TextMeshProUGUI>();
            so.FindProperty("replayStageButton").objectReferenceValue = MakeButton("ReplayButton", compCard.transform, "REPLAY", Palette.SlateSurface, Palette.IvoryText, 24f,
                new Vector2(0.5f, 0.12f), new Vector2(0.5f, 0.12f), new Vector2(68f, 0f), new Vector2(204f, 76f));
            so.FindProperty("completeMainMenuButton").objectReferenceValue = MakeButton("CompleteMenuButton", compCard.transform, "MENU", Palette.ObsidianBg, Palette.IvoryText, 24f,
                new Vector2(0.5f, 0.12f), new Vector2(0.5f, 0.12f), new Vector2(280f, 0f), new Vector2(176f, 76f));

            // 10. WIRE PUZZLE PANEL (Stage 9)
            var wirePanel = MakePanel("WirePuzzlePanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            so.FindProperty("wirePuzzlePanel").objectReferenceValue = wirePanel.gameObject;
            var wireCard = MakePanel("WireCard", wirePanel.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680f, 520f), true);
            MakeText("WireHeader", wireCard.transform, "ELECTRICAL WORKBENCH", 34f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.80f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);
            so.FindProperty("wireSequenceText").objectReferenceValue = MakeText("WireSeq", wireCard.transform, "Connected: None", 22f, Palette.IvoryText, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.65f), new Vector2(0.94f, 0.77f), Vector2.zero, Vector2.zero);
            so.FindProperty("wireStatusText").objectReferenceValue = MakeText("WireStatus", wireCard.transform, "Connect wires in order", 21f, Palette.PewterText, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.52f), new Vector2(0.94f, 0.63f), Vector2.zero, Vector2.zero);

            so.FindProperty("wireGreenButton").objectReferenceValue = MakeButton("WireGreenBtn", wireCard.transform, "GREEN WIRE", Palette.WireGreen, Palette.ObsidianBg, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-190f, -20f), new Vector2(175f, 88f));
            so.FindProperty("wireRedButton").objectReferenceValue = MakeButton("WireRedBtn", wireCard.transform, "RED WIRE", Palette.WireRed, Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(175f, 88f));
            so.FindProperty("wireBlueButton").objectReferenceValue = MakeButton("WireBlueBtn", wireCard.transform, "BLUE WIRE", Palette.WireBlue, Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(190f, -20f), new Vector2(175f, 88f));

            so.FindProperty("wireResetButton").objectReferenceValue = MakeButton("WireResetBtn", wireCard.transform, "RESET", Palette.SlateSurface, Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-120f, -165f), new Vector2(210f, 64f));
            so.FindProperty("wireCloseButton").objectReferenceValue = MakeButton("WireCloseBtn", wireCard.transform, "CLOSE", Palette.ObsidianBg, Palette.IvoryText, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(120f, -165f), new Vector2(210f, 64f));

            // 11. FINAL VICTORY PANEL (Stage 70)
            var victory = MakePanel("FinalVictoryPanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            so.FindProperty("finalVictoryPanel").objectReferenceValue = victory.gameObject;
            var confettiRoot = MakeRect("VictoryConfettiRoot", victory.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            so.FindProperty("victoryConfettiRoot").objectReferenceValue = confettiRoot;

            var vicCard = MakePanel("VictoryCard", victory.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1540f, 920f), true);
            MakeText("VicTitle", vicCard.transform, "LEGENDARY ESCAPE!", 46f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.88f), new Vector2(0.94f, 0.97f), Vector2.zero, Vector2.zero);
            MakeText("VicSubtitle", vicCard.transform, "Congratulations! You have successfully completed all 100 stages.", 24f, Palette.IvoryText, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.81f), new Vector2(0.94f, 0.88f), Vector2.zero, Vector2.zero);
            so.FindProperty("victoryCoinsText").objectReferenceValue = MakeText("VicCoins", vicCard.transform, "Total Gold Coins: 0", 20f, Palette.BrassHighlight, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.75f), new Vector2(0.94f, 0.81f), Vector2.zero, Vector2.zero);
            so.FindProperty("victoryStagesText").objectReferenceValue = MakeText("VicStages", vicCard.transform, "Stages Completed: 100 / 100   |   BADGE UNLOCKED: LEGENDARY ESCAPE BADGE", 18f, Palette.EmeraldSuccess, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.69f), new Vector2(0.94f, 0.75f), Vector2.zero, Vector2.zero);

            var trophyImg = MakePanel("FinalRewardTrophy", vicCard.transform, Palette.BrassAccent,
                new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.62f), new Vector2(-84f, 0f), new Vector2(76f, 76f), false);
            trophyImg.sprite = trophySpr;
            trophyImg.preserveAspect = true;

            var badge100Img = MakePanel("MasterBadge100", vicCard.transform, Color.white,
                new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.62f), new Vector2(84f, 0f), new Vector2(76f, 76f), false);
            badge100Img.sprite = badge70Spr;
            badge100Img.preserveAspect = true;
            MakeText("Badge100Num", badge100Img.transform, "100", 22f, Palette.ObsidianBg, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).fontStyle = FontStyles.Bold;

            SerializedProperty vicIconsProp = so.FindProperty("victoryStageIcons");
            vicIconsProp.arraySize = 100;
            for (int v = 0; v < 100; v++)
            {
                int col = v % 10;
                int row = v / 10;
                float x = (col - 4.5f) * 108f;
                float y = 26f - row * 38f;
                var stIcon = MakePanel($"StageIcon_{v + 1}", vicCard.transform, Palette.BrassAccent,
                    new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.50f), new Vector2(x, y), new Vector2(36f, 34f), false);
                stIcon.sprite = starSpr;
                stIcon.preserveAspect = true;
                MakeText("Num", stIcon.transform, (v + 1).ToString(), 12f, Palette.ObsidianBg, TextAlignmentOptions.Center,
                    Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).fontStyle = FontStyles.Bold;
                vicIconsProp.GetArrayElementAtIndex(v).objectReferenceValue = stIcon.rectTransform;
            }

            so.FindProperty("victoryReplayButton").objectReferenceValue = MakeButton("VictoryReplayBtn", vicCard.transform, "REPLAY GAME", Palette.EmeraldSuccess, Palette.ObsidianBg, 26f,
                new Vector2(0.5f, 0.08f), new Vector2(0.5f, 0.08f), new Vector2(-190f, 0f), new Vector2(300f, 74f));
            so.FindProperty("victoryMainMenuButton").objectReferenceValue = MakeButton("VictoryMenuBtn", vicCard.transform, "MAIN MENU", Palette.BrassAccent, Palette.ObsidianBg, 26f,
                new Vector2(0.5f, 0.08f), new Vector2(0.5f, 0.08f), new Vector2(190f, 0f), new Vector2(300f, 74f));

            // 12. CLUE PURCHASE CONFIRM & REVEAL POPUPS (All Stages)
            var clueConfirm = MakePanel("ClueConfirmPanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            var clueCard = MakePanel("ClueConfirmCard", clueConfirm.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620f, 470f), true);
            var confirmBulb = MakePanel("ClueIcon", clueCard.transform, Color.white, new Vector2(0.5f, 0.84f), new Vector2(0.5f, 0.84f), Vector2.zero, new Vector2(64f, 64f), false);
            confirmBulb.sprite = bulbSpr;
            confirmBulb.preserveAspect = true;
            MakeText("ClueTitle", clueCard.transform, "CLUE AVAILABLE", 34f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.66f), new Vector2(0.92f, 0.77f), Vector2.zero, Vector2.zero);
            var clueCostTxt = MakeText("ClueCostText", clueCard.transform, "Cost: 100 Coins", 24f, Palette.IvoryText, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.54f), new Vector2(0.92f, 0.64f), Vector2.zero, Vector2.zero);
            var clueBalTxt = MakeText("ClueBalanceText", clueCard.transform, "Your Balance: 0 Coins", 23f, Palette.BrassHighlight, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.43f), new Vector2(0.92f, 0.53f), Vector2.zero, Vector2.zero);
            var clueErrTxt = MakeText("ClueErrorText", clueCard.transform, "", 19f, Palette.CrimsonAlert, TextAlignmentOptions.Center,
                new Vector2(0.06f, 0.30f), new Vector2(0.94f, 0.42f), Vector2.zero, Vector2.zero);
            var buyClueBtn = MakeButton("BuyClueButton", clueCard.transform, "BUY CLUE - 100 COINS", Palette.BrassAccent, Palette.ObsidianBg, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -110f), new Vector2(390f, 64f));
            var cancelClueBtn = MakeButton("CancelClueButton", clueCard.transform, "CANCEL", Palette.SlateSurface, Palette.IvoryText, 21f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -184f), new Vector2(260f, 54f));

            var clueResult = MakePanel("ClueResultPanel", canvasGo.transform, Palette.ScrimOverlay, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            var resCard = MakePanel("ClueResultCard", clueResult.transform, Palette.CharcoalCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680f, 430f), true);
            var resBulb = MakePanel("ResultBulbIcon", resCard.transform, Color.white, new Vector2(0.5f, 0.82f), new Vector2(0.5f, 0.82f), Vector2.zero, new Vector2(68f, 68f), false);
            resBulb.sprite = bulbSpr;
            resBulb.preserveAspect = true;
            MakeText("ResultTitle", resCard.transform, "CLUE UNLOCKED", 32f, Palette.BrassAccent, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.62f), new Vector2(0.92f, 0.74f), Vector2.zero, Vector2.zero);
            var resBodyTxt = MakeText("ResultBody", resCard.transform, "Smart Clue...", 24f, Palette.IvoryText, TextAlignmentOptions.Center,
                new Vector2(0.08f, 0.28f), new Vector2(0.92f, 0.60f), Vector2.zero, Vector2.zero);
            var closeResBtn = MakeButton("CloseClueResultBtn", resCard.transform, "CLOSE", Palette.BrassAccent, Palette.ObsidianBg, 22f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -155f), new Vector2(240f, 58f));

            CluePurchaseUI cluePurchaseUi = canvasGo.AddComponent<CluePurchaseUI>();
            cluePurchaseUi.ConfigureUI(clueConfirm.gameObject, clueCostTxt, clueBalTxt, clueErrTxt, buyClueBtn, cancelClueBtn,
                clueResult.gameObject, resBodyTxt, closeResBtn);
            so.FindProperty("cluePurchaseUI").objectReferenceValue = cluePurchaseUi;

            // 13. COIN FLIGHT LAYER + PERSISTENT TOP-RIGHT GOLD COIN COUNTER (Visible across Menu, Stage Select & Gameplay)
            RectTransform flightLayer = MakeRect("CoinFlightLayer", canvasGo.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            so.FindProperty("coinFlightLayer").objectReferenceValue = flightLayer;

            var coinBorder = MakePanel("CoinCounterBadge", canvasGo.transform, Palette.BrassAccent,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-144f, -56f), new Vector2(248f, 74f), false);
            var coinBg = MakePanel("CoinInnerBg", coinBorder.transform, Palette.CharcoalCard,
                Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-6f, -6f), false);
            var coinIconImg = MakePanel("CoinIcon", coinBg.transform, Color.white,
                new Vector2(0.06f, 0.12f), new Vector2(0.32f, 0.88f), Vector2.zero, Vector2.zero, false);
            coinIconImg.sprite = coinSpr;
            coinIconImg.preserveAspect = true;
            var coinBalTxt = MakeText("CoinBalanceText", coinBg.transform, "0", 30f, Palette.BrassHighlight, TextAlignmentOptions.Right,
                new Vector2(0.32f, 0.08f), new Vector2(0.92f, 0.92f), Vector2.zero, Vector2.zero);
            coinBalTxt.fontStyle = FontStyles.Bold;

            CoinCounterUI coinCounterUi = coinBorder.gameObject.AddComponent<CoinCounterUI>();
            coinCounterUi.ConfigureCounter(coinBalTxt, coinBorder.rectTransform, coinIconImg.rectTransform);
            so.FindProperty("coinCounterUI").objectReferenceValue = coinCounterUi;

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
            AddBoxColliderToBounds(table, false, 0f);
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
            AttachLockerCoinReward(1, lockerCtrl, mats);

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
            AddBoxColliderToBounds(table, false, 0f);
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
            AttachLockerCoinReward(2, lockerCtrl, mats);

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

            // Bookshelf with Books (hollow MeshCollider so shelf items/keys remain directly raycastable!)
            GameObject shelf = SpawnModel("Bookshelf", new Vector3(-2.65f, 0f, 1.65f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats, new Dictionary<string, string>
            {
                { "WoodPrimary", "WoodDark" }
            });
            AddHollowShelfCollider(shelf);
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
            AttachLockerCoinReward(3, lockerCtrl, mats);

            GameObject smGo = new GameObject("StageManager");
            StageManager sm = smGo.AddComponent<StageManager>();
            sm.Configure(AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage3Config.asset"), lockerCtrl);

            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage3_Room.unity");
        }

        private static void BuildStage4Scene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(4, Palette.Stage4KeyLight, 1.22f, 44f, 32f, mats);
            UIManager ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.1f), 0f, ui, out _, out _);

            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage4_Floor" }, { "RoomWall", "Stage4_Wall" }, { "RoomCeiling", "Stage4_Ceiling" }, { "RoomTrim", "Stage4_Trim" }
            });
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>()) mr.gameObject.AddComponent<MeshCollider>();

            SpawnModel("AreaRug", new Vector3(-0.2f, 0f, 0.3f), Quaternion.identity, Vector3.one, mats);

            // Wooden Table
            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.85f, 0f, 0.75f), Quaternion.Euler(0f, 8f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(table);
            table.AddComponent<InteractiveObject>().ConfigureBasic("Wooden Table", "Inspect Table", "A solid walnut-oak table. A ceramic flower vase sits in the center.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            // Hidden Golden Key placed directly UNDERNEATH the Flower Vase (invisible & non-collectible until vase is moved)
            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject hiddenKeyGo = SpawnModel("MysteryKey", new Vector3(-0.75f, 0.798f, 0.75f), Quaternion.Euler(0f, 25f, 0f), Vector3.one * 1.15f, mats);
            hiddenKeyGo.name = "Key_Stage4_Vase";
            AddBoxColliderToBounds(hiddenKeyGo, false, 0.08f);
            KeyItem hiddenKey = hiddenKeyGo.AddComponent<KeyItem>();
            hiddenKey.ConfigureKey("key_stage4_vase", "Golden Key", "A gleaming golden key found underneath the flower vase.", keyGoldSpr, Palette.KeyGold, 3.2f, startRevealed: false, customToast: "Golden Key Collected");

            // Movable Flower Vase resting directly on top of the hidden key
            GameObject vaseGo = SpawnModel("FlowerVase", new Vector3(-0.75f, 0.788f, 0.75f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(vaseGo);
            vaseGo.AddComponent<MovableVase>().ConfigureMovableVase(hiddenKey, new Vector3(-0.34f, 0f, 0.14f));

            // Chair near the table
            GameObject chair = SpawnModel("Armchair", new Vector3(-2.10f, 0f, 1.55f), Quaternion.Euler(0f, 125f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(chair);
            chair.AddComponent<InteractiveObject>().ConfigureBasic("Wooden Chair", "Inspect Chair", "A cushioned lounge chair angled beside the table.", true, 3.0f, new Vector3(0f, 0.45f, 1.1f));

            // Small Wall Painting
            GameObject painting = SpawnModel("FramedPicture", new Vector3(0.25f, 1.85f, 3.45f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 0.72f, mats);
            AddBoxColliderToBounds(painting);
            painting.AddComponent<InteractiveObject>().ConfigureBasic("Small Wall Painting", "Inspect Painting", "A framed still-life painting of a porcelain vase on a parlor table.", true, 3.5f, new Vector3(0f, 0.05f, 0.85f));

            // Additional realistic room decorations
            GameObject cup = SpawnModel("CeramicCup", new Vector3(-1.25f, 0.788f, 0.58f), Quaternion.Euler(0f, 30f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(cup, false, 0.04f);
            cup.AddComponent<InteractiveObject>().ConfigureBasic("Tea Cup", "Inspect Cup", "An empty ceramic teacup sitting near the edge of the table.", true, 3.0f, new Vector3(0f, 0.2f, 0.55f));

            GameObject lamp = SpawnModel("FloorLamp", new Vector3(-2.65f, 0f, 2.55f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(lamp);
            lamp.AddComponent<InteractiveObject>().ConfigureBasic("Floor Lamp", "Inspect Lamp", "A tall brass standing lamp illuminating the corner.", true, 3.0f, new Vector3(0f, 0.45f, 1.0f));

            GameObject shelf = SpawnModel("Bookshelf", new Vector3(-2.75f, 0f, -0.55f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats);
            AddHollowShelfCollider(shelf);
            shelf.AddComponent<InteractiveObject>().ConfigureBasic("Bookshelf", "Inspect Bookshelf", "A tidy wooden bookcase holding several volumes.", true, 3.2f, new Vector3(0f, 0.25f, 1.0f));

            string[] bookMats = { "BookCover", "BookCoverAlt1", "BookCoverAlt2" };
            for (int b = 0; b < 4; b++)
            {
                GameObject book = SpawnModel("Book", new Vector3(-2.70f, 1.06f, -0.78f + b * 0.11f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats, new Dictionary<string, string>
                {
                    { "BookCover", bookMats[b % bookMats.Length] }
                });
                AddBoxColliderToBounds(book, false, 0.02f);
                book.AddComponent<InteractiveObject>().ConfigureBasic($"Volume #{b + 1}", "Inspect Book", "An old hardcover volume from the chamber library.", true, 3.0f, new Vector3(0f, 0.15f, 0.55f));
            }

            // Stage 4 Locker (Single Keyhole)
            GameObject lockerRoot = new GameObject("Stage4_Locker");
            lockerRoot.transform.position = new Vector3(2.10f, 0f, 2.20f);
            lockerRoot.transform.rotation = Quaternion.Euler(0f, 200f, 0f);
            SpawnModel("LockerBody", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, lockerRoot.transform);
            BoxCollider l4Col = lockerRoot.AddComponent<BoxCollider>();
            l4Col.center = new Vector3(0f, 0.94f, -0.02f);
            l4Col.size = new Vector3(0.76f, 1.88f, 0.52f);

            GameObject doorPivot = new GameObject("DoorPivot");
            doorPivot.transform.SetParent(lockerRoot.transform, false);
            doorPivot.transform.localPosition = new Vector3(-0.35f, 0f, 0.275f);
            SpawnModel("LockerDoor", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, doorPivot.transform);

            GameObject keyholeGo = SpawnModel("KeyholePlate", new Vector3(0.54f, 1.38f, 0.036f), Quaternion.identity, Vector3.one * 1.18f, mats, null, doorPivot.transform);
            keyholeGo.name = "TopKeyhole";
            keyholeGo.AddComponent<BoxCollider>().size = new Vector3(0.22f, 0.28f, 0.14f);
            Transform insertAnchor = new GameObject("KeyInsertAnchor").transform;
            insertAnchor.SetParent(keyholeGo.transform, false);
            insertAnchor.localPosition = new Vector3(0f, 0.012f, 0.012f);

            LockerController lockerCtrl = lockerRoot.AddComponent<LockerController>();
            KeyholeController khCtrl = keyholeGo.AddComponent<KeyholeController>();
            GameObject keyModelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelsRoot}/MysteryKey.obj");
            khCtrl.ConfigureKeyhole("top_keyhole", "Locker Keyhole", "key_stage4_vase", lockerCtrl, insertAnchor, keyModelPrefab);
            lockerCtrl.ConfigureLocker(PuzzleType.SingleKey, doorPivot.transform, new List<KeyholeController> { khCtrl }, null);
            AttachLockerCoinReward(4, lockerCtrl, mats);

            GameObject smGo = new GameObject("StageManager");
            StageManager sm = smGo.AddComponent<StageManager>();
            sm.Configure(AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage4Config.asset"), lockerCtrl);

            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage4_Room.unity");
        }

        private static void BuildStage5Scene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(5, Palette.Stage5KeyLight, 1.20f, 42f, -30f, mats);
            UIManager ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.1f), 0f, ui, out _, out _);

            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage5_Floor" }, { "RoomWall", "Stage5_Wall" }, { "RoomCeiling", "Stage5_Ceiling" }, { "RoomTrim", "Stage5_Trim" }
            });
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>()) mr.gameObject.AddComponent<MeshCollider>();

            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.3f), Quaternion.identity, Vector3.one, mats);

            // Large Wall Clock displaying 08:35
            GameObject clockGo = SpawnModel("WallClock", new Vector3(-0.35f, 1.98f, 3.43f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 1.45f, mats);
            AddBoxColliderToBounds(clockGo, false, 0.08f);
            GameObject dialTextGo = new GameObject("ClockDialText");
            dialTextGo.transform.SetParent(clockGo.transform, false);
            dialTextGo.transform.localPosition = new Vector3(0f, -0.13f, 0.042f);
            dialTextGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMeshPro dialTmp = dialTextGo.AddComponent<TextMeshPro>();
            dialTmp.fontSize = 0.70f;
            dialTmp.alignment = TextAlignmentOptions.Center;
            dialTmp.color = Palette.ObsidianBg;
            dialTmp.rectTransform.sizeDelta = new Vector2(0.32f, 0.12f);
            clockGo.AddComponent<WallClockController>().ConfigureClock("08:35", dialTmp);

            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.95f, 0f, 0.70f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table);
            table.AddComponent<InteractiveObject>().ConfigureBasic("Wooden Table", "Inspect Table", "A polished oak table facing the wall clock.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            GameObject chair = SpawnModel("Armchair", new Vector3(-2.15f, 0f, 1.40f), Quaternion.Euler(0f, 120f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(chair);
            chair.AddComponent<InteractiveObject>().ConfigureBasic("Study Chair", "Inspect Chair", "A comfortable reading armchair.", true, 3.0f, new Vector3(0f, 0.45f, 1.1f));

            GameObject shelf = SpawnModel("Bookshelf", new Vector3(-2.65f, 0f, -0.55f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats);
            AddHollowShelfCollider(shelf);
            shelf.AddComponent<InteractiveObject>().ConfigureBasic("Bookshelf", "Inspect Bookshelf", "A tall wooden bookcase with classic volumes.", true, 3.2f, new Vector3(0f, 0.25f, 1.0f));

            GameObject lamp = SpawnModel("FloorLamp", new Vector3(2.45f, 0f, -1.80f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(lamp);
            lamp.AddComponent<InteractiveObject>().ConfigureBasic("Floor Lamp", "Inspect Lamp", "A warm brass standing lamp.", true, 3.0f, new Vector3(0f, 0.45f, 1.0f));

            // Digital 4-digit Password Locker (0835, never shown on locker!)
            var lockerCtrl = CreatePasswordLocker(5, new Vector3(2.05f, 0f, 2.25f), 198f, mats, "0835", "____", "Enter 4-Digit Password", "Incorrect Password. Try Again.");

            GameObject smGo = new GameObject("StageManager");
            smGo.AddComponent<StageManager>().Configure(AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage5Config.asset"), lockerCtrl);
            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage5_Room.unity");
        }

        private static void BuildStage6Scene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(6, Palette.Stage6KeyLight, 1.22f, 46f, 35f, mats);
            UIManager ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.1f), 0f, ui, out _, out _);

            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage6_Floor" }, { "RoomWall", "Stage6_Wall" }, { "RoomCeiling", "Stage6_Ceiling" }, { "RoomTrim", "Stage6_Trim" }
            });
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>()) mr.gameObject.AddComponent<MeshCollider>();

            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.4f), Quaternion.identity, Vector3.one, mats);

            // Wooden Table beneath ceiling fan so falling key lands cleanly on it
            GameObject table = SpawnModel("WoodenTable", new Vector3(0f, 0f, 0.70f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table);
            table.AddComponent<InteractiveObject>().ConfigureBasic("Wooden Table", "Inspect Table", "A wooden table positioned right beneath the ceiling fan.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            // Ceiling Fan starting OFF
            GameObject fanHub = SpawnModel("CeilingFanHub", new Vector3(0f, 3.28f, 0.70f), Quaternion.identity, Vector3.one, mats);
            GameObject fanBlades = SpawnModel("CeilingFanBlades", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, fanHub.transform);
            BoxCollider fanCol = fanHub.AddComponent<BoxCollider>();
            fanCol.center = new Vector3(0f, -0.32f, 0f);
            fanCol.size = new Vector3(0.42f, 0.44f, 0.42f);
            CeilingFanSpinner fanSpinner = fanHub.AddComponent<CeilingFanSpinner>();
            fanSpinner.ConfigureFan(fanBlades.transform, 195f, startRunning: false, wallSwitchOnly: true,
                customDesc: "The ceiling fan is turned OFF. Look around the walls for a power switch.");

            // Hidden Golden Key perched near the fan; drops onto table when fan switches ON
            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject fanKeyGo = SpawnModel("MysteryKey", new Vector3(0.22f, 2.75f, 0.70f), Quaternion.Euler(0f, 35f, 0f), Vector3.one * 1.22f, mats);
            fanKeyGo.name = "Key_Stage6_Fan";
            AddBoxColliderToBounds(fanKeyGo, false, 0.10f);
            KeyItem fanKey = fanKeyGo.AddComponent<KeyItem>();
            fanKey.ConfigureKey("key_stage6_fan", "Golden Key", "A golden key shaken loose by the ceiling fan.", keyGoldSpr, Palette.KeyGold, 3.2f, startRevealed: false, customToast: "Golden Key Collected");

            DroppingKeyController dropper = fanHub.AddComponent<DroppingKeyController>();
            dropper.ConfigureDrop(fanKey, new Vector3(0.22f, 2.75f, 0.70f), new Vector3(0.22f, 0.805f, 0.70f));

            // Wall-mounted Fan Switch
            GameObject switchGo = SpawnModel("WallSwitch", new Vector3(-2.10f, 1.38f, 3.45f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 1.35f, mats);
            switchGo.name = "FanWallSwitch";
            AddBoxColliderToBounds(switchGo, false, 0.10f);
            Transform rocker = switchGo.transform.Find("WallSwitch_BrassAccent");
            switchGo.AddComponent<FanSwitchController>().ConfigureSwitch(fanSpinner, dropper, rocker);

            // Chairs & decorations
            GameObject chair1 = SpawnModel("Armchair", new Vector3(-2.0f, 0f, 0.9f), Quaternion.Euler(0f, 105f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(chair1);
            chair1.AddComponent<InteractiveObject>().ConfigureBasic("Lounge Chair", "Inspect Chair", "A cushioned chair beside the wall.", true, 3.0f, new Vector3(0f, 0.45f, 1.1f));

            GameObject chair2 = SpawnModel("Armchair", new Vector3(2.15f, 0f, -0.8f), Quaternion.Euler(0f, -110f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(chair2);
            chair2.AddComponent<InteractiveObject>().ConfigureBasic("Corner Chair", "Inspect Chair", "A quiet reading chair in the corner.", true, 3.0f, new Vector3(0f, 0.45f, 1.1f));

            GameObject painting = SpawnModel("FramedPicture", new Vector3(0f, 1.92f, 3.45f), Quaternion.Euler(0f, 180f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(painting);
            painting.AddComponent<InteractiveObject>().ConfigureBasic("Framed Painting", "Inspect Painting", "A calm architectural sketch.", true, 3.5f, new Vector3(0f, 0.05f, 0.9f));

            var lockerCtrl = CreateKeyholeLocker(6, "Stage6_Locker", new Vector3(2.10f, 0f, 2.25f), 200f, mats, "top_keyhole", "Locker Keyhole", "key_stage6_fan");

            GameObject smGo = new GameObject("StageManager");
            smGo.AddComponent<StageManager>().Configure(AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage6Config.asset"), lockerCtrl);
            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage6_Room.unity");
        }

        private static void BuildStage7Scene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(7, Palette.Stage7KeyLight, 1.18f, 40f, -38f, mats);
            UIManager ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.1f), 0f, ui, out _, out _);

            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage7_Floor" }, { "RoomWall", "Stage7_Wall" }, { "RoomCeiling", "Stage7_Ceiling" }, { "RoomTrim", "Stage7_Trim" }
            });
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>()) mr.gameObject.AddComponent<MeshCollider>();

            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.2f), Quaternion.identity, Vector3.one, mats);

            // Large Wooden Bookshelf (hollow MeshCollider so books on shelf are cleanly clickable & movable!)
            GameObject shelf = SpawnModel("Bookshelf", new Vector3(-2.55f, 0f, 1.50f), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 1.1f, mats);
            AddHollowShelfCollider(shelf);
            shelf.AddComponent<InteractiveObject>().ConfigureBasic("Library Bookshelf", "Inspect Bookshelf", "A tall library bookshelf holding four distinctly colored numbered books.", true, 3.2f, new Vector3(0f, 0.35f, 1.1f));

            // Four colourful movable numbered books: Red=4, Blue=7, Green=2, Yellow=9
            // Rotated -90 around Y so spines & big bold numbers face outward (+X) right toward the player!
            var bookSpecs = new[]
            {
                new { name = "Red", mat = "BookRed", num = 4, z = 1.14f },
                new { name = "Blue", mat = "BookBlue", num = 7, z = 1.36f },
                new { name = "Green", mat = "BookGreen", num = 2, z = 1.58f },
                new { name = "Yellow", mat = "BookYellow", num = 9, z = 1.80f }
            };
            foreach (var spec in bookSpecs)
            {
                GameObject bookGo = SpawnModel("Book", new Vector3(-2.40f, 1.15f, spec.z), Quaternion.Euler(0f, -90f, 0f), Vector3.one * 1.25f, mats, new Dictionary<string, string>
                {
                    { "BookCover", spec.mat }
                });
                bookGo.name = $"Book_{spec.name}";
                AddBoxColliderToBounds(bookGo, false, 0.05f);

                GameObject numTxtGo = new GameObject("BookNumberText");
                numTxtGo.transform.SetParent(bookGo.transform, false);
                numTxtGo.transform.localPosition = new Vector3(0f, 0.135f, -0.102f);
                numTxtGo.transform.localRotation = Quaternion.identity;
                TextMeshPro numTmp = numTxtGo.AddComponent<TextMeshPro>();
                numTmp.fontSize = 0.85f;
                numTmp.fontStyle = FontStyles.Bold;
                numTmp.alignment = TextAlignmentOptions.Center;
                numTmp.color = Palette.IvoryText;
                numTmp.rectTransform.sizeDelta = new Vector2(0.08f, 0.12f);

                bookGo.AddComponent<NumberedBook>().ConfigureBook(spec.name, spec.num, numTmp);
            }

            // Wooden Table + Clue Paper
            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.35f, 0f, 0.45f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table, false, 0f);
            table.AddComponent<InteractiveObject>().ConfigureBasic("Library Table", "Inspect Table", "A reading table with a handwritten sequence clue.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            GameObject clueGo = SpawnModel("ClueNote", new Vector3(-0.30f, 0.790f, 0.45f), Quaternion.Euler(0f, -12f, 0f), Vector3.one * 1.3f, mats);
            AddBoxColliderToBounds(clueGo, false, 0.06f);
            GameObject clueTxtGo = new GameObject("BookOrderClueText");
            clueTxtGo.transform.SetParent(clueGo.transform, false);
            clueTxtGo.transform.localPosition = new Vector3(0f, 0.014f, 0f);
            clueTxtGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            TextMeshPro clueTmp = clueTxtGo.AddComponent<TextMeshPro>();
            clueTmp.fontSize = 0.16f;
            clueTmp.alignment = TextAlignmentOptions.Center;
            clueTmp.color = Palette.ObsidianBg;
            clueTmp.rectTransform.sizeDelta = new Vector2(0.16f, 0.18f);
            clueGo.AddComponent<ClueObject>().ConfigureClue(
                "Order Clue Paper",
                "Yellow -> Red\n-> Green -> Blue",
                "Arrange the books in this order:\nYellow → Red → Green → Blue",
                clueTmp);

            GameObject lamp = SpawnModel("FloorLamp", new Vector3(2.45f, 0f, -1.80f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(lamp);
            lamp.AddComponent<InteractiveObject>().ConfigureBasic("Library Lamp", "Inspect Lamp", "A warm brass reading lamp.", true, 3.0f, new Vector3(0f, 0.45f, 1.0f));

            // Password Locker (9247)
            var lockerCtrl = CreatePasswordLocker(7, new Vector3(2.10f, 0f, 2.25f), 200f, mats, "9247", "____", "Enter 4-Digit Library Code", "Wrong Password. Try Again.");

            GameObject smGo = new GameObject("StageManager");
            smGo.AddComponent<StageManager>().Configure(AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage7Config.asset"), lockerCtrl);
            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage7_Room.unity");
        }

        private static void BuildStage8Scene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(8, Palette.Stage8KeyLight, 1.22f, 44f, 30f, mats);
            UIManager ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.1f), 0f, ui, out _, out _);

            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage8_Floor" }, { "RoomWall", "Stage8_Wall" }, { "RoomCeiling", "Stage8_Ceiling" }, { "RoomTrim", "Stage8_Trim" }
            });
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>()) mr.gameObject.AddComponent<MeshCollider>();

            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.3f), Quaternion.identity, Vector3.one, mats);

            // Large Wall Mirror displaying mirror-reversed "1385"
            GameObject mirrorGo = SpawnModel("WallMirror", new Vector3(-0.35f, 1.85f, 3.43f), Quaternion.Euler(0f, 180f, 0f), Vector3.one * 1.15f, mats);
            AddBoxColliderToBounds(mirrorGo, false, 0.08f);
            GameObject mirrorTxtGo = new GameObject("MirrorReversedText");
            mirrorTxtGo.transform.SetParent(mirrorGo.transform, false);
            mirrorTxtGo.transform.localPosition = new Vector3(0f, 0.06f, 0.025f);
            mirrorTxtGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            mirrorTxtGo.transform.localScale = new Vector3(-1f, 1f, 1f); // Mirror-reversed horizontally!
            TextMeshPro mirrorTmp = mirrorTxtGo.AddComponent<TextMeshPro>();
            mirrorTmp.fontSize = 1.15f;
            mirrorTmp.alignment = TextAlignmentOptions.Center;
            mirrorTmp.color = Palette.ObsidianBg;
            mirrorTmp.rectTransform.sizeDelta = new Vector2(0.95f, 0.42f);
            mirrorGo.AddComponent<WallMirrorController>().ConfigureMirror("1385", mirrorTmp);

            // Mirror hint plaque beside the mirror
            GameObject hintNote = SpawnModel("ClueNote", new Vector3(-1.45f, 1.55f, 3.44f), Quaternion.Euler(90f, 180f, 0f), Vector3.one * 1.4f, mats);
            hintNote.name = "MirrorHintPlaque";
            AddBoxColliderToBounds(hintNote, false, 0.06f);
            GameObject plaqueTxtGo = new GameObject("PlaqueText");
            plaqueTxtGo.transform.SetParent(hintNote.transform, false);
            plaqueTxtGo.transform.localPosition = new Vector3(0f, 0.015f, 0f);
            plaqueTxtGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            TextMeshPro plaqueTmp = plaqueTxtGo.AddComponent<TextMeshPro>();
            plaqueTmp.fontSize = 0.14f;
            plaqueTmp.alignment = TextAlignmentOptions.Center;
            plaqueTmp.color = Palette.ObsidianBg;
            plaqueTmp.rectTransform.sizeDelta = new Vector2(0.16f, 0.18f);
            hintNote.AddComponent<ClueObject>().ConfigureClue(
                "Mirror Plaque",
                "Look carefully\nat the reflection.",
                "Things are not always what they appear to be. Look carefully at the reflection.",
                plaqueTmp);

            GameObject table = SpawnModel("WoodenTable", new Vector3(-1.15f, 0f, 0.70f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table);
            table.AddComponent<InteractiveObject>().ConfigureBasic("Wooden Table", "Inspect Table", "A dark lacquered table facing the wall mirror.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            GameObject chair = SpawnModel("Armchair", new Vector3(2.05f, 0f, -0.85f), Quaternion.Euler(0f, -125f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(chair);
            chair.AddComponent<InteractiveObject>().ConfigureBasic("Parlor Chair", "Inspect Chair", "A velvet chair facing the mirror.", true, 3.0f, new Vector3(0f, 0.45f, 1.1f));

            GameObject lamp = SpawnModel("FloorLamp", new Vector3(-2.60f, 0f, 2.40f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(lamp);
            lamp.AddComponent<InteractiveObject>().ConfigureBasic("Floor Lamp", "Inspect Lamp", "A brass floor lamp.", true, 3.0f, new Vector3(0f, 0.45f, 1.0f));

            // Password Locker (5831)
            var lockerCtrl = CreatePasswordLocker(8, new Vector3(2.10f, 0f, 2.25f), 200f, mats, "5831", "____", "Enter 4-Digit Mirror Code", "Incorrect Password. Try Again.");

            GameObject smGo = new GameObject("StageManager");
            smGo.AddComponent<StageManager>().Configure(AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage8Config.asset"), lockerCtrl);
            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage8_Room.unity");
        }

        private static void BuildStage9Scene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(9, Palette.Stage9KeyLight, 1.24f, 48f, 38f, mats);
            UIManager ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.1f), 0f, ui, out _, out _);

            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage9_Floor" }, { "RoomWall", "Stage9_Wall" }, { "RoomCeiling", "Stage9_Ceiling" }, { "RoomTrim", "Stage9_Trim" }
            });
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>()) mr.gameObject.AddComponent<MeshCollider>();

            // Electronic Workbench
            GameObject bench = SpawnModel("WoodenTable", new Vector3(-0.75f, 0f, 0.85f), Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "WoodPrimary", "LockerSteel" }, { "WoodTrim", "LockerTrim" }
            });
            bench.name = "ElectronicWorkbench";
            AddBoxColliderToBounds(bench, false, 0f);
            bench.AddComponent<InteractiveObject>().ConfigureBasic("Workbench", "Inspect Workbench", "An electronics workbench with a wire terminal box and battery pack.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            // Wiring Order Manual Note (visible)
            GameObject manualGo = SpawnModel("ClueNote", new Vector3(-1.25f, 0.790f, 0.85f), Quaternion.Euler(0f, 10f, 0f), Vector3.one * 1.2f, mats);
            manualGo.name = "WireOrderNote";
            AddBoxColliderToBounds(manualGo, false, 0.06f);
            GameObject manTxtGo = new GameObject("WireManualText");
            manTxtGo.transform.SetParent(manualGo.transform, false);
            manTxtGo.transform.localPosition = new Vector3(0f, 0.014f, 0f);
            manTxtGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            TextMeshPro manTmp = manTxtGo.AddComponent<TextMeshPro>();
            manTmp.fontSize = 0.16f;
            manTmp.alignment = TextAlignmentOptions.Center;
            manTmp.color = Palette.ObsidianBg;
            manTmp.rectTransform.sizeDelta = new Vector2(0.16f, 0.18f);
            manualGo.AddComponent<ClueObject>().ConfigureClue(
                "Wiring Diagram",
                "1. GREEN\n2. RED\n3. BLUE",
                "Wiring Sequence:\n1. Green\n2. Red\n3. Blue",
                manTmp);

            // Electronic Password Locker (starts OFFLINE until wires activate power)
            var lockerCtrl = CreatePasswordLocker(9, new Vector3(2.10f, 0f, 2.25f), 200f, mats, "2468", "____",
                "Enter 4-Digit Power Code", "Wrong Password. Try Again.", startPowered: false, offlineMsg: "Keypad offline! Connect Green → Red → Blue wires on the workbench.");
            PasswordLockController passCtrl = lockerCtrl.GetComponentInChildren<PasswordLockController>();

            // Hidden Clue Paper revealing 2468 ONLY after power activates
            GameObject clueGo = SpawnModel("ClueNote", new Vector3(-0.22f, 0.790f, 0.85f), Quaternion.Euler(0f, -15f, 0f), Vector3.one * 1.25f, mats);
            clueGo.name = "PowerCodeCluePaper";
            AddBoxColliderToBounds(clueGo, false, 0.06f);
            GameObject clueTxtGo = new GameObject("PowerCodeText");
            clueTxtGo.transform.SetParent(clueGo.transform, false);
            clueTxtGo.transform.localPosition = new Vector3(0f, 0.014f, 0f);
            clueTxtGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            TextMeshPro clueTmp = clueTxtGo.AddComponent<TextMeshPro>();
            clueTmp.fontSize = 0.22f;
            clueTmp.alignment = TextAlignmentOptions.Center;
            clueTmp.color = Palette.ObsidianBg;
            clueTmp.rectTransform.sizeDelta = new Vector2(0.16f, 0.18f);
            clueGo.AddComponent<ClueObject>().ConfigureClue("Power Code Clue", "POWER:\n2468", "Electronic Access Code: 2468", clueTmp);

            // Wire Terminal Box + Battery
            GameObject wireBox = SpawnModel("WireTerminalBox", new Vector3(-0.75f, 0.788f, 0.85f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(wireBox, false, 0.08f);
            Renderer ledRend = wireBox.transform.Find("WireTerminalBox_LedIndicator")?.GetComponent<Renderer>();
            Renderer[] wireRends =
            {
                wireBox.transform.Find("WireTerminalBox_WireGreen")?.GetComponent<Renderer>(),
                wireBox.transform.Find("WireTerminalBox_WireRed")?.GetComponent<Renderer>(),
                wireBox.transform.Find("WireTerminalBox_WireBlue")?.GetComponent<Renderer>()
            };
            wireBox.AddComponent<WirePuzzleController>().ConfigureWirePuzzle(passCtrl, clueGo, ledRend, wireRends);

            GameObject lamp = SpawnModel("FloorLamp", new Vector3(-2.55f, 0f, 2.35f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(lamp);
            lamp.AddComponent<InteractiveObject>().ConfigureBasic("Lab Lamp", "Inspect Lamp", "A bright workshop lamp.", true, 3.0f, new Vector3(0f, 0.45f, 1.0f));

            GameObject smGo = new GameObject("StageManager");
            smGo.AddComponent<StageManager>().Configure(AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage9Config.asset"), lockerCtrl);
            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage9_Room.unity");
        }

        private static void BuildStage10Scene(Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCoreManagers(includeInventory: true);
            SetupLightingAndVolume(10, Palette.Stage10KeyLight, 1.18f, 42f, -35f, mats);
            UIManager ui = CreateGameUI(isMainMenu: false);
            CreatePlayerRig(new Vector3(0f, 0.05f, -2.1f), 0f, ui, out _, out _);

            GameObject room = SpawnModel("RoomShell", Vector3.zero, Quaternion.identity, Vector3.one, mats, new Dictionary<string, string>
            {
                { "RoomFloor", "Stage10_Floor" }, { "RoomWall", "Stage10_Wall" }, { "RoomCeiling", "Stage10_Ceiling" }, { "RoomTrim", "Stage10_Trim" }
            });
            foreach (MeshRenderer mr in room.GetComponentsInChildren<MeshRenderer>()) mr.gameObject.AddComponent<MeshCollider>();

            SpawnModel("AreaRug", new Vector3(0f, 0f, 0.35f), Quaternion.identity, Vector3.one, mats);

            // Wooden Table holding Candle + Ice Block
            GameObject table = SpawnModel("WoodenTable", new Vector3(-0.55f, 0f, 0.85f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(table);
            table.AddComponent<InteractiveObject>().ConfigureBasic("Wooden Table", "Inspect Table", "A heavy oak table holding an unlit candle and a frozen ice block.", true, 3.2f, new Vector3(0f, 0.5f, 1.1f));

            // Matchbox on side bookshelf (must be collected manually first! Hollow MeshCollider ensures Matchbox is raycastable)
            GameObject shelf = SpawnModel("Bookshelf", new Vector3(-2.65f, 0f, 0.25f), Quaternion.Euler(0f, 90f, 0f), Vector3.one, mats);
            AddHollowShelfCollider(shelf);
            shelf.AddComponent<InteractiveObject>().ConfigureBasic("Side Bookshelf", "Inspect Bookshelf", "A frosted wooden bookshelf. Check the middle shelf!", true, 3.2f, new Vector3(0f, 0.25f, 1.0f));

            Sprite matchSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_matchbox.png");
            GameObject matchGo = SpawnModel("Matchbox", new Vector3(-2.55f, 1.06f, 0.25f), Quaternion.Euler(0f, 25f, 0f), Vector3.one * 1.45f, mats);
            AddBoxColliderToBounds(matchGo, false, 0.08f);
            matchGo.AddComponent<KeyItem>().ConfigureKey(CandleController.MatchboxItemId, "Matchbox", "A box of dry strike-anywhere matches.", matchSpr, Palette.BookRed, 3.2f, startRevealed: true, customToast: "Matchbox Collected");

            // Unlit Candle on the left side of the table
            GameObject candleGo = SpawnModel("Candle", new Vector3(-0.98f, 0.788f, 0.78f), Quaternion.identity, Vector3.one * 1.25f, mats);
            AddBoxColliderToBounds(candleGo, false, 0.08f);
            GameObject flameGo = SpawnModel("CandleFlame", new Vector3(0f, 0.208f, 0f), Quaternion.identity, Vector3.one, mats, null, candleGo.transform);
            GameObject flameLightGo = new GameObject("CandleFlameLight");
            flameLightGo.transform.SetParent(candleGo.transform, false);
            flameLightGo.transform.localPosition = new Vector3(0f, 0.26f, 0f);
            Light flameLight = flameLightGo.AddComponent<Light>();
            flameLight.type = LightType.Point;
            flameLight.color = Palette.FlameOrange;
            flameLight.range = 4.2f;
            flameLight.intensity = 2.4f;
            flameLight.shadows = LightShadows.None;
            CandleController candleCtrl = candleGo.AddComponent<CandleController>();
            candleCtrl.ConfigureCandle(flameGo, flameLight);

            // Trapped Golden Key inside the Ice Block (visible, NOT collectible until melted!)
            Sprite keyGoldSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{IconsRoot}/icon_key_gold.png");
            GameObject frozenKeyGo = SpawnModel("MysteryKey", new Vector3(-0.18f, 0.94f, 0.85f), Quaternion.Euler(12f, 40f, 10f), Vector3.one * 1.2f, mats);
            frozenKeyGo.name = "Key_Stage10_Final";
            AddBoxColliderToBounds(frozenKeyGo, false, 0.08f);
            KeyItem frozenKey = frozenKeyGo.AddComponent<KeyItem>();
            frozenKey.ConfigureKey("key_stage10_final", "Golden Key", "The final Golden Key freed from the ice.", keyGoldSpr, Palette.KeyGold, 3.2f, startRevealed: false, customToast: "Golden Key Collected");

            // Translucent Ice Block surrounding the Golden Key
            GameObject iceGo = SpawnModel("IceBlock", new Vector3(-0.18f, 0.788f, 0.85f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(iceGo, false, 0.04f);
            iceGo.AddComponent<IceBlockController>().ConfigureIceBlock(candleCtrl, frozenKey);

            // Decorative Chair & Floor Lamp
            GameObject chair = SpawnModel("Armchair", new Vector3(2.15f, 0f, -1.10f), Quaternion.Euler(0f, -120f, 0f), Vector3.one, mats);
            AddBoxColliderToBounds(chair);
            chair.AddComponent<InteractiveObject>().ConfigureBasic("Study Chair", "Inspect Chair", "A cold velvet chair.", true, 3.0f, new Vector3(0f, 0.45f, 1.1f));

            GameObject lamp = SpawnModel("FloorLamp", new Vector3(-2.55f, 0f, 2.45f), Quaternion.identity, Vector3.one, mats);
            AddBoxColliderToBounds(lamp);
            lamp.AddComponent<InteractiveObject>().ConfigureBasic("Floor Lamp", "Inspect Lamp", "A brass floor lamp.", true, 3.0f, new Vector3(0f, 0.45f, 1.0f));

            // Final Golden-Trimmed Locker with glowing Trophy reward + 50 Gold Coins inside
            var lockerCtrl = CreateKeyholeLocker(10, "Stage10_FinalLocker", new Vector3(2.10f, 0f, 2.25f), 200f, mats, "top_keyhole", "Final Keyhole", "key_stage10_final", stage10CoinOffset: true);
            GameObject rewardGo = SpawnModel("FinalReward", new Vector3(-0.14f, 0.96f, 0.0f), Quaternion.identity, Vector3.one, mats, null, lockerCtrl.transform);
            GameObject rewardGlowGo = new GameObject("FinalRewardLight");
            rewardGlowGo.transform.SetParent(rewardGo.transform, false);
            rewardGlowGo.transform.localPosition = new Vector3(0f, 0.25f, 0.12f);
            Light rewardLight = rewardGlowGo.AddComponent<Light>();
            rewardLight.type = LightType.Point;
            rewardLight.color = Palette.BrassHighlight;
            rewardLight.intensity = 3.0f;
            rewardLight.range = 2.4f;
            rewardLight.shadows = LightShadows.None;

            GameObject smGo = new GameObject("StageManager");
            smGo.AddComponent<StageManager>().Configure(AssetDatabase.LoadAssetAtPath<StageConfig>($"{ConfigRoot}/Stage10Config.asset"), lockerCtrl);
            EditorSceneManager.SaveScene(scene, $"{ScenesRoot}/Stage10_Room.unity");
        }

        private static void AttachLockerCoinReward(int stageId, LockerController lockerCtrl, Dictionary<string, Material> mats, bool besideFinalReward = false)
        {
            if (lockerCtrl == null) return;
            Vector3 localPos = besideFinalReward ? new Vector3(0.15f, 0.96f, 0.05f) : new Vector3(0f, 0.96f, 0.04f);
            GameObject coinPile = SpawnModel("GoldCoinPile", localPos, Quaternion.identity, Vector3.one, mats, null, lockerCtrl.transform);
            coinPile.name = $"LockerCoinPile_Stage{stageId}";
            CoinRewardController rewardCtrl = lockerCtrl.gameObject.AddComponent<CoinRewardController>();
            rewardCtrl.ConfigureReward(stageId, lockerCtrl, coinPile, coinPile.transform);
        }

        private static LockerController CreateKeyholeLocker(int stageId, string lockerName, Vector3 pos, float yaw, Dictionary<string, Material> mats,
            string keyholeId, string keyholeLabel, string requiredKeyId, bool stage10CoinOffset = false)
        {
            GameObject lockerRoot = new GameObject(lockerName);
            lockerRoot.transform.position = pos;
            lockerRoot.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            SpawnModel("LockerBody", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, lockerRoot.transform);
            BoxCollider col = lockerRoot.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.94f, -0.02f);
            col.size = new Vector3(0.76f, 1.88f, 0.52f);

            GameObject doorPivot = new GameObject("DoorPivot");
            doorPivot.transform.SetParent(lockerRoot.transform, false);
            doorPivot.transform.localPosition = new Vector3(-0.35f, 0f, 0.275f);
            SpawnModel("LockerDoor", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, doorPivot.transform);

            GameObject keyholeGo = SpawnModel("KeyholePlate", new Vector3(0.54f, 1.38f, 0.036f), Quaternion.identity, Vector3.one * 1.18f, mats, null, doorPivot.transform);
            keyholeGo.name = "TopKeyhole";
            keyholeGo.AddComponent<BoxCollider>().size = new Vector3(0.22f, 0.28f, 0.14f);
            Transform insertAnchor = new GameObject("KeyInsertAnchor").transform;
            insertAnchor.SetParent(keyholeGo.transform, false);
            insertAnchor.localPosition = new Vector3(0f, 0.012f, 0.012f);

            LockerController lockerCtrl = lockerRoot.AddComponent<LockerController>();
            KeyholeController khCtrl = keyholeGo.AddComponent<KeyholeController>();
            GameObject keyModelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelsRoot}/MysteryKey.obj");
            khCtrl.ConfigureKeyhole(keyholeId, keyholeLabel, requiredKeyId, lockerCtrl, insertAnchor, keyModelPrefab);
            lockerCtrl.ConfigureLocker(PuzzleType.SingleKey, doorPivot.transform, new List<KeyholeController> { khCtrl }, null);
            AttachLockerCoinReward(stageId, lockerCtrl, mats, stage10CoinOffset);
            return lockerCtrl;
        }

        private static LockerController CreatePasswordLocker(int stageId, Vector3 pos, float yaw, Dictionary<string, Material> mats,
            string password, string mask, string promptLabel, string wrongMsg, bool startPowered = true, string offlineMsg = null)
        {
            GameObject lockerRoot = new GameObject("PasswordLocker");
            lockerRoot.transform.position = pos;
            lockerRoot.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            SpawnModel("LockerBody", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, lockerRoot.transform);
            BoxCollider col = lockerRoot.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.94f, -0.02f);
            col.size = new Vector3(0.76f, 1.88f, 0.52f);

            GameObject doorPivot = new GameObject("DoorPivot");
            doorPivot.transform.SetParent(lockerRoot.transform, false);
            doorPivot.transform.localPosition = new Vector3(-0.35f, 0f, 0.275f);
            SpawnModel("LockerDoor", Vector3.zero, Quaternion.identity, Vector3.one, mats, null, doorPivot.transform);

            GameObject keypadGo = SpawnModel("KeypadUnit", new Vector3(0.46f, 1.22f, 0.042f), Quaternion.identity, Vector3.one * 1.25f, mats, null, doorPivot.transform);
            keypadGo.AddComponent<BoxCollider>().size = new Vector3(0.30f, 0.38f, 0.14f);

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
            passCtrl.ConfigurePasswordLock(password, mask, lockerCtrl, lcdTmp, promptLabel, wrongMsg, startPowered, offlineMsg);
            lockerCtrl.ConfigureLocker(PuzzleType.Password, doorPivot.transform, null, passCtrl);
            AttachLockerCoinReward(stageId, lockerCtrl, mats);
            return lockerCtrl;
        }

        private static void UpdateBuildSettings(int maxStage)
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene($"{ScenesRoot}/MainMenu.unity", true)
            };
            for (int s = 1; s <= maxStage; s++)
            {
                scenes.Add(new EditorBuildSettingsScene($"{ScenesRoot}/Stage{s}_Room.unity", true));
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        [MenuItem("MysteryRoom/Build Android APK")]
        public static void BuildAndroidApk()
        {
            Directory.CreateDirectory("Builds");
            UpdateBuildSettings(100);

            PlayerSettings.productName = "Mystery Room Locker Puzzle";
            PlayerSettings.companyName = "MysteryRoomStudio";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.mysteryroom.lockerpuzzle");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            var scenePaths = new List<string> { $"{ScenesRoot}/MainMenu.unity" };
            for (int s = 1; s <= 100; s++) scenePaths.Add($"{ScenesRoot}/Stage{s}_Room.unity");

            string apkPath = "Builds/MysteryRoom_LockerPuzzle.apk";
            var opts = new BuildPlayerOptions
            {
                scenes = scenePaths.ToArray(),
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            UnityEditor.Build.Reporting.BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                throw new System.Exception($"Android APK build failed: {report.summary.result} (errors: {report.summary.totalErrors})");
            }
            Debug.Log($"[MysteryRoomSceneBuilder] Android APK built successfully at {Path.GetFullPath(apkPath)} ({report.summary.totalSize} bytes)");
        }
    }
}
