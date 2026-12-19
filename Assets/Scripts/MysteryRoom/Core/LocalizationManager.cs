using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum GameLanguage
    {
        English = 0,
        Tamil = 1
    }

    /// <summary>
    /// Central bilingual localization service (English / Tamil).
    /// Persists choice in PlayerPrefs and keeps English behavior untouched by default.
    /// </summary>
    public static class LocalizationManager
    {
        private const string PrefKey = "MysteryRoom_Language";

        public static GameLanguage CurrentLanguage { get; private set; }
        public static bool IsTamil => CurrentLanguage == GameLanguage.Tamil;
        public static event Action OnLanguageChanged;

        static LocalizationManager()
        {
            CurrentLanguage = (GameLanguage)PlayerPrefs.GetInt(PrefKey, (int)GameLanguage.English);
        }

        public static void SetLanguage(GameLanguage lang)
        {
            if (CurrentLanguage == lang) return;
            CurrentLanguage = lang;
            PlayerPrefs.SetInt(PrefKey, (int)lang);
            PlayerPrefs.Save();
            OnLanguageChanged?.Invoke();
        }

        public static void ToggleLanguage()
        {
            SetLanguage(IsTamil ? GameLanguage.English : GameLanguage.Tamil);
        }

        public static bool ContainsTamil(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c >= '\u0B80' && c <= '\u0BFF') return true;
            }
            return false;
        }

        public static string T(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            if (CurrentLanguage != GameLanguage.Tamil) return text;
            if (ContainsTamil(text)) return text;
            return TranslateToTamil(text);
        }

        private static string NormalizeKey(string s)
        {
            return Regex.Replace(s.Trim(), @"\s+", " ");
        }

        private static string TranslateToTamil(string raw)
        {
            string trimmed = raw.Trim();
            if (trimmed.Length == 0) return raw;

            // Never alter pure numeric codes, underscores, or short slot codes like "S1:-- | S2:-- | S3:--"
            if (Regex.IsMatch(trimmed, @"^[\d\s_\-\+\:\.\,\|\/°]+$")) return raw;

            // 1. Exact direct lookup (raw & normalized whitespace)
            if (ExactMap.TryGetValue(trimmed, out string exact)) return exact;
            string norm = NormalizeKey(trimmed);
            if (ExactMap.TryGetValue(norm, out string normHit)) return normHit;

            // 2. Rich-text wrapper preservation (e.g. "<color=#38B87C>[ SILHOUETTE MATCHED! ]</color>")
            Match richMatch = Regex.Match(trimmed, @"^(<color=[^>]+>)(.*?)(</color>)$", RegexOptions.Singleline);
            if (richMatch.Success)
            {
                return $"{richMatch.Groups[1].Value}{TranslateToTamil(richMatch.Groups[2].Value)}{richMatch.Groups[3].Value}";
            }

            // 3. Stage Select multiline title: "STAGE 12\nShadow Light"
            Match cardTitle = Regex.Match(trimmed, @"^STAGE\s+(\d+)\s*\n\s*(.+)$", RegexOptions.IgnoreCase);
            if (cardTitle.Success)
            {
                int num = int.Parse(cardTitle.Groups[1].Value);
                string sub = cardTitle.Groups[2].Value.Trim();
                string taSub = ExactMap.TryGetValue(sub, out string s) ? s : TranslateFragment(sub);
                return $"கட்டம் {num}\n{taSub}";
            }

            // 4. Stage Header: "Stage 12 - Shadow & Light"
            Match stageHdr = Regex.Match(trimmed, @"^Stage\s+(\d+)\s*[-–]\s*(.+)$", RegexOptions.IgnoreCase);
            if (stageHdr.Success)
            {
                int num = int.Parse(stageHdr.Groups[1].Value);
                string sub = stageHdr.Groups[2].Value.Trim();
                string taSub = ExactMap.TryGetValue(sub, out string s) ? s : TranslateFragment(sub);
                return $"கட்டம் {num} - {taSub}";
            }

            // 5. Common dynamic HUD / Modal / Prompt patterns
            Match m;

            m = Regex.Match(trimmed, @"^STAGES\s+(\d+)\s*[–\-]\s*(\d+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"கட்டங்கள் {m.Groups[1].Value} – {m.Groups[2].Value}";

            m = Regex.Match(trimmed, @"^STAGE\s+(\d+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"கட்டம் {m.Groups[1].Value}";

            m = Regex.Match(trimmed, @"^LOCKED\s*\(Stage\s+(\d+)\)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"பூட்டப்பட்டது (கட்டம் {m.Groups[1].Value})";

            m = Regex.Match(trimmed, @"^STAGE\s+(\d+)\s+COMPLETED!$", RegexOptions.IgnoreCase);
            if (m.Success) return $"கட்டம் {m.Groups[1].Value} முடிந்தது!";

            m = Regex.Match(trimmed, @"^NEXT:\s*STAGE\s+(\d+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"அடுத்து: கட்டம் {m.Groups[1].Value}";

            m = Regex.Match(trimmed, @"^\+(\d+)\s+GOLD COINS REWARDED!$", RegexOptions.IgnoreCase);
            if (m.Success) return $"+{m.Groups[1].Value} தங்க நாணயங்கள் கிடைத்தன!";

            m = Regex.Match(trimmed, @"^Stage\s+(\d+)\s+Cleared!\s+(Final\s+)?Stage\s+(\d+)\s+is\s+now\s+unlocked\.$", RegexOptions.IgnoreCase);
            if (m.Success)
            {
                string prefix = string.IsNullOrEmpty(m.Groups[2].Value) ? "கட்டம்" : "இறுதிக் கட்டம்";
                return $"கட்டம் {m.Groups[1].Value} முடிந்தது! {prefix} {m.Groups[3].Value} திறக்கப்பட்டது.";
            }

            m = Regex.Match(trimmed, @"^Clear Time:\s*(\d+:\d+)\s*\|\s*Hints Used:\s*(\d+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"நேரம்: {m.Groups[1].Value}   |   துப்புகள்: {m.Groups[2].Value}";

            m = Regex.Match(trimmed, @"^Cost:\s*(\d+)\s+Coins$", RegexOptions.IgnoreCase);
            if (m.Success) return $"விலை: {m.Groups[1].Value} நாணயங்கள்";

            m = Regex.Match(trimmed, @"^Your Balance:\s*(\d+)\s+Coins$", RegexOptions.IgnoreCase);
            if (m.Success) return $"உங்கள் இருப்பு: {m.Groups[1].Value} நாணயங்கள்";

            m = Regex.Match(trimmed, @"^CLUE\s*-\s*(\d+)\s+COINS$", RegexOptions.IgnoreCase);
            if (m.Success) return $"துப்பு - {m.Groups[1].Value} நாணயம்";

            m = Regex.Match(trimmed, @"^BUY CLUE\s*-\s*(\d+)\s+COINS$", RegexOptions.IgnoreCase);
            if (m.Success) return $"துப்பு வாங்கு - {m.Groups[1].Value} நாணயம்";

            m = Regex.Match(trimmed, @"^Completed Stages:\s*(\d+)\s*/\s*(\d+)\s*\nHighest Unlocked:\s*(.+)\nGold Coins:\s*(\d+)$", RegexOptions.IgnoreCase);
            if (m.Success)
                return $"முடித்த கட்டங்கள்: {m.Groups[1].Value} / {m.Groups[2].Value}\nதிறந்த கட்டம்: {TranslateToTamil(m.Groups[3].Value)}\nதங்க நாணயங்கள்: {m.Groups[4].Value}";

            m = Regex.Match(trimmed, @"^Total Gold Coins:\s*(\d+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"மொத்த தங்க நாணயங்கள்: {m.Groups[1].Value}";

            m = Regex.Match(trimmed, @"^Stages Completed:\s*(\d+)\s*/\s*(\d+)\s*\|\s*BADGE UNLOCKED:\s*LEGENDARY ESCAPE BADGE$", RegexOptions.IgnoreCase);
            if (m.Success) return $"முடித்த கட்டங்கள்: {m.Groups[1].Value} / {m.Groups[2].Value}   |   சிறப்புப் பதக்கம் திறக்கப்பட்டது!";

            // Clue / Hint prefixes
            m = Regex.Match(trimmed, @"^\[Hint\s+(\d+)/(\d+)\]\s*(.+)$", RegexOptions.Singleline);
            if (m.Success) return $"[துப்பு {m.Groups[1].Value}/{m.Groups[2].Value}] {TranslateToTamil(m.Groups[3].Value)}";

            m = Regex.Match(trimmed, @"^Hint:\s*(.+)$", RegexOptions.Singleline);
            if (m.Success) return $"துப்பு: {TranslateToTamil(m.Groups[1].Value)}";

            m = Regex.Match(trimmed, @"^Your clue:\s*The correct locker password is\s+([A-Za-z0-9\-]+)\.?$", RegexOptions.IgnoreCase);
            if (m.Success) return $"உங்கள் துப்பு: லாக்கரின் சரியான கடவுச்சொல் {m.Groups[1].Value}.";

            m = Regex.Match(trimmed, @"^Your clue:\s*(.+)$", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            if (m.Success) return $"உங்கள் துப்பு: {TranslateToTamil(m.Groups[1].Value)}";

            // Stage 12 specific dynamic lines
            m = Regex.Match(trimmed, @"^SHADOW SILHOUETTES MATCHED:\s*(\d+)\s*/\s*(\d+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"பொருந்திய நிழல்கள்: {m.Groups[1].Value} / {m.Groups[2].Value}";

            m = Regex.Match(trimmed, @"^SHADOW CODE REVEALED:\s*(\d+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"நிழல் குறியீடு: {m.Groups[1].Value}";

            m = Regex.Match(trimmed, @"^(.+)\nSlot:\s*([^\n|]+)\s*\|\s*Angle:\s*(\d+)°\n(.+)$", RegexOptions.Singleline);
            if (m.Success)
            {
                return $"{TranslateToTamil(m.Groups[1].Value)}\nஇடம்: {TranslateToTamil(m.Groups[2].Value.Trim())}   |   கோணம்: {m.Groups[3].Value}°\n{TranslateToTamil(m.Groups[4].Value.Trim())}";
            }

            m = Regex.Match(trimmed, @"^Align\s+(.+?)\s+onto slot #(\d+) and rotate until it matches the outline\.$", RegexOptions.IgnoreCase);
            if (m.Success) return $"{TranslateToTamil(m.Groups[1].Value)}-ஐ இடம் #{m.Groups[2].Value}-ல் வைத்து, நிழலுடன் பொருந்தும் வரை சுழற்றுங்கள்.";

            // Stage 46 specific dynamic lines
            m = Regex.Match(trimmed, @"^LOOM STITCHING\s*\|\s*Thread:\s*(.+)\nS1:([^\|]+)\|S2:([^\|]+)\|S3:(.+)$", RegexOptions.Singleline);
            if (m.Success)
            {
                string th = TranslateToTamil(m.Groups[1].Value.Trim());
                return $"தையல் வேலை | நூல்: {th}\nத1:{m.Groups[2].Value.Trim()} | த2:{m.Groups[3].Value.Trim()} | த3:{m.Groups[4].Value.Trim()}";
            }

            m = Regex.Match(trimmed, @"^EMBROIDERY COMPLETE\s*[—\-]\s*CODE:\s*(\d+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"தையல் முடிந்தது — குறியீடு: {m.Groups[1].Value}";

            m = Regex.Match(trimmed, @"^Thread Selected:\s*(.+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"தேர்ந்தெடுத்த நூல்: {TranslateToTamil(m.Groups[1].Value)}";

            m = Regex.Match(trimmed, @"^Slot\s+(\d+):\s*(.+?)\s*\((.+?)\)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"இடம் {m.Groups[1].Value}: {TranslateToTamil(m.Groups[2].Value)} ({TranslateToTamil(m.Groups[3].Value)})";

            m = Regex.Match(trimmed, @"^Embroidery Pattern Matched!\s*Revealed Code:\s*(\d+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"தையல் வடிவம் பொருந்தியது! குறியீடு: {m.Groups[1].Value}";

            m = Regex.Match(trimmed, @"^Set Slot #(\d+) to (.+?) \+ (.+?)\.$", RegexOptions.IgnoreCase);
            if (m.Success) return $"இடம் #{m.Groups[1].Value}-ஐ {TranslateToTamil(m.Groups[2].Value)} + {TranslateToTamil(m.Groups[3].Value)} ஆக அமைக்கவும்.";

            m = Regex.Match(trimmed, @"^Check Stitch Slot #(\d+):\s*(.+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"தையல் இடம் #{m.Groups[1].Value}-ஐச் சரிபார்க்கவும்: குறிப்புப் பதிவேட்டைப் பார்க்கவும்.";

            // Inventory label formats
            m = Regex.Match(trimmed, @"^(.+)\n<color=#38B87C>\[USED\]</color>$");
            if (m.Success) return $"{TranslateToTamil(m.Groups[1].Value)}\n<color=#38B87C>[பயன்படுத்தப்பட்டது]</color>";

            m = Regex.Match(trimmed, @"^(.+)\n<color=#12161F><b>SELECTED</b></color>$");
            if (m.Success) return $"{TranslateToTamil(m.Groups[1].Value)}\n<color=#12161F><b>தேர்ந்தெடுக்கப்பட்டது</b></color>";

            // Action labels ("INSPECT ...", "PICK UP ...", "OPEN ...", "ADJUST ...")
            m = Regex.Match(trimmed, @"^(INSPECT|Inspect)\s+(.+)$");
            if (m.Success) return $"{TranslateFragment(m.Groups[2].Value)} - பார்வையிடு";

            m = Regex.Match(trimmed, @"^(PICK UP|Pick Up)\s+(.+)$");
            if (m.Success) return $"{TranslateFragment(m.Groups[2].Value)} - எடு";

            m = Regex.Match(trimmed, @"^(OPEN|Open)\s+(.+)$");
            if (m.Success) return $"{TranslateFragment(m.Groups[2].Value)} - திற";

            m = Regex.Match(trimmed, @"^(ADJUST|Adjust)\s+(.+)$");
            if (m.Success) return $"{TranslateFragment(m.Groups[2].Value)} - சரிசெய்";

            m = Regex.Match(trimmed, @"^ROTATE\s+(\d+)°$", RegexOptions.IgnoreCase);
            if (m.Success) return $"சுழற்று {m.Groups[1].Value}°";

            m = Regex.Match(trimmed, @"^Connected:\s*(.+)$", RegexOptions.IgnoreCase);
            if (m.Success) return $"இணைக்கப்பட்டது: {TranslateFragment(m.Groups[1].Value)}";

            // 6. Phrase-level fallback for dynamic stage hints/instructions so Tamil players always get clear guidance
            return TranslateInstructionFallback(trimmed);
        }

        private static string TranslateFragment(string frag)
        {
            string t = frag.Trim();
            if (ExactMap.TryGetValue(t, out string hit)) return hit;
            string up = t.ToUpperInvariant();
            if (ExactMap.TryGetValue(up, out string upHit)) return upHit;
            return TranslateInstructionFallback(t);
        }

        private static string TranslateInstructionFallback(string text)
        {
            string s = text;
            foreach (var pair in PhraseReplacements)
            {
                s = Regex.Replace(s, @"\b" + Regex.Escape(pair.Key) + @"\b", pair.Value, RegexOptions.IgnoreCase);
            }
            return s;
        }

        private static readonly Dictionary<string, string> ExactMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Main Menu & Navigation
            { "MYSTERY ROOM\n<size=32><color=#F2ECE1>HIDDEN KEY & LOCKER PUZZLE</color></size>", "மர்ம அறை\n<size=30><color=#F2ECE1>மறைந்த சாவி & லாக்கர் புதிர்</color></size>" },
            { "PLAY", "விளையாடு" },
            { "SETTINGS", "அமைப்புகள்" },
            { "PROFILE", "சுயவிவரம்" },
            { "EXIT", "வெளியேறு" },
            { "BACK", "பின்செல்" },
            { "< PREV 10", "< முந்தைய 10" },
            { "NEXT 10 >", "அடுத்த 10 >" },
            { "TAP TO PLAY", "விளையாடத் தட்டவும்" },
            { "COMPLETED", "முடிந்தது" },

            // HUD & Buttons
            { "INTERACT", "தொடர்பு கொள்" },
            { "INVENTORY", "பொருட்கள்" },
            { "PAUSE", "இடைநிறுத்தம்" },
            { "Inventory Empty - Find Hidden Keys", "பொருட்கள் இல்லை - மறைந்த சாவிகளைக் கண்டறியவும்" },
            { "FLASHLIGHT: ON", "டார்ச்: ஆன்" },
            { "FLASHLIGHT: OFF", "டார்ச்: ஆஃப்" },
            { "INSPECT SILHOUETTES", "நிழல்களைப் பார்" },
            { "Find and collect the Flashlight first!", "முதலில் டார்ச் லைட்டைக் கண்டுபிடித்து எடுக்கவும்!" },
            { "FIND FLASHLIGHT ON LEFT TABLE", "இடது மேசையில் டார்ச்சைக் கண்டறியவும்" },
            { "TURN ON FLASHLIGHT (RIGHT BUTTON)", "டார்ச்சை ஆன் செய்யவும் (வலது பொத்தான்)" },
            { "Shadows matched! Wall reveals password: 4826", "நிழல்கள் பொருந்தின! சுவர் குறியீடு: 4826" },
            { "Shadows aligned! Wall code is 4826.", "நிழல்கள் பொருந்திவிட்டன! சுவர் குறியீடு 4826." },

            // Inspect, Keypad & Wire Panels
            { "CLOSE", "மூடு" },
            { "CANCEL", "ரத்து செய்" },
            { "DONE", "சரி" },
            { "LOCKER PASSWORD", "லாக்கர் கடவுச்சொல்" },
            { "CLR", "அழி" },
            { "DEL", "நீக்கு" },
            { "UNLOCK", "திற" },
            { "Incorrect Password. Try Again.", "தவறான கடவுச்சொல். மீண்டும் முயற்சிக்கவும்." },
            { "Incorrect Password! Check your clues and try again.", "தவறான கடவுச்சொல்! உங்கள் துப்புகளைச் சரிபார்த்து மீண்டும் முயற்சிக்கவும்." },
            { "Power is OFF! Activate power first.", "மின்சாரம் இல்லை! முதலில் மின்சாரத்தை இயக்கவும்." },
            { "ELECTRICAL WORKBENCH", "மின்சார வேலை மேசை" },
            { "Connected: None", "இணைப்பு: ஏதுமில்லை" },
            { "Connect wires in order", "வயர்களை வரிசையாக இணைக்கவும்" },
            { "Connect wires in order (1 → 2 → 3)", "வயர்களை வரிசையாக இணைக்கவும் (1 → 2 → 3)" },
            { "Connections reset. Select wire 1.", "இணைப்பு மீட்டமைக்கப்பட்டது. வயர் 1-ஐத் தேர்வு செய்யவும்." },
            { "GREEN WIRE", "பச்சை வயர்" },
            { "RED WIRE", "சிவப்பு வயர்" },
            { "BLUE WIRE", "நீல வயர்" },
            { "RESET", "மீட்டமை" },

            // Pause, Settings, Profile
            { "PAUSED", "இடைநிறுத்தப்பட்டது" },
            { "RESUME", "தொடர்" },
            { "RESTART STAGE", "மறுதொடக்கம்" },
            { "MAIN MENU", "முதன்மைப் பக்கம்" },
            { "Music Volume", "இசை ஒலி" },
            { "SFX Volume", "ஒலி விளைவு" },
            { "Look Sensitivity", "பார்வை வேகம்" },
            { "Language / மொழி", "மொழி / Language" },
            { "DETECTIVE PROFILE", "துப்பறிவாளர் விவரம்" },
            { "Detective", "துப்பறிவாளர்" },
            { "SYNC CLOUD", "கிளவுட் ஒத்திசைவு" },
            { "RESET SAVE", "சேமிப்பை அழி" },
            { "Local Save Active", "உள்ளூர் சேமிப்பு செயலில்" },
            { "Local Save Active (Add Firebase SDK + FIREBASE_ENABLED for Cloud Sync)", "உள்ளூர் சேமிப்பு செயலில் உள்ளது" },
            { "Progress reset. Stage 1 is unlocked.", "முன்னேற்றம் மீட்டமைக்கப்பட்டது. கட்டம் 1 திறக்கப்பட்டது." },

            // Clue Purchase & Result Modals
            { "CLUE AVAILABLE", "துப்பு கிடைக்கிறது" },
            { "CLUE UNLOCKED", "துப்பு திறக்கப்பட்டது" },
            { "Not Enough Coins! Complete more stages to earn coins.", "போதிய நாணயங்கள் இல்லை! மேலும் கட்டங்களை முடித்து நாணயம் பெறவும்." },
            { "Processing purchase...", "செயலாக்கப்படுகிறது..." },

            // Stage Completed & Final Victory
            { "STAGE COMPLETED!", "கட்டம் முடிந்தது!" },
            { "50 Coin Locker Reward Already Claimed (Replay)", "50 நாணய வெகுமதி ஏற்கனவே பெறப்பட்டது" },
            { "NEXT STAGE", "அடுத்த கட்டம்" },
            { "REPLAY", "மீண்டும் ஆடு" },
            { "MENU", "பட்டியல்" },
            { "CONGRATULATIONS!", "வாழ்த்துகள்!" },
            { "You Have Completed All 70 Stages!", "நீங்கள் அனைத்து 70 கட்டங்களையும் முடித்துவிட்டீர்கள்!" },
            { "REPLAY GAME", "மீண்டும் விளையாடு" },

            // Stage 12 & Stage 46 Labels
            { "Wooden Chair", "மர நாற்காலி" },
            { "Small Statue", "சிறிய சிலை" },
            { "Metal Relic", "உலோகச் சின்னம்" },
            { "Left (Chair)", "இடது (நாற்காலி)" },
            { "Center (Statue)", "நடு (சிலை)" },
            { "Right (Relic)", "வலது (சின்னம்)" },
            { "[ SILHOUETTE MATCHED! ]", "[ நிழல் பொருந்தியது! ]" },
            { "Swap slot & tap ROTATE 90° until shadow fits!", "இடம் மாற்றி & நிழல் பொருந்தும் வரை 90° சுழற்றுங்கள்!" },
            { "SWAP LEFT", "இடது மாற்று" },
            { "SWAP CENTER", "நடு மாற்று" },
            { "SWAP RIGHT", "வலது மாற்று" },
            { "ROTATE 90°", "90° சுழற்று" },
            { "FLASHLIGHT", "டார்ச்" },
            { "Crimson Red", "அடர் சிவப்பு" },
            { "Royal Gold", "தங்க நிறம்" },
            { "Cobalt Blue", "நீல நிறம்" },
            { "Horizontal", "கிடைமட்டம்" },
            { "Diagonal", "சாய்வு" },
            { "Vertical", "செங்குத்து" },
            { "RED", "சிவப்பு" },
            { "GOLD", "தங்கம்" },
            { "BLUE", "நீலம்" },
            { "None", "ஏதுமில்லை" },
            { "Pick a colored thread spool on the table or HUD first!", "முதலில் மேசை அல்லது திரையிலுள்ள வண்ண நூலைத் தேர்வு செய்யவும்!" },
            { "Read the tailor pattern sheet on the bench: three colored threads each need a unique stitch angle.", "மேசையிலுள்ள தையல் குறிப்புத் தாளைப் படிக்கவும்: மூன்று வண்ண நூல்களுக்கும் தனித்தனி தையல் கோணம் தேவை." },
            { "STITCH PATTERN SLOT #1", "தையல் இடம் #1" },
            { "STITCH PATTERN SLOT #2", "தையல் இடம் #2" },
            { "STITCH PATTERN SLOT #3", "தையல் இடம் #3" },

            // All 70 Stage Short Titles (used in Stage Select & Stage Header)
            { "Parlor Key", "வரவேற்பறை சாவி" },
            { "Single Key Parlor", "ஒற்றைச் சாவி அறை" },
            { "Password Vault", "கடவுச்சொல் பெட்டகம்" },
            { "Twin-Key Study", "இரட்டைச் சாவி அறை" },
            { "Vase Chamber", "பூந்தொட்டி அறை" },
            { "The Vase Chamber", "பூந்தொட்டி அறை" },
            { "Clock Secret", "கடிகார ரகசியம்" },
            { "Clock Secret Room", "கடிகார ரகசிய அறை" },
            { "Turn The Fan", "மின்விசிறி சுழற்று" },
            { "Turn The Fan Room", "மின்விசிறி அறை" },
            { "Book Order", "புத்தக வரிசை" },
            { "Book Order Library", "புத்தக வரிசை நூலகம்" },
            { "Mirror Code", "கண்ணாடி குறியீடு" },
            { "Mirror Password Room", "கண்ணாடி குறியீடு அறை" },
            { "Wire Lab", "வயர் ஆய்வகம்" },
            { "Wire Connection Lab", "வயர் இணைப்பு ஆய்வகம்" },
            { "Frozen Key", "உறைந்த சாவி" },
            { "Frozen Key Finale", "உறைந்த சாவி இறுதி" },
            { "Secret Shelf", "ரகசிய அலமாரி" },
            { "Secret Bookshelf", "ரகசிய புத்தக அலமாரி" },
            { "Shadow Light", "நிழலும் ஒளியும்" },
            { "Shadow & Light", "நிழலும் ஒளியும்" },
            { "Water Pipe", "தண்ணீர் குழாய்" },
            { "Water Pipe Utility", "தண்ணீர் குழாய் அறை" },
            { "Laser Mirror", "லேசர் கண்ணாடி" },
            { "Laser Mirror Lab", "லேசர் கண்ணாடி ஆய்வகம்" },
            { "Chess Room", "சதுரங்க அறை" },
            { "Chess Puzzle Room", "சதுரங்க புதிர் அறை" },
            { "Piano Room", "பியானோ அறை" },
            { "Music Sequence Room", "இசை வரிசை அறை" },
            { "Balance Scale", "தராசு எடை" },
            { "Weight Balance Room", "எடை சமநிலை அறை" },
            { "Magnetic Maze", "காந்தப் புதிர் வழி" },
            { "Symbol Temple", "சின்னக் கோவில்" },
            { "Ancient Symbol Temple", "பழங்கால சின்னக் கோவில்" },
            { "Security Finale", "பாதுகாப்பு இறுதி" },
            { "Security Room Finale", "பாதுகாப்பு அறை இறுதி" },
            { "Floor Trap", "தரைப் பொறி" },
            { "Moving Floor Trap", "நகரும் தரைப் பொறி" },
            { "Time Bomb", "நேர வெடிகுண்டு" },
            { "Time Bomb Puzzle", "நேர வெடிகுண்டு புதிர்" },
            { "Invisible Ink", "மறைந்த மை" },
            { "Invisible Ink Mystery", "மறைந்த மை மர்மம்" },
            { "Rotating Room", "சுழலும் அறை" },
            { "Mirror Clone", "கண்ணாடி பிம்பம்" },
            { "Mirror Clone Mystery", "கண்ணாடி பிம்ப மர்மம்" },
            { "Sound Clue", "ஒலித் துப்பு" },
            { "Sound Detective", "ஒலி துப்பறிவாளர்" },
            { "Shadow Man", "நிழல் மனிதன்" },
            { "Chemical Lab", "வேதியியல் ஆய்வகம்" },
            { "Train Escape", "ரயில் தப்பிப்பு" },
            { "Guardian", "காவலன்" },
            { "Ancient Guardian", "பழங்கால காவலன்" },
            { "Time Loop", "காலச் சுழற்சி" },
            { "Time Loop Room", "காலச் சுழற்சி அறை" },
            { "Laser Maze", "லேசர் புதிர் வழி" },
            { "Laser Security Maze", "லேசர் பாதுகாப்பு வழி" },
            { "Magnet Crane", "காந்த கிரேன்" },
            { "Magnetic Crane", "காந்த கிரேன்" },
            { "Prison Escape", "சிறை தப்பிப்பு" },
            { "Underwater", "நீருக்கடியில்" },
            { "Underwater Mystery", "நீருக்கடி மர்மம்" },
            { "Hologram", "ஹாலோகிராம்" },
            { "Hologram Puzzle", "ஹாலோகிராம் புதிர்" },
            { "Crime Scene", "குற்ற இடம்" },
            { "Detective Crime Scene", "துப்பறியும் குற்ற இடம்" },
            { "Gravity Switch", "புவியீர்ப்பு மாற்றம்" },
            { "Gravity Switch Room", "புவியீர்ப்பு அறை" },
            { "Multi-Room", "பல்-அறை" },
            { "Multi-Room Mystery", "பல்-அறை மர்மம்" },
            { "Mystery Mansion", "மர்ம மாளிகை" },
            { "Ultimate Mystery Mansion", "பெரும் மர்ம மாளிகை" },
            { "Old Museum", "பழைய அருங்காட்சியகம்" },
            { "The Forgotten Museum", "மறக்கப்பட்ட அருங்காட்சியகம்" },
            { "Puppet Stage", "பொம்மை மேடை" },
            { "The Puppet Master", "பொம்மையாட்டக்காரன்" },
            { "Clockmaker", "கடிகார வல்லுநர்" },
            { "Clockmaker's Workshop", "கடிகார வல்லுநர் பட்டறை" },
            { "Greenhouse", "பசுமை இல்லம்" },
            { "Secret Greenhouse", "ரகசிய பசுமை இல்லம்" },
            { "Post Office", "அஞ்சல் நிலையம்" },
            { "Postman's Secret", "தபால்காரரின் ரகசியம்" },
            { "Tailor Room", "தையல்காரர் அறை" },
            { "The Tailor's Secret", "தையல்காரரின் ரகசியம்" },
            { "Radio Code", "வானொலி குறியீடு" },
            { "Lost Transmission", "தொலைந்த சிக்னல்" },
            { "Toy Factory", "பொம்மை தொழிற்சாலை" },
            { "Broken Toy Factory", "உடைந்த பொம்மை ஆலை" },
            { "Art Gallery", "கலைக் கூடம்" },
            { "The Fake Masterpiece", "போலி ஓவியம்" },
            { "Bank Vault", "வங்கி பெட்டகம்" },
            { "Impossible Bank Vault", "மகா வங்கி பெட்டகம்" },
            { "Buried Temple", "புதைந்த கோவில்" },
            { "The Buried Temple", "புதைந்த கோவில்" },
            { "Frozen Secret", "உறைந்த ரகசியம்" },
            { "The Frozen Secret", "உறைந்த ரகசியம்" },
            { "Chessmaster", "சதுரங்க வல்லுநர்" },
            { "Chessmaster's Room", "சதுரங்க வல்லுநர் அறை" },
            { "Aquarium", "மீன் காட்சியகம்" },
            { "The Aquarium Keeper", "மீன் காட்சியகக் காவலன்" },
            { "Elevator", "மின்தூக்கி" },
            { "The Endless Elevator", "முடிவற்ற மின்தூக்கி" },
            { "Lighthouse", "கலங்கரை விளக்கம்" },
            { "The Last Lighthouse", "கடைசி கலங்கரை விளக்கம்" },
            { "Carnival", "திருவிழா" },
            { "Carnival of Lies", "பொய்களின் திருவிழா" },
            { "Blacksmith", "கொல்லன் உலை" },
            { "Blacksmith's Trial", "கொல்லன் சோதனை" },
            { "Rune Library", "எழுத்து நூலகம்" },
            { "Language of Secrets", "ரகசியங்களின் மொழி" },
            { "Factory Stop", "ஆலை நிறுத்தம்" },
            { "The Factory Shutdown", "தொழிற்சாலை நிறுத்தம்" },
            { "Portraits", "உருவப்படங்கள்" },
            { "The Living Portraits", "உயிருள்ள உருவப்படங்கள்" },
            { "Silent Cinema", "மௌன சினிமா" },
            { "The Silent Cinema", "மௌன சினிமா" },
            { "Alchemist", "ரசவாதி" },
            { "Alchemist's Balance", "ரசவாதியின் சமநிலை" },
            { "Mech Ocean", "இயந்திரக் கடல்" },
            { "Mechanical Ocean", "இயந்திரக் கடல்" },
            { "Final Verdict", "இறுதித் தீர்ப்பு" },
            { "The Final Verdict", "இறுதித் தீர்ப்பு" },
            { "Parallel Room", "இணை அறை" },
            { "The Parallel Room", "இணை அறை" },
            { "Cathedral", "பேராலயம்" },
            { "Cathedral of Codes", "குறியீடுகளின் பேராலயம்" },
            { "Collector", "சேகரிப்பாளர்" },
            { "Collector's Secret", "சேகரிப்பாளரின் ரகசியம்" },
            { "Locksmith", "பூட்டு வல்லுநர்" },
            { "The Master Locksmith", "தலைமை பூட்டு வல்லுநர்" },
            { "Origin Finale", "மூல ரகசிய இறுதி" },
            { "The Origin of Mystery", "மர்மத்தின் மூலம்" },

            // Common StageConfig Hints & Clues
            { "Look closely behind the flower vase on the wooden table to find the Brass Parlor Key.", "மர மேசையில் உள்ள பூந்தொட்டியின் பின்னால் பித்தளை சாவியைக் கண்டறியவும்." },
            { "Select the Brass Parlor Key from your Inventory and insert it into the locker's top keyhole.", "பொருட்களிலிருந்து பித்தளை சாவியைத் தேர்வு செய்து லாக்கரின் மேல் சாவித்துவாரத்தில் செருகவும்." },
            { "The locker is unlocked!", "லாக்கர் திறக்கப்பட்டது!" },
            { "Approach the flower vase on the wooden table and move it aside to reveal what is hidden underneath.", "மர மேசையில் உள்ள பூந்தொட்டியை நகர்த்தி அதன் அடியில் மறைந்திருப்பதைக் காணவும்." },
            { "Pick up the Golden Key revealed on the table where the flower vase was resting.", "பூந்தொட்டி இருந்த இடத்தில் வெளிப்பட்ட தங்கச் சாவியை எடுக்கவும்." },
            { "Select the Golden Key from your Inventory and insert it into the locker keyhole.", "பொருட்களிலிருந்து தங்கச் சாவியைத் தேர்வு செய்து லாக்கரில் செருகவும்." },
            { "Find the wall-mounted fan switch and turn ON the ceiling fan.", "சுவரில் உள்ள மின்விசிறி சுவிட்சைக் கண்டறிந்து ஆன் செய்யவும்." },
            { "Wait for the Golden Key to drop onto the wooden table, then pick it up.", "தங்கச் சாவி மர மேசையில் விழும் வரை காத்திருந்து அதை எடுக்கவும்." },
            { "Connect the green wire first on the electrical workbench.", "மின்சார வேலை மேசையில் முதலில் பச்சை வயரை இணைக்கவும்." },
            { "Connect the red wire second on the electrical workbench.", "இரண்டாவதாக சிவப்பு வயரை இணைக்கவும்." },
            { "Connect the blue wire third to activate power for the locker keypad.", "மூன்றாவதாக நீல வயரை இணைத்து லாக்கர் கீபேடிற்கு மின்சாரம் அளிக்கவும்." },
            { "Look near the side desk/cabinet to find and collect the Flashlight.", "பக்கவாட்டு மேசை/அலமாரி அருகே டார்ச்சைக் கண்டறிந்து எடுக்கவும்." },
            { "Switch ON your collected Flashlight using the Flashlight button to project shadows onto the wall.", "சுவரில் நிழலைக் காட்ட டார்ச் பொத்தானை அழுத்தி ஆன் செய்யவும்." },
            { "The locker password is already entered — open the locker!", "லாக்கர் கடவுச்சொல் ஏற்கனவே உள்ளது — லாக்கரைத் திறக்கவும்!" },
            { "Collect & switch ON the flashlight, then align the 3 objects to reveal the code.", "டார்ச்சை எடுத்து ஆன் செய்து, 3 பொருட்களையும் நிழலுடன் பொருத்தி குறியீட்டைப் பெறுங்கள்." },
            { "Stitch the pattern order to reveal code 6294.", "6294 குறியீட்டைப் பெற தையல் வரிசையைச் சரியாகப் பொருத்தவும்." },
            { "Inspect all objects in the room and interact with the locker.", "அறையில் உள்ள அனைத்துப் பொருட்களையும் ஆராய்ந்து லாக்கரைத் திறக்கவும்." },
            { "Enter 4-Digit Shadow Code", "4-இலக்க நிழல் குறியீட்டை உள்ளிடவும்" },
            { "Shine the flashlight on the wall to reveal code 4826.", "4826 குறியீட்டைக் காண டார்ச் ஒளியைச் சுவரில் அடிக்கவும்." },
            { "Left: Chair  |  Center: Statue  |  Right: Metal Relic. Turn ON your Flashlight and match each object to its shadow shape!", "இடது: நாற்காலி | நடு: சிலை | வலது: சின்னம். டார்ச்சை ஆன் செய்து ஒவ்வொரு பொருளையும் அதன் நிழலுடன் பொருத்தவும்!" },
            { "Check the folded clue note right beside the coffee cup on the table. Replace '_' in 123_56.", "மேசையில் காபி கோப்பை அருகே உள்ள மடித்த குறிப்பைப் பார்த்து 123_56-ல் '_' ஐ நிரப்பவும்." },
            { "First, find the matchbox on the frosted side bookshelf.", "முதலில் பக்கவாட்டு அலமாரியில் உள்ள தீப்பெட்டியைக் கண்டறியவும்." },
            { "You need to light the candle before melting the ice. Interact with the wax candle on the table.", "பனிக்கட்டியை உருக்க முதலில் மேசையிலுள்ள மெழுகுவர்த்தியை ஏற்றவும்." },
            { "Pick up the lit candle and bring it close to the frozen ice block to melt it.", "எரியும் மெழுகுவர்த்தியை எடுத்து பனிக்கட்டி அருகே கொண்டு சென்று உருக்கவும்." },
            { "Stand close to the frozen ice block with the lit candle until the ice finishes melting.", "பனிக்கட்டி முழுமையாக உருகும் வரை மெழுகுவர்த்தியுடன் அருகில் நிற்கவும்." },
            { "The ice has melted! Manually collect the Golden Key from the table.", "பனிக்கட்டி உருகிவிட்டது! மேசையிலிருந்து தங்கச் சாவியை எடுக்கவும்." },
            { "Select the Golden Key in your Inventory and unlock the Final Locker.", "பொருட்களிலிருந்து தங்கச் சாவியைத் தேர்வு செய்து இறுதி லாக்கரைத் திறக்கவும்." },
            { "The final locker is unlocked!", "இறுதி லாக்கர் திறக்கப்பட்டது!" },
            { "Both keyholes are unlocked!", "இரண்டு சாவித்துவாரங்களும் திறக்கப்பட்டன!" },
        };

        // Clean word/phrase replacements for any remaining dynamic instruction text across Stages 1-70
        private static readonly KeyValuePair<string, string>[] PhraseReplacements =
        {
            new KeyValuePair<string, string>("Select the", "தேர்வு செய்யவும்:"),
            new KeyValuePair<string, string>("from your Inventory", "உங்கள் பொருட்களிலிருந்து"),
            new KeyValuePair<string, string>("and insert it into the", "மற்றும் செருகவும்:"),
            new KeyValuePair<string, string>("to unlock the", "திறக்க"),
            new KeyValuePair<string, string>("Check the", "சரிபார்க்கவும்:"),
            new KeyValuePair<string, string>("Inspect the", "ஆராயவும்:"),
            new KeyValuePair<string, string>("Inspect", "ஆராய்"),
            new KeyValuePair<string, string>("Collect the", "எடுக்கவும்:"),
            new KeyValuePair<string, string>("Collect", "எடு"),
            new KeyValuePair<string, string>("Pick up the", "எடுக்கவும்:"),
            new KeyValuePair<string, string>("Activate the", "இயக்கவும்:"),
            new KeyValuePair<string, string>("Align the", "சீரமைக்கவும்:"),
            new KeyValuePair<string, string>("Rotate the", "சுழற்றவும்:"),
            new KeyValuePair<string, string>("Golden Key", "தங்கச் சாவி"),
            new KeyValuePair<string, string>("Brass Key", "பித்தளைச் சாவி"),
            new KeyValuePair<string, string>("Silver Key", "வெள்ளிச் சாவி"),
            new KeyValuePair<string, string>("Flashlight", "டார்ச் லைட்"),
            new KeyValuePair<string, string>("Locker", "லாக்கர்"),
            new KeyValuePair<string, string>("Keypad", "கீபேட்"),
            new KeyValuePair<string, string>("Password", "கடவுச்சொல்"),
            new KeyValuePair<string, string>("Unlocked", "திறக்கப்பட்டது"),
            new KeyValuePair<string, string>("Complete", "முடிந்தது"),
            new KeyValuePair<string, string>("Stage", "கட்டம்"),
            new KeyValuePair<string, string>("Code", "குறியீடு"),
            new KeyValuePair<string, string>("Clue", "துப்பு"),
            new KeyValuePair<string, string>("Coins", "நாணயங்கள்"),
            new KeyValuePair<string, string>("Match", "பொருத்து"),
            new KeyValuePair<string, string>("Thread", "நூல்"),
            new KeyValuePair<string, string>("Slot", "இடம்"),
            new KeyValuePair<string, string>("Left", "இடது"),
            new KeyValuePair<string, string>("Center", "நடு"),
            new KeyValuePair<string, string>("Right", "வலது"),
            new KeyValuePair<string, string>("Top", "மேல்"),
            new KeyValuePair<string, string>("Bottom", "கீழ்"),
        };
    }
}
