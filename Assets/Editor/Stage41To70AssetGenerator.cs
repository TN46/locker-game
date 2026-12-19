using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MysteryRoomPuzzle.Editor
{
    public static class Stage41To70AssetGenerator
    {
        private const string ModelsDir = "Assets/Models/MysteryRoom";
        private const string IconsDir = "Assets/UI/Icons";

        public static void EnsureStage41To70Assets()
        {
            Directory.CreateDirectory(ModelsDir);
            Directory.CreateDirectory(IconsDir);

            WriteObjBoxModel("PuppetTheatre", new[]
            {
                ("WoodDark", 0f, 1.15f, 0f, 2.6f, 2.3f, 0.45f),
                ("VelvetCurtain", -1.12f, 1.25f, -0.22f, 0.36f, 2.0f, 0.12f),
                ("VelvetCurtain", 1.12f, 1.25f, -0.22f, 0.36f, 2.0f, 0.12f),
                ("BrassAccent", 0f, 2.22f, -0.24f, 2.68f, 0.18f, 0.16f)
            });

            WriteObjBoxModel("ConveyorTrack", new[]
            {
                ("LockerTrim", 0f, 0.42f, 0f, 3.2f, 0.16f, 0.72f),
                ("LockerSteel", -1.35f, 0.21f, 0f, 0.16f, 0.42f, 0.64f),
                ("LockerSteel", 1.35f, 0.21f, 0f, 0.16f, 0.42f, 0.64f),
                ("BrassAccent", 0f, 0.52f, 0f, 3.05f, 0.04f, 0.58f)
            });

            WriteObjBoxModel("BankVaultDoor", new[]
            {
                ("VaultSteel", 0f, 1.25f, 0f, 1.65f, 2.45f, 0.26f),
                ("BrassAccent", 0f, 1.25f, -0.16f, 0.64f, 0.64f, 0.08f),
                ("SilverChrome", 0.58f, 1.25f, -0.14f, 0.16f, 0.42f, 0.08f)
            });

            WriteObjBoxModel("CathedralWindow", new[]
            {
                ("WoodDark", 0f, 1.65f, 0f, 1.15f, 2.75f, 0.14f),
                ("HoloCyan", -0.24f, 1.65f, -0.02f, 0.38f, 2.35f, 0.04f),
                ("BrassAccent", 0.24f, 1.65f, -0.02f, 0.38f, 2.35f, 0.04f)
            });

            WriteObjBoxModel("RadioConsole", new[]
            {
                ("WoodDark", 0f, 0.52f, 0f, 1.15f, 0.96f, 0.55f),
                ("BrassAccent", -0.24f, 0.65f, -0.29f, 0.28f, 0.28f, 0.05f),
                ("LedIndicator", 0.24f, 0.68f, -0.29f, 0.36f, 0.18f, 0.05f)
            });

            WriteObjBoxModel("SandMound", new[]
            {
                ("MuseumSandstone", 0f, 0.12f, 0f, 0.95f, 0.24f, 0.95f),
                ("PaperNote", 0f, 0.26f, 0f, 0.62f, 0.12f, 0.62f)
            });

            WriteObjBoxModel("CinemaProjector", new[]
            {
                ("LockerTrim", 0f, 0.95f, 0f, 0.45f, 0.65f, 0.45f),
                ("BrassAccent", 0f, 1.42f, -0.15f, 0.38f, 0.34f, 0.52f),
                ("SilverChrome", 0.12f, 1.72f, 0.05f, 0.08f, 0.34f, 0.34f)
            });

            WriteObjBoxModel("SewingLoom", new[]
            {
                ("WoodPrimary", 0f, 0.65f, 0f, 1.15f, 0.95f, 0.62f),
                ("PaperNote", 0f, 0.72f, -0.02f, 0.85f, 0.06f, 0.48f),
                ("BookRed", -0.35f, 0.82f, -0.12f, 0.12f, 0.18f, 0.12f),
                ("BrassAccent", 0f, 0.82f, -0.12f, 0.12f, 0.18f, 0.12f),
                ("WireBlue", 0.35f, 0.82f, -0.12f, 0.12f, 0.18f, 0.12f)
            });

            WriteObjBoxModel("PlanterBed", new[]
            {
                ("WoodDark", 0f, 0.35f, 0f, 1.35f, 0.68f, 0.85f),
                ("GreenhouseMoss", 0f, 0.68f, 0f, 1.22f, 0.12f, 0.74f)
            });

            WriteObjBoxModel("PostMailbox", new[]
            {
                ("BookRed", 0f, 0.75f, 0f, 0.48f, 1.15f, 0.42f),
                ("BrassAccent", 0f, 1.05f, -0.22f, 0.36f, 0.14f, 0.04f)
            });

            GenerateBadge70Sprite();
            AssetDatabase.Refresh();
        }

        private static void WriteObjBoxModel(string modelName, (string mat, float cx, float cy, float cz, float sx, float sy, float sz)[] parts)
        {
            string outPath = $"{ModelsDir}/{modelName}.obj";
            if (File.Exists(outPath)) return;

            var sb = new StringBuilder();
            sb.AppendLine($"# Generated Stage 41-70 Asset: {modelName}");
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
                    { 0, 2, 1 }, { 0, 3, 2 }, // front
                    { 5, 7, 4 }, { 5, 6, 7 }, // back
                    { 4, 3, 0 }, { 4, 7, 3 }, // left
                    { 1, 6, 5 }, { 1, 2, 6 }, // right
                    { 3, 6, 2 }, { 3, 7, 6 }, // top
                    { 4, 1, 5 }, { 4, 0, 1 }  // bottom
                };
                for (int f = 0; f < 12; f++)
                    sb.AppendLine($"f {vOffset + faces[f, 0]} {vOffset + faces[f, 1]} {vOffset + faces[f, 2]}");
                vOffset += 8;
            }
            File.WriteAllText(outPath, sb.ToString(), Encoding.UTF8);
        }

        private static void GenerateBadge70Sprite()
        {
            string iconPath = $"{IconsDir}/icon_badge_70.png";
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
                    if (d <= 56f) c = d >= 48f ? Palette.BrassHighlight : (d >= 42f ? Palette.ObsidianBg : Palette.BrassAccent);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            File.WriteAllBytes(iconPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }
}
