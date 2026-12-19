using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MysteryRoomPuzzle.Editor
{
    /// <summary>
    /// Generates distinct multi-part 3D OBJ models and icon_badge_100 for Stages 71-100.
    /// Zero primitive placeholder cubes or Default-Material references.
    /// </summary>
    public static class Stage71To100AssetGenerator
    {
        private const string ModelsDir = "Assets/Models/MysteryRoom";
        private const string IconsDir = "Assets/UI/Icons";

        public static void EnsureStage71To100Assets()
        {
            Stage41To70AssetGenerator.EnsureStage41To70Assets();
            Directory.CreateDirectory(ModelsDir);
            Directory.CreateDirectory(IconsDir);

            WriteObj("DetectiveDesk", new[]
            {
                ("WoodDark", 0f, 0.72f, 0f, 1.55f, 0.08f, 0.85f),
                ("WoodPrimary", -0.58f, 0.36f, 0f, 0.35f, 0.68f, 0.76f),
                ("WoodPrimary", 0.58f, 0.36f, 0f, 0.35f, 0.68f, 0.76f),
                ("BrassAccent", -0.58f, 0.45f, -0.40f, 0.14f, 0.05f, 0.04f),
                ("BrassAccent", 0.58f, 0.45f, -0.40f, 0.14f, 0.05f, 0.04f)
            });

            WriteObj("MagnifyingLoupe", new[]
            {
                ("WoodDark", 0f, 0.03f, -0.09f, 0.04f, 0.04f, 0.18f),
                ("BrassAccent", 0f, 0.04f, 0.06f, 0.16f, 0.04f, 0.16f),
                ("MirrorGlass", 0f, 0.045f, 0.06f, 0.12f, 0.02f, 0.12f)
            });

            WriteObj("ShootingTarget", new[]
            {
                ("LockerSteel", 0f, 0.90f, 0.06f, 0.08f, 1.80f, 0.08f),
                ("PaperNote", 0f, 1.25f, 0f, 0.68f, 0.78f, 0.05f),
                ("BookRed", 0f, 1.25f, -0.03f, 0.38f, 0.38f, 0.02f),
                ("BrassAccent", 0f, 1.25f, -0.04f, 0.14f, 0.14f, 0.02f)
            });

            WriteObj("BlackboardFrame", new[]
            {
                ("WoodPrimary", 0f, 1.55f, 0f, 2.35f, 1.35f, 0.08f),
                ("GreenhouseMoss", 0f, 1.55f, -0.04f, 2.18f, 1.18f, 0.04f),
                ("BrassAccent", 0f, 0.90f, -0.08f, 2.18f, 0.06f, 0.10f)
            });

            WriteObj("LabBeakerRack", new[]
            {
                ("SilverChrome", 0f, 0.06f, 0f, 0.72f, 0.08f, 0.28f),
                ("HoloCyan", -0.22f, 0.22f, 0f, 0.12f, 0.28f, 0.12f),
                ("BookRed", 0f, 0.22f, 0f, 0.12f, 0.28f, 0.12f),
                ("WireBlue", 0.22f, 0.22f, 0f, 0.12f, 0.28f, 0.12f)
            });

            WriteObj("PirateCannon", new[]
            {
                ("WoodDark", 0f, 0.24f, 0f, 0.68f, 0.38f, 0.85f),
                ("VaultSteel", 0f, 0.54f, 0.12f, 0.30f, 0.30f, 1.25f),
                ("BrassAccent", 0f, 0.54f, -0.45f, 0.34f, 0.34f, 0.08f)
            });

            WriteObj("TreasureChest", new[]
            {
                ("WoodDark", 0f, 0.28f, 0f, 0.88f, 0.52f, 0.54f),
                ("WoodPrimary", 0f, 0.62f, 0f, 0.90f, 0.22f, 0.56f),
                ("GoldAccent", 0f, 0.50f, -0.28f, 0.16f, 0.18f, 0.06f),
                ("GoldAccent", -0.36f, 0.42f, -0.28f, 0.08f, 0.64f, 0.04f),
                ("GoldAccent", 0.36f, 0.42f, -0.28f, 0.08f, 0.64f, 0.04f)
            });

            WriteObj("MagicianHatBox", new[]
            {
                ("VelvetCurtain", 0f, 0.30f, 0f, 0.56f, 0.58f, 0.56f),
                ("GoldAccent", 0f, 0.58f, 0f, 0.60f, 0.06f, 0.60f),
                ("BrassAccent", 0f, 0.30f, -0.29f, 0.14f, 0.14f, 0.04f)
            });

            WriteObj("TrainLocomotive", new[]
            {
                ("LockerSteel", 0f, 0.20f, 0f, 0.34f, 0.32f, 0.82f),
                ("BookRed", 0f, 0.38f, 0.18f, 0.30f, 0.24f, 0.34f),
                ("BrassAccent", 0f, 0.40f, -0.26f, 0.12f, 0.18f, 0.12f)
            });

            WriteObj("SubmarinePeriscope", new[]
            {
                ("VaultSteel", 0f, 0.85f, 0f, 0.18f, 1.70f, 0.18f),
                ("BrassAccent", 0f, 1.55f, -0.16f, 0.22f, 0.22f, 0.34f),
                ("HoloCyan", 0f, 1.55f, -0.34f, 0.14f, 0.14f, 0.04f)
            });

            WriteObj("SpaceHoloConsole", new[]
            {
                ("VaultSteel", 0f, 0.52f, 0f, 1.25f, 0.96f, 0.65f),
                ("HoloCyan", 0f, 1.15f, -0.12f, 1.05f, 0.45f, 0.06f),
                ("LedIndicator", -0.38f, 0.78f, -0.34f, 0.24f, 0.10f, 0.04f)
            });

            WriteObj("CrystalCluster", new[]
            {
                ("HoloCyan", 0f, 0.55f, 0f, 0.26f, 1.05f, 0.26f),
                ("BookPurple", -0.22f, 0.38f, 0.10f, 0.18f, 0.72f, 0.18f),
                ("WireBlue", 0.22f, 0.34f, -0.08f, 0.16f, 0.64f, 0.16f)
            });

            WriteObj("ThroneChair", new[]
            {
                ("VelvetCurtain", 0f, 0.55f, 0f, 0.92f, 0.22f, 0.85f),
                ("GoldAccent", 0f, 1.35f, 0.35f, 0.92f, 1.75f, 0.18f),
                ("WoodDark", -0.44f, 0.38f, 0f, 0.12f, 0.76f, 0.80f),
                ("WoodDark", 0.44f, 0.38f, 0f, 0.12f, 0.76f, 0.80f)
            });

            WriteObj("ShipHelm", new[]
            {
                ("WoodPrimary", 0f, 0.65f, 0.12f, 0.34f, 1.25f, 0.34f),
                ("WoodDark", 0f, 1.18f, -0.12f, 0.82f, 0.82f, 0.08f),
                ("BrassAccent", 0f, 1.18f, -0.17f, 0.22f, 0.22f, 0.08f)
            });

            WriteObj("PharaohSarcophagus", new[]
            {
                ("MuseumSandstone", 0f, 0.45f, 0f, 0.95f, 0.82f, 1.85f),
                ("GoldAccent", 0f, 0.88f, 0f, 0.78f, 0.12f, 1.68f),
                ("WireBlue", 0f, 0.95f, -0.45f, 0.36f, 0.06f, 0.36f)
            });

            WriteObj("CyberServerRack", new[]
            {
                ("VaultSteel", 0f, 1.05f, 0f, 0.78f, 2.05f, 0.68f),
                ("HoloCyan", 0f, 1.45f, -0.35f, 0.56f, 0.22f, 0.04f),
                ("LedIndicator", 0f, 0.85f, -0.35f, 0.56f, 0.14f, 0.04f)
            });

            WriteObj("MazeWallSegment", new[]
            {
                ("MuseumSandstone", 0f, 0.65f, 0f, 1.15f, 1.25f, 0.24f),
                ("WoodDark", 0f, 1.28f, 0f, 1.18f, 0.08f, 0.28f)
            });

            WriteObj("RoyalVault100", new[]
            {
                ("VaultSteel", 0f, 1.15f, 0f, 1.85f, 2.25f, 0.72f),
                ("GoldAccent", 0f, 1.15f, -0.38f, 1.45f, 1.85f, 0.06f),
                ("HoloCyan", 0f, 1.95f, -0.40f, 0.72f, 0.22f, 0.05f)
            });

            GenerateBadge100Sprite();
            AssetDatabase.Refresh();
        }

        private static void WriteObj(string modelName, (string mat, float cx, float cy, float cz, float sx, float sy, float sz)[] parts)
        {
            string outPath = $"{ModelsDir}/{modelName}.obj";
            if (File.Exists(outPath)) return;

            var sb = new StringBuilder();
            sb.AppendLine($"# Generated Stage 71-100 Asset: {modelName}");
            int vOffset = 1;
            foreach (var p in parts)
            {
                sb.AppendLine($"g {modelName}_{p.mat}");
                sb.AppendLine($"usemtl {p.mat}");
                float hx = p.sx * 0.5f, hy = p.sy * 0.5f, hz = p.sz * 0.5f;
                Vector3[] v =
                {
                    new(p.cx - hx, p.cy - hy, p.cz - hz), new(p.cx + hx, p.cy - hy, p.cz - hz),
                    new(p.cx + hx, p.cy + hy, p.cz - hz), new(p.cx - hx, p.cy + hy, p.cz - hz),
                    new(p.cx - hx, p.cy - hy, p.cz + hz), new(p.cx + hx, p.cy - hy, p.cz + hz),
                    new(p.cx + hx, p.cy + hy, p.cz + hz), new(p.cx - hx, p.cy + hy, p.cz + hz)
                };
                for (int i = 0; i < 8; i++)
                    sb.AppendLine($"v {v[i].x:F4} {v[i].y:F4} {v[i].z:F4}");

                int[,] faces =
                {
                    { 0, 2, 1 }, { 0, 3, 2 },
                    { 5, 7, 4 }, { 5, 6, 7 },
                    { 4, 3, 0 }, { 4, 7, 3 },
                    { 1, 6, 5 }, { 1, 2, 6 },
                    { 3, 6, 2 }, { 3, 7, 6 },
                    { 4, 1, 5 }, { 4, 0, 1 }
                };
                for (int f = 0; f < 12; f++)
                    sb.AppendLine($"f {vOffset + faces[f, 0]} {vOffset + faces[f, 1]} {vOffset + faces[f, 2]}");
                vOffset += 8;
            }
            File.WriteAllText(outPath, sb.ToString(), Encoding.UTF8);
        }

        private static void GenerateBadge100Sprite()
        {
            string iconPath = $"{IconsDir}/icon_badge_100.png";
            if (File.Exists(iconPath)) return;

            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var center = new Vector2(size * 0.5f, size * 0.5f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), center);
                    Color c = Color.clear;
                    if (d <= 58f)
                        c = d >= 50f ? Palette.BrassHighlight : (d >= 44f ? Palette.CyberNeon : (d >= 36f ? Palette.ObsidianBg : Palette.GoldAccent));
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            File.WriteAllBytes(iconPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }
}
