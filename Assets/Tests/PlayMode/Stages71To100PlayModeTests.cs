using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class Stages71To100PlayModeTests
    {
        private IEnumerator LoadAndAuditStage(int stageNum, int expectedKeyholes, bool resetSave = true)
        {
            string sceneName = $"Stage{stageNum}_Room";
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return null;
            yield return null;
            if (resetSave && SaveManager.Instance != null) SaveManager.Instance.ResetAllProgress();

            foreach (MeshRenderer mr in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                Material mat = mr.sharedMaterial;
                Assert.IsNotNull(mat, $"Null material in {sceneName} on {mr.gameObject.name}");
                Assert.AreNotEqual("Default-Material", mat.name, $"Default-Material on {mr.gameObject.name} in {sceneName}");
            }

            foreach (InteractiveObject io in Object.FindObjectsByType<InteractiveObject>(FindObjectsSortMode.None))
                Assert.IsNotNull(io.GetComponentInChildren<Collider>(), $"InteractiveObject '{io.name}' has no Collider in {sceneName}");

            var keyholes = Object.FindObjectsByType<KeyholeController>(FindObjectsSortMode.None);
            Assert.AreEqual(expectedKeyholes, keyholes.Length, $"Stage {stageNum} must display exactly {expectedKeyholes} keyholes!");
            Assert.IsNull(GameObject.Find("HintButton"), $"Free HintButton must not exist in {sceneName}");
            Assert.IsNull(GameObject.Find("StageIntroModal"), $"No intro instruction banner in {sceneName}");
            Assert.IsNotNull(Object.FindAnyObjectByType<SafeAreaFitter>(), $"SafeAreaFitter missing in {sceneName}");
            Assert.AreEqual(GameState.Playing, GameManager.Instance.CurrentState);

            ClueManager.Instance.ClearAllClueCache();
            string h1 = ClueManager.Instance.EvaluateSmartClue(stageNum);
            string h2 = ClueManager.Instance.EvaluateSmartClue(stageNum);
            string h3 = ClueManager.Instance.EvaluateSmartClue(stageNum);
            Assert.IsTrue(h1.StartsWith("[Hint 1/3]"), $"Expected [Hint 1/3] on stage {stageNum}, got: {h1}");
            Assert.IsTrue(h2.StartsWith("[Hint 2/3]"), $"Expected [Hint 2/3] on stage {stageNum}, got: {h2}");
            Assert.IsTrue(h3.StartsWith("[Hint 3/3]"), $"Expected [Hint 3/3] on stage {stageNum}, got: {h3}");
        }

        private IEnumerator CollectAndInsertAllStageKeys(int stageNum, int keyCount, string postCombo = null)
        {
            var allKeys = Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None);
            for (int k = 1; k <= keyCount; k++)
            {
                string kid = $"key_stage{stageNum}_k{k}";
                KeyItem ki = allKeys.FirstOrDefault(x => x.KeyId == kid);
                Assert.IsNotNull(ki, $"Missing KeyItem {kid} in Stage {stageNum}");
                Assert.IsTrue(ki.IsRevealed, $"Key {kid} must be revealed before collecting in Stage {stageNum}");
                ki.Interact(InteractionManager.Instance);
                Assert.IsTrue(InventoryManager.Instance.HasKey(kid), $"Inventory failed to collect {kid}");
            }

            var keyholes = Object.FindObjectsByType<KeyholeController>(FindObjectsSortMode.None);
            // Wrong-key validation on Keyhole #1 using Key #2
            if (keyCount >= 2)
            {
                var hole1 = keyholes.First(h => h.RequiredKeyId == $"key_stage{stageNum}_k1");
                Assert.IsFalse(hole1.TryInsertKeyById($"key_stage{stageNum}_k2"), $"Stage {stageNum} must reject wrong key in keyhole 1");
            }

            int coinsBefore = CoinManager.Instance.Balance;
            for (int k = 1; k <= keyCount; k++)
            {
                string kid = $"key_stage{stageNum}_k{k}";
                var kh = keyholes.First(h => h.RequiredKeyId == kid);
                Assert.IsTrue(kh.TryInsertKeyById(kid), $"Valid key {kid} failed to insert in Stage {stageNum}");
            }

            // Wait for 0.65s key insertion animation
            yield return new WaitForSeconds(0.85f);

            if (!string.IsNullOrEmpty(postCombo))
            {
                var kp = Object.FindAnyObjectByType<PasswordLockController>();
                Assert.IsFalse(kp.SubmitPassword("0000", out _), $"Stage {stageNum} must reject wrong post-key combo");
                Assert.IsTrue(kp.SubmitPassword(postCombo, out _), $"Stage {stageNum} post-key combo {postCombo} must unlock");
            }

            float wait = 4.0f;
            while (!StageManager.Instance.IsStageCompleted && wait > 0f) { wait -= Time.unscaledDeltaTime; yield return null; }
            Assert.IsTrue(StageManager.Instance.IsStageCompleted, $"Stage {stageNum} did not complete!");
            yield return new WaitForSeconds(0.4f);

            Assert.AreEqual(coinsBefore + 50, CoinManager.Instance.Balance, $"Stage {stageNum} must award +50 coins");
            Assert.IsTrue(SaveManager.Instance.IsStageCompleted(stageNum));
            Assert.IsTrue(SaveManager.Instance.IsStageRewardClaimed(stageNum));
            if (stageNum < 100)
                Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(stageNum + 1), $"Stage {stageNum + 1} must unlock!");

            // Replay verification: empty locker & 0 extra coins
            yield return LoadAndAuditStage(stageNum, keyCount, resetSave: false);
            Assert.IsFalse(Object.FindAnyObjectByType<CoinRewardController>().IsCoinPileVisible, $"Stage {stageNum} replay locker must be empty!");
        }

        [UnityTest]
        public IEnumerator Stage71_DetectiveRoom_Passes()
        {
            yield return LoadAndAuditStage(71, 2);
            var ctrl = Object.FindAnyObjectByType<Stage71DetectiveController>();
            Assert.IsFalse(ctrl.ScanPhotoZone(0));
            Assert.IsTrue(ctrl.ScanPhotoZone(3));
            Assert.IsFalse(ctrl.InspectBook(3)); // blocked before drawer
            ctrl.OpenDeskDrawer();
            Assert.IsTrue(ctrl.InspectBook(3));
            Assert.IsTrue(ctrl.SetBoardSymbols(0, 1, 2));
            Assert.IsTrue(SaveManager.Instance.IsPuzzlePreviouslySolved(71, "board"));
            yield return CollectAndInsertAllStageKeys(71, 2);
        }

        [UnityTest]
        public IEnumerator Stage72_ShootingRoom_Passes()
        {
            yield return LoadAndAuditStage(72, 2);
            var ctrl = Object.FindAnyObjectByType<Stage72ShootingController>();
            Assert.IsFalse(ctrl.ShootTarget(9));
            Assert.IsTrue(ctrl.ShootTarget(4)); Assert.IsTrue(ctrl.ShootTarget(7)); Assert.IsTrue(ctrl.ShootTarget(9));
            Assert.IsFalse(ctrl.SearchStorage(3)); // blocked before box 2
            Assert.IsTrue(ctrl.SearchStorage(1));
            Assert.IsTrue(ctrl.SearchStorage(3));
            yield return CollectAndInsertAllStageKeys(72, 2);
        }

        [UnityTest]
        public IEnumerator Stage73_MadScientist_Passes()
        {
            yield return LoadAndAuditStage(73, 2);
            var ctrl = Object.FindAnyObjectByType<Stage73ScientistController>();
            Assert.IsFalse(ctrl.SubmitEquationsCode("1111"));
            Assert.IsTrue(ctrl.SubmitEquationsCode("5837"));
            foreach (var b in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).Where(x => x.KeyId.StartsWith("item_")))
                b.Interact(InteractionManager.Instance);
            Assert.IsFalse(ctrl.PourBottleIndex(1));
            Assert.IsTrue(ctrl.PourBottleIndex(2)); Assert.IsTrue(ctrl.PourBottleIndex(0)); Assert.IsTrue(ctrl.PourBottleIndex(1));
            yield return CollectAndInsertAllStageKeys(73, 2);
        }

        [UnityTest]
        public IEnumerator Stage74_TempleTrap_Passes()
        {
            yield return LoadAndAuditStage(74, 2);
            var ctrl = Object.FindAnyObjectByType<Stage74TempleTrapController>();
            Assert.IsFalse(ctrl.StepOnTile(5));
            for (int i = 0; i < 12; i++) Assert.IsTrue(ctrl.StepOnTile(Stage74TempleTrapController.SafeTileOrder[i]));
            Assert.IsFalse(ctrl.RotateStatue()); // 90
            Assert.IsTrue(ctrl.RotateStatue()); // 180
            yield return CollectAndInsertAllStageKeys(74, 2);
        }

        [UnityTest]
        public IEnumerator Stage75_PirateTreasure_Passes()
        {
            yield return LoadAndAuditStage(75, 2);
            var ctrl = Object.FindAnyObjectByType<Stage75PirateController>();
            Assert.IsFalse(ctrl.OpenLoosePlank());
            foreach (var m in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).Where(x => x.KeyId.StartsWith("item_")))
                m.Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.AssembleMap());
            Assert.IsTrue(ctrl.OpenLoosePlank());
            Assert.IsFalse(ctrl.FireCannonAtTarget(2));
            Assert.IsTrue(ctrl.FireCannonAtTarget(0)); Assert.IsTrue(ctrl.FireCannonAtTarget(1)); Assert.IsTrue(ctrl.FireCannonAtTarget(2));
            yield return CollectAndInsertAllStageKeys(75, 2);
        }

        [UnityTest]
        public IEnumerator Stage76_MagicianRoom_Passes()
        {
            yield return LoadAndAuditStage(76, 2);
            var ctrl = Object.FindAnyObjectByType<Stage76MagicianController>();
            ctrl.ShuffleCards();
            Assert.IsFalse(ctrl.GuessCardSlot(0));
            Assert.IsTrue(ctrl.GuessCardSlot(3));
            ctrl.InstantShuffleBoxesForTest();
            Assert.IsFalse(ctrl.PickMagicBox(0));
            Assert.IsTrue(ctrl.PickMagicBox(2));
            yield return CollectAndInsertAllStageKeys(76, 2);
        }

        [UnityTest]
        public IEnumerator Stage77_LastRailway_Passes()
        {
            yield return LoadAndAuditStage(77, 2);
            var ctrl = Object.FindAnyObjectByType<Stage77RailwayController>();
            ctrl.SetSignals(2, 1, 2, 0);
            Assert.IsTrue(ctrl.SignalSolved);
            Assert.IsFalse(ctrl.SelectTrainCar(28));
            Assert.IsTrue(ctrl.SelectTrainCar(30));
            yield return CollectAndInsertAllStageKeys(77, 2);
        }

        [UnityTest]
        public IEnumerator Stage78_MuseumHeist_Passes()
        {
            yield return LoadAndAuditStage(78, 2);
            var ctrl = Object.FindAnyObjectByType<Stage78MuseumHeistController>();
            ctrl.SetMirrorAngles(45, 135);
            Assert.IsTrue(ctrl.LaserSolved);
            Assert.IsFalse(ctrl.CertifyPainting(0));
            Assert.IsTrue(ctrl.CertifyPainting(1));
            yield return CollectAndInsertAllStageKeys(78, 2);
        }

        [UnityTest]
        public IEnumerator Stage79_SubmarineEscape_Passes()
        {
            yield return LoadAndAuditStage(79, 2);
            var ctrl = Object.FindAnyObjectByType<Stage79SubmarineController>();
            for (int p = 0; p < 4; p++) ctrl.RotatePipe(p);
            Assert.IsTrue(ctrl.PipeSolved);
            Assert.IsFalse(ctrl.SubmitEmergencyCode("0000"));
            Assert.IsTrue(ctrl.SubmitEmergencyCode("6524"));
            yield return CollectAndInsertAllStageKeys(79, 2);
        }

        [UnityTest]
        public IEnumerator Stage80_DoubleVault_Passes()
        {
            yield return LoadAndAuditStage(80, 2);
            var ctrl = Object.FindAnyObjectByType<Stage80DoubleVaultController>();
            Assert.IsTrue(ctrl.SubmitCalcPin("0945"));
            Assert.IsFalse(ctrl.MoveBall(0, 1)); // wall
            Assert.IsTrue(ctrl.MoveBall(1, 0)); Assert.IsTrue(ctrl.MoveBall(1, 0));
            Assert.IsTrue(ctrl.MoveBall(0, 1)); Assert.IsTrue(ctrl.MoveBall(0, 1));
            Assert.IsTrue(ctrl.MoveBall(1, 0)); Assert.IsTrue(ctrl.MoveBall(0, 1));
            Assert.IsTrue(ctrl.MazeSolved);
            yield return CollectAndInsertAllStageKeys(80, 2);
        }

        [UnityTest]
        public IEnumerator Stage81_ThreeHauntedDoors_Passes()
        {
            yield return LoadAndAuditStage(81, 3);
            var ctrl = Object.FindAnyObjectByType<Stage81HauntedController>();
            int[] order = { 2, 0, 4, 1, 3 };
            foreach (int c in order) Assert.IsTrue(ctrl.ExtinguishCandle(c));
            Assert.IsFalse(ctrl.OpenHauntedDoor(713));
            Assert.IsTrue(ctrl.OpenHauntedDoor(317));
            ctrl.AlignGhostForTest();
            Assert.IsTrue(ctrl.TriggerGhostSwitch());
            yield return CollectAndInsertAllStageKeys(81, 3);
        }

        [UnityTest]
        public IEnumerator Stage82_TargetMaster_Passes()
        {
            yield return LoadAndAuditStage(82, 3);
            var ctrl = Object.FindAnyObjectByType<Stage82TargetMasterController>();
            Assert.IsFalse(ctrl.ShootSymbol(1));
            Assert.IsTrue(ctrl.ShootSymbol(0));
            Assert.IsTrue(ctrl.ShootMathTarget(3)); Assert.IsTrue(ctrl.ShootMathTarget(6)); Assert.IsTrue(ctrl.ShootMathTarget(8));
            ctrl.RotateMirror(0); ctrl.RotateMirror(1);
            Assert.IsTrue(ctrl.LaserSolved);
            yield return CollectAndInsertAllStageKeys(82, 3);
        }

        [UnityTest]
        public IEnumerator Stage83_FourAncientClues_PostKeyCombo_Passes()
        {
            yield return LoadAndAuditStage(83, 3);
            var ctrl = Object.FindAnyObjectByType<Stage83ArchiveController>();
            ctrl.ReadScroll();
            Assert.IsTrue(ctrl.OpenFirstBox(725));
            Assert.IsTrue(ctrl.InspectBook4());
            ctrl.CycleStatuePose();
            Assert.IsTrue(ctrl.CycleStatuePose());
            yield return CollectAndInsertAllStageKeys(83, 3, Stage83ArchiveController.FinalVaultCode);
        }

        [UnityTest]
        public IEnumerator Stage84_KeyMaker_Passes()
        {
            yield return LoadAndAuditStage(84, 3);
            var ctrl = Object.FindAnyObjectByType<Stage84KeyMakerController>();
            ctrl.RotateFragment(0); ctrl.RotateFragment(0); ctrl.RotateFragment(0);
            ctrl.RotateFragment(1); ctrl.RotateFragment(1);
            ctrl.RotateFragment(2);
            Assert.IsTrue(ctrl.ShapeSolved);
            Assert.IsFalse(ctrl.PourMoltenMold());
            ctrl.StepTemperature(); ctrl.StepTemperature(); // 400 -> 700 -> 950
            Assert.IsTrue(ctrl.PourMoltenMold());
            Assert.IsTrue(ctrl.HammerZone(0)); Assert.IsTrue(ctrl.HammerZone(1)); Assert.IsTrue(ctrl.HammerZone(2));
            yield return CollectAndInsertAllStageKeys(84, 3);
        }

        [UnityTest]
        public IEnumerator Stage85_MathematicsLab_Passes()
        {
            yield return LoadAndAuditStage(85, 3);
            var ctrl = Object.FindAnyObjectByType<Stage85MathLabController>();
            Assert.IsTrue(ctrl.StepEquationAnswer(28));
            Assert.IsTrue(ctrl.StepSequenceAnswer(8));
            Assert.IsTrue(ctrl.CycleScaleTotal(18));
            yield return CollectAndInsertAllStageKeys(85, 3);
        }

        [UnityTest]
        public IEnumerator Stage86_MechanicalNightmare_Passes()
        {
            yield return LoadAndAuditStage(86, 3);
            var ctrl = Object.FindAnyObjectByType<Stage86MechanicalController>();
            foreach (var g in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).Where(x => x.KeyId.StartsWith("item_")))
                g.Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.InstallGear(0)); Assert.IsTrue(ctrl.InstallGear(1));
            Assert.IsTrue(ctrl.SortConveyorItem(0)); Assert.IsTrue(ctrl.SortConveyorItem(1));
            Assert.IsTrue(ctrl.PullTimedLever(0)); Assert.IsTrue(ctrl.PullTimedLever(1)); Assert.IsTrue(ctrl.PullTimedLever(2));
            yield return CollectAndInsertAllStageKeys(86, 3);
        }

        [UnityTest]
        public IEnumerator Stage87_CrazyCarnival_Passes()
        {
            yield return LoadAndAuditStage(87, 3);
            var ctrl = Object.FindAnyObjectByType<Stage87CarnivalController>();
            Assert.IsFalse(ctrl.ShootBalloon(2));
            Assert.IsTrue(ctrl.ShootBalloon(0)); Assert.IsTrue(ctrl.ShootBalloon(1));
            Assert.IsTrue(ctrl.TossRingOnPole(1)); Assert.IsTrue(ctrl.TossRingOnPole(2));
            ctrl.ForceWheelJackpotForTest();
            Assert.IsTrue(ctrl.StopPrizeWheel());
            yield return CollectAndInsertAllStageKeys(87, 3);
        }

        [UnityTest]
        public IEnumerator Stage88_SpaceMission_Passes()
        {
            yield return LoadAndAuditStage(88, 3);
            var ctrl = Object.FindAnyObjectByType<Stage88SpaceController>();
            Assert.IsTrue(ctrl.SelectPlanet(1)); Assert.IsTrue(ctrl.SelectPlanet(2)); Assert.IsTrue(ctrl.SelectPlanet(3));
            Assert.IsFalse(ctrl.AlignZeroGCores(1));
            Assert.IsTrue(ctrl.AlignZeroGCores(1));
            Assert.IsFalse(ctrl.RotateCircuit(0)); Assert.IsFalse(ctrl.RotateCircuit(1)); Assert.IsTrue(ctrl.RotateCircuit(2));
            yield return CollectAndInsertAllStageKeys(88, 3);
        }

        [UnityTest]
        public IEnumerator Stage89_CrystalMystery_Passes()
        {
            yield return LoadAndAuditStage(89, 3);
            var ctrl = Object.FindAnyObjectByType<Stage89CrystalController>();
            for (int c = 0; c < 4; c++) Assert.IsTrue(ctrl.TapColorCrystal(c));
            ctrl.RotatePrism(0); ctrl.RotatePrism(1);
            Assert.IsTrue(ctrl.TapSoundCrystal(0)); Assert.IsTrue(ctrl.TapSoundCrystal(2));
            Assert.IsTrue(ctrl.TapSoundCrystal(1)); Assert.IsTrue(ctrl.TapSoundCrystal(3));
            yield return CollectAndInsertAllStageKeys(89, 3);
        }

        [UnityTest]
        public IEnumerator Stage90_UltimatePrison_Passes()
        {
            yield return LoadAndAuditStage(90, 3);
            var ctrl = Object.FindAnyObjectByType<Stage90PrisonController>();
            Assert.IsTrue(ctrl.InspectCamera(1));
            Assert.IsTrue(ctrl.UnlockSecurityDrawer("9042"));
            ctrl.ForceSafeLaserForTest();
            for (int s = 0; s < 3; s++) Assert.IsTrue(ctrl.AdvanceLaserCorridor(s));
            yield return CollectAndInsertAllStageKeys(90, 3);
        }

        [UnityTest]
        public IEnumerator Stage91_KingsSecretCastle_Passes()
        {
            yield return LoadAndAuditStage(91, 4);
            var ctrl = Object.FindAnyObjectByType<Stage91CastleController>();
            Assert.IsTrue(ctrl.SolveRoyalChess());
            Assert.IsTrue(ctrl.InspectPainting(2));
            ctrl.SlideBlock(0); ctrl.SlideBlock(1); ctrl.SlideBlock(2);
            for (int j = 0; j < 4; j++) Assert.IsTrue(ctrl.SocketJewel(j));
            Assert.IsTrue(ctrl.AllSolved);
            yield return CollectAndInsertAllStageKeys(91, 4);
        }

        [UnityTest]
        public IEnumerator Stage92_CyberSecurityVault_Passes()
        {
            yield return LoadAndAuditStage(92, 3);
            var ctrl = Object.FindAnyObjectByType<Stage92CyberController>();
            Assert.IsTrue(ctrl.SubmitTerminalPassword("4815"));
            ctrl.ToggleCircuitNode(0); ctrl.ToggleCircuitNode(1); ctrl.ToggleCircuitNode(2);
            Assert.IsTrue(ctrl.ScanCameraFeed(2));
            yield return CollectAndInsertAllStageKeys(92, 3);
        }

        [UnityTest]
        public IEnumerator Stage93_GhostShipMystery_Passes()
        {
            yield return LoadAndAuditStage(93, 4);
            var ctrl = Object.FindAnyObjectByType<Stage93GhostShipController>();
            Assert.IsTrue(ctrl.PlotCoordinates());
            ctrl.TurnHelm(); ctrl.TurnHelm(); Assert.IsTrue(ctrl.TurnHelm()); // 270
            ctrl.ToggleValve(0); ctrl.ToggleValve(1); ctrl.ToggleValve(2);
            Assert.IsTrue(ctrl.PlaySeaNote(2)); Assert.IsTrue(ctrl.PlaySeaNote(0)); Assert.IsTrue(ctrl.PlaySeaNote(1));
            Assert.IsTrue(ctrl.AllSolved);
            yield return CollectAndInsertAllStageKeys(93, 4);
        }

        [UnityTest]
        public IEnumerator Stage94_PharaohsRevenge_Passes()
        {
            yield return LoadAndAuditStage(94, 3);
            var ctrl = Object.FindAnyObjectByType<Stage94PharaohController>();
            Assert.IsTrue(ctrl.BrushSand(1));
            Assert.IsTrue(ctrl.TapHieroglyph(0)); Assert.IsTrue(ctrl.TapHieroglyph(1)); Assert.IsTrue(ctrl.TapHieroglyph(2));
            ctrl.SlideBlock(0); ctrl.SlideBlock(1); ctrl.SlideBlock(2);
            yield return CollectAndInsertAllStageKeys(94, 3);
        }

        [UnityTest]
        public IEnumerator Stage95_CloneExperiment_Passes()
        {
            yield return LoadAndAuditStage(95, 4);
            var ctrl = Object.FindAnyObjectByType<Stage95CloneController>();
            for (int m = 0; m < 3; m++) Assert.IsTrue(ctrl.CopyShadowMove(m));
            Assert.IsTrue(ctrl.ToggleCloneSwitch(0)); Assert.IsTrue(ctrl.ToggleCloneSwitch(2)); Assert.IsTrue(ctrl.ToggleCloneSwitch(1));
            ctrl.StepSyncPod(0); ctrl.StepSyncPod(0); ctrl.StepSyncPod(1);
            Assert.IsTrue(ctrl.SearchStoragePod(2));
            Assert.IsTrue(ctrl.AllSolved);
            yield return CollectAndInsertAllStageKeys(95, 4);
        }

        [UnityTest]
        public IEnumerator Stage96_FourMasterLocks_Passes()
        {
            yield return LoadAndAuditStage(96, 4);
            var ctrl = Object.FindAnyObjectByType<Stage96MasterLocksController>();
            Assert.IsTrue(ctrl.SolveMath(52));
            Assert.IsTrue(ctrl.ShootTarget(10)); Assert.IsTrue(ctrl.ShootTarget(20)); Assert.IsTrue(ctrl.ShootTarget(30));
            Assert.IsTrue(ctrl.SearchCabinet(2));
            for (int c = 0; c < 4; c++) Assert.IsTrue(ctrl.InspectChainClue(c));
            Assert.IsTrue(ctrl.AllSolved);
            yield return CollectAndInsertAllStageKeys(96, 4);
        }

        [UnityTest]
        public IEnumerator Stage97_DeadlyMaze_Passes()
        {
            yield return LoadAndAuditStage(97, 3);
            var ctrl = Object.FindAnyObjectByType<Stage97MazeController>();
            ctrl.ForceWallOpenForTest();
            for (int g = 0; g < 3; g++) Assert.IsTrue(ctrl.AdvanceMazeGate(g));
            Assert.IsTrue(ctrl.StepTrapTile(0)); Assert.IsTrue(ctrl.StepTrapTile(2));
            Assert.IsTrue(ctrl.StepTrapTile(1)); Assert.IsTrue(ctrl.StepTrapTile(3));
            Assert.IsTrue(ctrl.FollowMirrorRoute(2));
            yield return CollectAndInsertAllStageKeys(97, 3);
        }

        [UnityTest]
        public IEnumerator Stage98_AlchemistsFinalTest_Passes()
        {
            yield return LoadAndAuditStage(98, 4);
            var ctrl = Object.FindAnyObjectByType<Stage98AlchemistController>();
            Assert.IsTrue(ctrl.StepScale(24));
            for (int p = 0; p < 4; p++) Assert.IsTrue(ctrl.PourLiquid(p));
            for (int r = 0; r < 3; r++) Assert.IsTrue(ctrl.TapRune(r));
            for (int rg = 0; rg < 4; rg++) ctrl.RotateRing(rg);
            Assert.IsTrue(ctrl.AllSolved);
            yield return CollectAndInsertAllStageKeys(98, 4);
        }

        [UnityTest]
        public IEnumerator Stage99_AIMastermind_Passes()
        {
            yield return LoadAndAuditStage(99, 4);
            var ctrl = Object.FindAnyObjectByType<Stage99AIMastermindController>();
            Assert.IsTrue(ctrl.EnterMemoryDigit(6)); Assert.IsTrue(ctrl.EnterMemoryDigit(2));
            Assert.IsTrue(ctrl.EnterMemoryDigit(9)); Assert.IsTrue(ctrl.EnterMemoryDigit(4));
            for (int h = 0; h < 3; h++) Assert.IsTrue(ctrl.ShootHoloTarget(h));
            ctrl.ToggleCircuitNode(0); ctrl.ToggleCircuitNode(1); ctrl.ToggleCircuitNode(2);
            for (int t = 0; t < 4; t++) Assert.IsTrue(ctrl.AccessTerminal(t));
            Assert.IsTrue(ctrl.AllSolved);
            yield return CollectAndInsertAllStageKeys(99, 4);
        }

        [UnityTest]
        public IEnumerator Stage100_TheUltimateEscape_And_LegendaryVictory100_Pass()
        {
            yield return LoadAndAuditStage(100, 4);
            var ctrl = Object.FindAnyObjectByType<Stage100UltimateController>();
            Assert.IsFalse(ctrl.SearchSecretObject(0));
            Assert.IsTrue(ctrl.SearchSecretObject(3));
            for (int c = 0; c < 4; c++) Assert.IsTrue(ctrl.InspectChainClue(c));
            Assert.IsTrue(ctrl.ShootFinalTarget(0)); Assert.IsTrue(ctrl.ShootFinalTarget(1));
            ctrl.RotateFinalMirror(0); ctrl.RotateFinalMirror(1);
            Assert.IsTrue(ctrl.SolveCombinedPuzzle("1947"));
            Assert.IsTrue(ctrl.AllKeysUnlocked);

            yield return CollectAndInsertAllStageKeys(100, 4, Stage100UltimateController.FinalMasterCombo);

            // Re-run completion to observe Stage 100 Final Legendary Victory Screen + MasterBadge100 + StageIcon_100
            yield return LoadAndAuditStage(100, 4, resetSave: false);
            var ctrl2 = Object.FindAnyObjectByType<Stage100UltimateController>();
            ctrl2.SearchSecretObject(3);
            for (int c = 0; c < 4; c++) ctrl2.InspectChainClue(c);
            ctrl2.ShootFinalTarget(0); ctrl2.ShootFinalTarget(1);
            ctrl2.RotateFinalMirror(0); ctrl2.RotateFinalMirror(1);
            ctrl2.SolveCombinedPuzzle("1947");
            foreach (var k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None)) k.Interact(InteractionManager.Instance);
            foreach (var kh in Object.FindObjectsByType<KeyholeController>(FindObjectsSortMode.None)) kh.TryInsertKeyById(kh.RequiredKeyId);
            yield return new WaitForSeconds(0.85f);
            Object.FindAnyObjectByType<PasswordLockController>().SubmitPassword(Stage100UltimateController.FinalMasterCombo, out _);

            float wait = 4.0f;
            while (!StageManager.Instance.IsStageCompleted && wait > 0f) { wait -= Time.unscaledDeltaTime; yield return null; }
            yield return new WaitForSeconds(1.1f);

            Assert.IsNotNull(GameObject.Find("FinalVictoryPanel"), "Stage 100 Final Victory Panel must appear!");
            Assert.IsNotNull(GameObject.Find("MasterBadge100"), "100-Stages Legendary Badge missing!");
            Assert.IsNotNull(GameObject.Find("StageIcon_100"), "All 100 Stage Stars must appear!");
        }
    }
}
