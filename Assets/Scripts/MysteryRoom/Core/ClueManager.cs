using System;
using System.Collections.Generic;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Evaluates live puzzle progress in the active room and handles 100-coin clue purchases
    /// for all stages (1-70), including 3-level graduated hints on Stages 41-70.
    /// </summary>
    public class ClueManager : MonoBehaviour
    {
        public const string InsufficientCoinsMessage = "Not Enough Coins! Complete more stages to earn coins.";

        public static ClueManager Instance { get; private set; }

        public event Action<int, string> OnCluePurchased; // (stageId, evaluatedClueText)

        private readonly Dictionary<int, int> stageHintTiers = new Dictionary<int, int>();
        private bool isPurchaseInFlight;

        public void ClearAllClueCache() => stageHintTiers.Clear();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>
        /// Attempts to purchase one smart progress-aware clue for the specified stage for 100 coins.
        /// Guarded against rapid double-clicks.
        /// </summary>
        public bool OnCluePurchasedRequest(int stageId, out string clueText, out string errorMessage)
        {
            clueText = null;
            errorMessage = null;

            if (isPurchaseInFlight)
            {
                errorMessage = "Processing purchase...";
                return false;
            }

            isPurchaseInFlight = true;
            try
            {
                CoinManager coins = CoinManager.Instance;
                if (coins == null || !coins.CanAffordClue())
                {
                    AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                    errorMessage = InsufficientCoinsMessage;
                    return false;
                }

                string evaluated = EvaluateSmartClue(stageId);
                if (!coins.TrySpendForClue(stageId, evaluated))
                {
                    AudioManager.Instance?.PlaySfx(SfxType.WrongAction);
                    errorMessage = InsufficientCoinsMessage;
                    return false;
                }

                StageManager.Instance?.RequestHint();
                clueText = evaluated;
                OnCluePurchased?.Invoke(stageId, clueText);
                return true;
            }
            finally
            {
                isPurchaseInFlight = false;
            }
        }

        /// <summary>
        /// Inspects current player/scene puzzle progress and returns ONLY the next incomplete step
        /// or missing key location (or exact password for unlocked password locks).
        /// </summary>
        public string EvaluateSmartClue(int stageId)
        {
            InventoryManager inv = InventoryManager.Instance;
            StageManager stage = StageManager.Instance;
            StageConfig cfg = stage != null ? stage.Config : null;
            int activeStage = stageId > 0 ? stageId : (cfg != null ? cfg.stageNumber : 1);

            switch (activeStage)
            {
                case 1:
                    if (inv == null || !inv.HasKey("key_stage1_vase"))
                        return "Look closely behind the flower vase on the wooden table to find the Brass Parlor Key.";
                    if (!AreAllKeyholesUnlocked())
                        return "Select the Brass Parlor Key from your Inventory and insert it into the locker's top keyhole.";
                    return "The locker is unlocked!";

                case 2:
                    return BuildPasswordClue(cfg, "123456");

                case 3:
                    return EvaluateStage3Clue(inv);

                case 4:
                    MovableVase vase = FindAnyObjectByType<MovableVase>();
                    if (vase != null && !vase.HasMoved)
                        return "Approach the flower vase on the wooden table and move it aside to reveal what is hidden underneath.";
                    if (inv == null || !inv.HasKey("key_stage4_vase"))
                        return "Pick up the Golden Key revealed on the table where the flower vase was resting.";
                    if (!AreAllKeyholesUnlocked())
                        return "Select the Golden Key from your Inventory and insert it into the locker keyhole.";
                    return "The locker is unlocked!";

                case 5:
                    return BuildPasswordClue(cfg, "0835");

                case 6:
                    CeilingFanSpinner fan = FindAnyObjectByType<CeilingFanSpinner>();
                    if (fan != null && !fan.IsRunning)
                        return "Find the wall-mounted fan switch first and turn ON the ceiling fan.";
                    if (inv == null || !inv.HasKey("key_stage6_fan"))
                        return "Wait for the Golden Key to drop onto the wooden table, then pick it up.";
                    if (!AreAllKeyholesUnlocked())
                        return "Select the Golden Key from your Inventory and insert it into the locker keyhole.";
                    return "The locker is unlocked!";

                case 7:
                    return BuildPasswordClue(cfg, "9247");

                case 8:
                    return BuildPasswordClue(cfg, "5831");

                case 9:
                    WirePuzzleController wires = FindAnyObjectByType<WirePuzzleController>();
                    if (wires != null && !wires.IsPowerActivated)
                    {
                        int step = wires.ConnectedSequence.Count;
                        if (step == 0) return "Connect the green wire first on the electrical workbench.";
                        if (step == 1) return "Connect the red wire second on the electrical workbench.";
                        return "Connect the blue wire third to activate power for the locker keypad.";
                    }
                    return BuildPasswordClue(cfg, "2468");

                case 10:
                    return EvaluateStage10Clue(inv);

                case 11:
                    Stage11BookshelfController shelf11 = FindAnyObjectByType<Stage11BookshelfController>();
                    if (shelf11 != null && !shelf11.IsSolved)
                        return shelf11.GetNextWrongStepHint();
                    if (inv == null || !inv.HasKey("key_stage11_compartment"))
                        return "Check the hidden compartment revealed behind the slid-aside bookshelf to collect the Golden Key.";
                    if (!AreAllKeyholesUnlocked())
                        return "Select the Golden Key from your Inventory and insert it into the Stage 11 locker keyhole.";
                    return "The locker is unlocked!";

                case 12:
                    Stage12ShadowController shadow12 = FindAnyObjectByType<Stage12ShadowController>();
                    if (shadow12 != null)
                    {
                        if (!shadow12.IsFlashlightCollected)
                            return "Look near the side desk/cabinet to find and collect the Flashlight.";
                        if (!shadow12.IsFlashlightOn)
                            return "Switch ON your collected Flashlight using the Flashlight button to project shadows onto the wall.";
                        if (!shadow12.IsSolved)
                            return shadow12.GetNextArrangementHint();
                    }
                    PasswordLockController pass12 = FindAnyObjectByType<PasswordLockController>();
                    if (pass12 != null && pass12.IsUnlocked)
                        return "The locker password is already entered — open the locker!";
                    return BuildPasswordClue(cfg, "4826");

                case 13:
                    Stage13PipePuzzleController pipes13 = FindAnyObjectByType<Stage13PipePuzzleController>();
                    if (pipes13 != null && !pipes13.IsTankFull)
                        return pipes13.GetNextValveHint();
                    if (inv == null || !inv.HasKey("key_stage13_water"))
                        return "Collect the Golden Key now revealed inside the filled water container.";
                    if (!AreAllKeyholesUnlocked())
                        return "Use the collected Golden Key to unlock the Stage 13 locker.";
                    return "The locker is unlocked!";

                case 14:
                    Stage14LaserController laser14 = FindAnyObjectByType<Stage14LaserController>();
                    if (laser14 != null) return laser14.GetNextLaserHint();
                    return EvaluateGenericFallbackClue(cfg, inv);

                case 15:
                    Stage15ChessController chess15 = FindAnyObjectByType<Stage15ChessController>();
                    if (chess15 != null) return chess15.GetNextChessHint();
                    return EvaluateGenericFallbackClue(cfg, inv);

                case 16:
                    Stage16PianoController piano16 = FindAnyObjectByType<Stage16PianoController>();
                    if (piano16 != null) return piano16.GetNextMusicHint();
                    return EvaluateGenericFallbackClue(cfg, inv);

                case 17:
                    Stage17BalanceController bal17 = FindAnyObjectByType<Stage17BalanceController>();
                    if (bal17 != null) return bal17.GetNextBalanceHint();
                    return EvaluateGenericFallbackClue(cfg, inv);

                case 18:
                    Stage18MagneticMazeController maze18 = FindAnyObjectByType<Stage18MagneticMazeController>();
                    if (maze18 != null) return maze18.GetNextMazeHint();
                    return EvaluateGenericFallbackClue(cfg, inv);

                case 19:
                    Stage19TempleController temple19 = FindAnyObjectByType<Stage19TempleController>();
                    if (temple19 != null) return temple19.GetNextTempleHint();
                    return EvaluateGenericFallbackClue(cfg, inv);

                case 20:
                    Stage20SecurityController sec20 = FindAnyObjectByType<Stage20SecurityController>();
                    if (sec20 != null) return sec20.GetNextSecurityHint();
                    return BuildPasswordClue(cfg, "4729");

                case 21:
                    Stage21FloorTrapController trap21 = FindAnyObjectByType<Stage21FloorTrapController>();
                    return trap21 != null ? trap21.GetNextFloorHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 22:
                    Stage22TimeBombController bomb22 = FindAnyObjectByType<Stage22TimeBombController>();
                    return bomb22 != null ? bomb22.GetNextBombHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 23:
                    Stage23InvisibleInkController uv23 = FindAnyObjectByType<Stage23InvisibleInkController>();
                    return uv23 != null ? uv23.GetNextUvHint() : BuildPasswordClue(cfg, "7391");

                case 24:
                    Stage24RotatingRoomController rot24 = FindAnyObjectByType<Stage24RotatingRoomController>();
                    return rot24 != null ? rot24.GetNextRotationHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 25:
                    Stage25MirrorCloneController mir25 = FindAnyObjectByType<Stage25MirrorCloneController>();
                    return mir25 != null ? mir25.GetNextMirrorCloneHint() : BuildPasswordClue(cfg, "6419");

                case 26:
                    Stage26SoundDetectiveController snd26 = FindAnyObjectByType<Stage26SoundDetectiveController>();
                    return snd26 != null ? snd26.GetNextSoundHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 27:
                    Stage27ShadowManController sm27 = FindAnyObjectByType<Stage27ShadowManController>();
                    return sm27 != null ? sm27.GetNextShadowManHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 28:
                    Stage28ChemicalLabController chem28 = FindAnyObjectByType<Stage28ChemicalLabController>();
                    return chem28 != null ? chem28.GetNextChemHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 29:
                    Stage29TrainController train29 = FindAnyObjectByType<Stage29TrainController>();
                    return train29 != null ? train29.GetNextTrainHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 30:
                    Stage30GuardianController guard30 = FindAnyObjectByType<Stage30GuardianController>();
                    return guard30 != null ? guard30.GetNextGuardianHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 31:
                    Stage31TimeLoopController loop31 = FindAnyObjectByType<Stage31TimeLoopController>();
                    return loop31 != null ? loop31.GetNextTimeLoopHint() : BuildPasswordClue(cfg, "3852");

                case 32:
                    Stage32LaserCorridorController laser32 = FindAnyObjectByType<Stage32LaserCorridorController>();
                    return laser32 != null ? laser32.GetNextLaserMazeHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 33:
                    Stage33CraneController crane33 = FindAnyObjectByType<Stage33CraneController>();
                    return crane33 != null ? crane33.GetNextCraneHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 34:
                    Stage34PrisonController prison34 = FindAnyObjectByType<Stage34PrisonController>();
                    return prison34 != null ? prison34.GetNextPrisonHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 35:
                    Stage35UnderwaterController uw35 = FindAnyObjectByType<Stage35UnderwaterController>();
                    return uw35 != null ? uw35.GetNextUnderwaterHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 36:
                    Stage36HologramController holo36 = FindAnyObjectByType<Stage36HologramController>();
                    return holo36 != null ? holo36.GetNextHologramHint() : BuildPasswordClue(cfg, "6184");

                case 37:
                    Stage37CrimeBoardController crime37 = FindAnyObjectByType<Stage37CrimeBoardController>();
                    return crime37 != null ? crime37.GetNextCrimeHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 38:
                    Stage38GravityController grav38 = FindAnyObjectByType<Stage38GravityController>();
                    return grav38 != null ? grav38.GetNextGravityHint() : EvaluateGenericFallbackClue(cfg, inv);

                case 39:
                    Stage39MultiRoomController mr39 = FindAnyObjectByType<Stage39MultiRoomController>();
                    return mr39 != null ? mr39.GetNextMultiRoomHint() : BuildPasswordClue(cfg, "3974");

                case 40:
                    Stage40MansionController m40 = FindAnyObjectByType<Stage40MansionController>();
                    return m40 != null ? m40.GetNextMansionHint() : EvaluateGenericFallbackClue(cfg, inv);

                default:
                    if (activeStage >= 41)
                    {
                        int nextTier = stageHintTiers.TryGetValue(activeStage, out int t) ? ((t % 3) + 1) : 1;
                        stageHintTiers[activeStage] = nextTier;
                        return EvaluateGraduatedStageHint(activeStage, nextTier, cfg, inv);
                    }
                    return EvaluateGenericFallbackClue(cfg, inv);
            }
        }

        public string EvaluateGraduatedStageHint(int stageId, int level, StageConfig cfg = null, InventoryManager inv = null)
        {
            int clamped = Mathf.Clamp(level, 1, 3);
            foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (mb is IThreeLevelHintProvider provider)
                {
                    return $"[Hint {clamped}/3] {provider.GetGraduatedHint(clamped)}";
                }
            }
            return EvaluateGenericFallbackClue(cfg ?? (StageManager.Instance != null ? StageManager.Instance.Config : null), inv ?? InventoryManager.Instance);
        }

        private static string EvaluateStage3Clue(InventoryManager inv)
        {
            KeyholeController topKh = FindKeyholeById("top_keyhole");
            KeyholeController botKh = FindKeyholeById("bottom_keyhole");

            bool hasFanKey = inv != null && inv.HasKey("key_stage3_fan");
            bool hasShelfKey = inv != null && inv.HasKey("key_stage3_bookshelf");
            bool topUnlocked = topKh != null && topKh.IsUnlocked;
            bool botUnlocked = botKh != null && botKh.IsUnlocked;

            // Prioritize the first missing uncollected key — reveal ONLY one missing key at a time!
            if (!hasFanKey && !topUnlocked)
            {
                return "Look near the ceiling fan. You may find something useful there.";
            }
            if (!hasShelfKey && !botUnlocked)
            {
                return "Check the bookshelf carefully. Something may be hidden nearby.";
            }

            if (!topUnlocked && !botUnlocked)
            {
                return "Insert the Ceiling Fan Brass Key into the TOP keyhole and the Bookshelf Silver Key into the BOTTOM keyhole.";
            }
            if (!topUnlocked)
            {
                return "Select the Ceiling Fan Brass Key and insert it into the TOP keyhole of the locker.";
            }
            if (!botUnlocked)
            {
                return "Select the Bookshelf Silver Key and insert it into the BOTTOM keyhole of the locker.";
            }
            return "Both keyholes are unlocked!";
        }

        private static string EvaluateStage10Clue(InventoryManager inv)
        {
            CandleController candle = FindAnyObjectByType<CandleController>();
            IceBlockController ice = FindAnyObjectByType<IceBlockController>();

            bool hasMatchbox = inv != null && inv.HasKey(CandleController.MatchboxItemId);
            bool candleLit = candle != null && candle.IsLit;
            bool candleCarried = candle != null && candle.IsCarried;
            bool iceMelted = ice != null && ice.IsMelted;
            bool hasFinalKey = inv != null && inv.HasKey("key_stage10_final");

            if (!hasMatchbox && !candleLit)
            {
                return "First, find the matchbox on the frosted side bookshelf.";
            }
            if (!candleLit)
            {
                return "You need to light the candle before melting the ice. Interact with the wax candle on the table.";
            }
            if (!iceMelted)
            {
                if (!candleCarried)
                {
                    return "Pick up the lit candle and bring it close to the frozen ice block to melt it.";
                }
                return "Stand close to the frozen ice block with the lit candle until the ice finishes melting.";
            }
            if (!hasFinalKey)
            {
                return "The ice has melted! Manually collect the Golden Key from the table.";
            }
            if (!AreAllKeyholesUnlocked())
            {
                return "Select the Golden Key in your Inventory and unlock the Final Locker.";
            }
            return "The final locker is unlocked!";
        }

        private static string EvaluateGenericFallbackClue(StageConfig cfg, InventoryManager inv)
        {
            PasswordLockController pass = FindAnyObjectByType<PasswordLockController>();
            if ((cfg != null && cfg.puzzleType == PuzzleType.Password) || pass != null)
            {
                string fallbackCode = pass != null ? pass.ExpectedPassword : (cfg != null ? cfg.targetPassword : "");
                return BuildPasswordClue(cfg, fallbackCode);
            }

            if (cfg != null && cfg.requiredKeyIds != null)
            {
                for (int i = 0; i < cfg.requiredKeyIds.Length; i++)
                {
                    string reqId = cfg.requiredKeyIds[i];
                    if (inv == null || !inv.HasKey(reqId))
                    {
                        return !string.IsNullOrEmpty(cfg.hintText)
                            ? cfg.hintText
                            : $"Search the room carefully to find key '{reqId}'.";
                    }
                }
            }

            KeyholeController[] holes = FindObjectsByType<KeyholeController>(FindObjectsSortMode.None);
            for (int i = 0; i < holes.Length; i++)
            {
                if (!holes[i].IsUnlocked)
                {
                    return $"Select the matching key from your Inventory and insert it into the {holes[i].ObjectName}.";
                }
            }

            return cfg != null && !string.IsNullOrEmpty(cfg.hintText)
                ? cfg.hintText
                : "Inspect all objects in the room and interact with the locker.";
        }

        private static string BuildPasswordClue(StageConfig cfg, string fallbackPassword)
        {
            PasswordLockController pass = FindAnyObjectByType<PasswordLockController>();
            string code = pass != null && !string.IsNullOrEmpty(pass.ExpectedPassword)
                ? pass.ExpectedPassword
                : (cfg != null && !string.IsNullOrEmpty(cfg.targetPassword) ? cfg.targetPassword : fallbackPassword);
            return $"Your clue: The correct locker password is {code}.";
        }

        private static KeyholeController FindKeyholeById(string keyholeId)
        {
            KeyholeController[] all = FindObjectsByType<KeyholeController>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].KeyholeId == keyholeId) return all[i];
            }
            return null;
        }

        private static bool AreAllKeyholesUnlocked()
        {
            KeyholeController[] all = FindObjectsByType<KeyholeController>(FindObjectsSortMode.None);
            if (all.Length == 0) return false;
            for (int i = 0; i < all.Length; i++)
            {
                if (!all[i].IsUnlocked) return false;
            }
            return true;
        }
    }
}
