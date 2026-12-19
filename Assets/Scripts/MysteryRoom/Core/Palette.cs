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

        // Stage 4 - Walnut & Sandstone Chamber
        public static readonly Color Stage4Floor      = Hex("#664831");
        public static readonly Color Stage4Wall       = Hex("#CEC5B4");
        public static readonly Color Stage4Trim       = Hex("#342A24");
        public static readonly Color Stage4KeyLight   = Hex("#FFE5BE");

        // Stage 5 - Horology Brass Study
        public static readonly Color Stage5Floor      = Hex("#4C382A");
        public static readonly Color Stage5Wall       = Hex("#D4CBB8");
        public static readonly Color Stage5Trim       = Hex("#2C221C");
        public static readonly Color Stage5KeyLight   = Hex("#FFF0D4");

        // Stage 6 - Breeze Lounge
        public static readonly Color Stage6Floor      = Hex("#615347");
        public static readonly Color Stage6Wall       = Hex("#C5D0D6");
        public static readonly Color Stage6Trim       = Hex("#2F3A44");
        public static readonly Color Stage6KeyLight   = Hex("#E8F2FA");

        // Stage 7 - Grand Color Library
        public static readonly Color Stage7Floor      = Hex("#5B3423");
        public static readonly Color Stage7Wall       = Hex("#B59E82");
        public static readonly Color Stage7Trim       = Hex("#331D14");
        public static readonly Color Stage7KeyLight   = Hex("#FFE7C4");

        // Stage 8 - Mirror Parlor
        public static readonly Color Stage8Floor      = Hex("#352E38");
        public static readonly Color Stage8Wall       = Hex("#8C7D87");
        public static readonly Color Stage8Trim       = Hex("#221C24");
        public static readonly Color Stage8KeyLight   = Hex("#F0E4F5");

        // Stage 9 - Electronic Lab
        public static readonly Color Stage9Floor      = Hex("#28303B");
        public static readonly Color Stage9Wall       = Hex("#3B4856");
        public static readonly Color Stage9Trim       = Hex("#1A2028");
        public static readonly Color Stage9KeyLight   = Hex("#D8ECFF");

        // Stage 10 - Frozen Chamber
        public static readonly Color Stage10Floor     = Hex("#2A3B4C");
        public static readonly Color Stage10Wall      = Hex("#8FAFC4");
        public static readonly Color Stage10Trim      = Hex("#1D2C3A");
        public static readonly Color Stage10KeyLight  = Hex("#D4F0FF");

        // Stages 11-20 Room Palettes
        public static readonly Color Stage11Floor     = Hex("#4A2C22");
        public static readonly Color Stage11Wall      = Hex("#BFA889");
        public static readonly Color Stage11Trim      = Hex("#2E1912");
        public static readonly Color Stage11KeyLight  = Hex("#FFE6BF");

        public static readonly Color Stage12Floor     = Hex("#1E2028");
        public static readonly Color Stage12Wall      = Hex("#2E323D");
        public static readonly Color Stage12Trim      = Hex("#14161C");
        public static readonly Color Stage12KeyLight  = Hex("#7D8DA6");

        public static readonly Color Stage13Floor     = Hex("#364147");
        public static readonly Color Stage13Wall      = Hex("#5B707B");
        public static readonly Color Stage13Trim      = Hex("#222A2F");
        public static readonly Color Stage13KeyLight  = Hex("#D4EEFA");

        public static readonly Color Stage14Floor     = Hex("#1A222E");
        public static readonly Color Stage14Wall      = Hex("#2A3648");
        public static readonly Color Stage14Trim      = Hex("#0F151E");
        public static readonly Color Stage14KeyLight  = Hex("#CBE6FF");

        public static readonly Color Stage15Floor     = Hex("#4F3526");
        public static readonly Color Stage15Wall      = Hex("#D5C7B2");
        public static readonly Color Stage15Trim      = Hex("#2E1D14");
        public static readonly Color Stage15KeyLight  = Hex("#FFEAD0");

        public static readonly Color Stage16Floor     = Hex("#44242C");
        public static readonly Color Stage16Wall      = Hex("#CBB4A4");
        public static readonly Color Stage16Trim      = Hex("#28141A");
        public static readonly Color Stage16KeyLight  = Hex("#FFE3C8");

        public static readonly Color Stage17Floor     = Hex("#4C4339");
        public static readonly Color Stage17Wall      = Hex("#BEB4A2");
        public static readonly Color Stage17Trim      = Hex("#2A251F");
        public static readonly Color Stage17KeyLight  = Hex("#F7EBD5");

        public static readonly Color Stage18Floor     = Hex("#222B36");
        public static readonly Color Stage18Wall      = Hex("#3C4D61");
        public static readonly Color Stage18Trim      = Hex("#151C24");
        public static readonly Color Stage18KeyLight  = Hex("#D0E8FF");

        public static readonly Color Stage19Floor     = Hex("#5E4B35");
        public static readonly Color Stage19Wall      = Hex("#A68C69");
        public static readonly Color Stage19Trim      = Hex("#3A2D1E");
        public static readonly Color Stage19KeyLight  = Hex("#FFE0AA");

        public static readonly Color Stage20Floor     = Hex("#161C26");
        public static readonly Color Stage20Wall      = Hex("#263140");
        public static readonly Color Stage20Trim      = Hex("#0E131B");
        public static readonly Color Stage20KeyLight  = Hex("#BFE0FF");

        // Stages 21-40 Room & Puzzle Accents
        public static readonly Color UvViolet         = Hex("#9A4DFF");
        public static readonly Color HoloCyan         = new Color(0.28f, 0.88f, 1.0f, 0.56f);
        public static readonly Color DangerRed        = Hex("#E63B3B");
        public static readonly Color MansionGold      = Hex("#D4A13E");

        // Stage 7-20 Puzzle Accents
        public static readonly Color BookRed          = Hex("#B93B3B");
        public static readonly Color BookBlue         = Hex("#32679E");
        public static readonly Color BookGreen        = Hex("#38824F");
        public static readonly Color BookYellow       = Hex("#D6A732");
        public static readonly Color BookPurple       = Hex("#7D429E");
        public static readonly Color WireGreen        = Hex("#32C26B");
        public static readonly Color WireRed          = Hex("#D94545");
        public static readonly Color WireBlue         = Hex("#3D8BF2");
        public static readonly Color IceCrystal       = new Color(0.62f, 0.88f, 0.98f, 0.52f);
        public static readonly Color WaterBlue        = new Color(0.24f, 0.68f, 0.94f, 0.64f);
        public static readonly Color LaserRed         = Hex("#FF2E4C");
        public static readonly Color FlameOrange      = Hex("#FF9A36");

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
        public static readonly Color MutedSlate       = Hex("#4B5568");
        public static readonly Color GoldAccent       = Hex("#E5B34E");
        public static readonly Color SilverChrome     = Hex("#C5D3E3");

        // Stage 41-70 Theme Accents
        public static readonly Color MuseumSandstone  = Hex("#C9AE7E");
        public static readonly Color VelvetCurtain    = Hex("#7E2434");
        public static readonly Color GreenhouseMoss   = Hex("#3B6942");
        public static readonly Color PostOfficeTan    = Hex("#B59369");
        public static readonly Color VaultSteel       = Hex("#3B4554");
        public static readonly Color CinemaSepia      = Hex("#5B4330");
        public static readonly Color OceanTeal        = Hex("#257A8D");
        public static readonly Color CourtroomMahog   = Hex("#683226");
        public static readonly Color CathedralViolet  = Hex("#623F7B");
        public static readonly Color ParallelCyan     = Hex("#38D6EE");

        // Stage 71-100 Theme Accents
        public static readonly Color DetectiveAmber   = Hex("#C88A3B");
        public static readonly Color RangeSteel       = Hex("#424E5E");
        public static readonly Color LabEmerald       = Hex("#23B584");
        public static readonly Color TempleGold       = Hex("#D4A13E");
        public static readonly Color PirateRum        = Hex("#6E3D22");
        public static readonly Color MagicianPlum     = Hex("#5E2B7A");
        public static readonly Color RailwayRust      = Hex("#6B4230");
        public static readonly Color SubmarineNavy    = Hex("#1A4B6E");
        public static readonly Color CyberNeon        = Hex("#15E6CD");
        public static readonly Color PharaohSand      = Hex("#C99E54");
        public static readonly Color CrystalMagenta   = Hex("#D948BA");
        public static readonly Color CastleCrimson    = Hex("#7D2234");
        public static readonly Color OriginObsidian   = Hex("#241F36");

        public static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;
        }
    }
}
