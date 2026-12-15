using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Single source of truth for the Mystery Room color palette across materials, lighting, and UI.
    /// </summary>
    public static class Palette
    {
        // UI Surfaces & Accents
        public static readonly Color ObsidianBg       = Hex("#12161F");
        public static readonly Color CharcoalCard     = Hex("#1C2230");
        public static readonly Color SlateSurface     = Hex("#283144");
        public static readonly Color BrassAccent      = Hex("#E5B34E");
        public static readonly Color BrassHighlight   = Hex("#F6CF7A");
        public static readonly Color IvoryText        = Hex("#F2ECE1");
        public static readonly Color PewterText       = Hex("#9AA3B2");
        public static readonly Color EmeraldSuccess   = Hex("#38B87C");
        public static readonly Color CrimsonAlert     = Hex("#DF5353");
        public static readonly Color ScrimOverlay     = new Color(0.071f, 0.086f, 0.122f, 0.78f);

        // Stage 1 - Warm Parlor
        public static readonly Color Stage1Floor      = Hex("#7D5636");
        public static readonly Color Stage1Wall       = Hex("#DFD3BE");
        public static readonly Color Stage1Trim       = Hex("#4F3420");
        public static readonly Color Stage1KeyLight   = Hex("#FFE8C8");

        // Stage 2 - Slate Vault
        public static readonly Color Stage2Floor      = Hex("#313946");
        public static readonly Color Stage2Wall       = Hex("#465666");
        public static readonly Color Stage2Trim       = Hex("#232A34");
        public static readonly Color Stage2KeyLight   = Hex("#D4E6FA");

        // Stage 3 - Mahogany Study
        public static readonly Color Stage3Floor      = Hex("#593224");
        public static readonly Color Stage3Wall       = Hex("#3F4A3C");
        public static readonly Color Stage3Trim       = Hex("#361E15");
        public static readonly Color Stage3KeyLight   = Hex("#FFDDB3");

        // Shared Props
        public static readonly Color WoodPrimary      = Hex("#6E472B");
        public static readonly Color WoodDark         = Hex("#3E2616");
        public static readonly Color LockerSteel      = Hex("#4C5868");
        public static readonly Color LockerTrim       = Hex("#2D3642");
        public static readonly Color LockerInterior   = Hex("#1A2029");
        public static readonly Color CeramicVase      = Hex("#3D6B7E");
        public static readonly Color CeramicCup       = Hex("#EAE0D0");
        public static readonly Color PaperNote        = Hex("#F4EBD2");
        public static readonly Color FoliageGreen     = Hex("#4D754A");
        public static readonly Color PetalCoral       = Hex("#D86B58");
        public static readonly Color PetalGold        = Hex("#E8BA4B");
        public static readonly Color KeyGold          = Hex("#E5B34E");
        public static readonly Color KeySilver        = Hex("#C5D3E3");
        public static readonly Color KeyBrass         = Hex("#CF8D46");
        public static readonly Color ShadowTint       = Hex("#1F2633");

        public static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;
        }
    }
}
