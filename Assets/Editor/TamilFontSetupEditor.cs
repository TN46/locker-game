using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace MysteryRoomPuzzle.Editor
{
    public static class TamilFontSetupEditor
    {
        private const string TamilTtfPath = "Assets/SourceFiles/Fonts/Nirmala.ttf";
        private const string TamilSdfPath = "Assets/SourceFiles/Fonts/Nirmala-Tamil SDF.asset";
        private const string PrimarySdfPath = "Assets/SourceFiles/Fonts/Inter-Variable SDF.asset";

        [MenuItem("MysteryRoom/Localization/Setup Tamil TMP Font Asset")]
        public static void SetupTamilFontAsset()
        {
            if (TMP_Settings.instance == null)
            {
                Debug.LogError("[TamilFontSetup] TMP_Settings.instance is null! Import TMP Essential Resources first.");
                return;
            }

            AssetDatabase.ImportAsset(TamilTtfPath, ImportAssetOptions.ForceUpdate);
            Font ttf = AssetDatabase.LoadAssetAtPath<Font>(TamilTtfPath);
            if (ttf == null)
            {
                Debug.LogError($"[TamilFontSetup] Could not load Tamil font at {TamilTtfPath}");
                return;
            }

            TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TamilSdfPath);
            if (existing != null)
            {
                AssetDatabase.DeleteAsset(TamilSdfPath);
            }

            TMP_FontAsset tamilFont = TMP_FontAsset.CreateFontAsset(
                ttf,
                64,
                6,
                GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                true
            );

            if (tamilFont == null)
            {
                Debug.LogError("[TamilFontSetup] TMP_FontAsset.CreateFontAsset returned null.");
                return;
            }

            tamilFont.name = "Nirmala-Tamil SDF";
            tamilFont.isMultiAtlasTexturesEnabled = true;

            AssetDatabase.CreateAsset(tamilFont, TamilSdfPath);

            if (tamilFont.atlasTextures != null)
            {
                for (int i = 0; i < tamilFont.atlasTextures.Length; i++)
                {
                    Texture2D tex = tamilFont.atlasTextures[i];
                    if (tex == null) continue;
                    tex.name = $"Nirmala-Tamil SDF Atlas {i}";
                    AssetDatabase.AddObjectToAsset(tex, tamilFont);
                    EditorUtility.SetDirty(tex);
                }
            }

            if (tamilFont.material != null)
            {
                tamilFont.material.name = "Nirmala-Tamil SDF Material";
                if (tamilFont.atlasTexture != null)
                {
                    tamilFont.material.mainTexture = tamilFont.atlasTexture;
                }
                AssetDatabase.AddObjectToAsset(tamilFont.material, tamilFont);
                EditorUtility.SetDirty(tamilFont.material);
            }

            EditorUtility.SetDirty(tamilFont);
            AssetDatabase.SaveAssets();

            // Register fallback on Inter-Variable SDF
            TMP_FontAsset primary = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PrimarySdfPath);
            if (primary != null)
            {
                if (primary.fallbackFontAssetTable == null)
                    primary.fallbackFontAssetTable = new List<TMP_FontAsset>();
                primary.fallbackFontAssetTable.RemoveAll(f => f == null || f == tamilFont);
                primary.fallbackFontAssetTable.Add(tamilFont);
                EditorUtility.SetDirty(primary);
            }

            // Register global fallback in TMP Settings (covers LiberationSans SDF and any other TMP font)
            var globalFallbacks = TMP_Settings.fallbackFontAssets;
            if (globalFallbacks != null)
            {
                globalFallbacks.RemoveAll(f => f == null || f == tamilFont);
                globalFallbacks.Add(tamilFont);
                EditorUtility.SetDirty(TMP_Settings.instance);
            }

            // Also ensure TMP default font asset fallback includes Tamil if distinct
            if (TMP_Settings.defaultFontAsset != null && TMP_Settings.defaultFontAsset != primary)
            {
                if (TMP_Settings.defaultFontAsset.fallbackFontAssetTable == null)
                    TMP_Settings.defaultFontAsset.fallbackFontAssetTable = new List<TMP_FontAsset>();
                TMP_Settings.defaultFontAsset.fallbackFontAssetTable.RemoveAll(f => f == null || f == tamilFont);
                TMP_Settings.defaultFontAsset.fallbackFontAssetTable.Add(tamilFont);
                EditorUtility.SetDirty(TMP_Settings.defaultFontAsset);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Verify sub-assets exist on disk
            Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(TamilSdfPath);
            bool hasMat = false;
            bool hasTex = false;
            foreach (Object o in subAssets)
            {
                if (o is Material) hasMat = true;
                if (o is Texture2D) hasTex = true;
            }
            Debug.Log($"[TamilFontSetup] Completed! SubAssets={subAssets.Length}, HasMaterial={hasMat}, HasAtlasTex={hasTex}");
        }
    }
}
