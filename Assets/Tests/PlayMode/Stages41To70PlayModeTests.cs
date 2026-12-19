using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class Stages41To70PlayModeTests
    {
        private IEnumerator LoadAndAuditStage(int stageNum, bool resetSave = true)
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

            Assert.IsNull(GameObject.Find("HintButton"), $"Free HintButton must not exist in {sceneName}");
            Assert.IsNull(GameObject.Find("StageIntroModal"), $"No intro instruction banner in {sceneName}");
            Assert.IsNull(GameObject.Find("ObjectiveChecklistCard"), $"No objective checklist in {sceneName}");
            Assert.IsNotNull(Object.FindAnyObjectByType<SafeAreaFitter>(), $"SafeAreaFitter missing in {sceneName}");
            Assert.AreEqual(GameState.Playing, GameManager.Instance.CurrentState);

            // Verify 3-level graduated hints for Stages 41-70
            ClueManager.Instance.ClearAllClueCache();
            string h1 = ClueManager.Instance.EvaluateSmartClue(stageNum);
            string h2 = ClueManager.Instance.EvaluateSmartClue(stageNum);
            string h3 = ClueManager.Instance.EvaluateSmartClue(stageNum);
            Assert.IsTrue(h1.StartsWith("[Hint 1/3]"), $"Expected [Hint 1/3] in stage {stageNum}, got: {h1}");
            Assert.IsTrue(h2.StartsWith("[Hint 2/3]"), $"Expected [Hint 2/3] in stage {stageNum}, got: {h2}");
            Assert.IsTrue(h3.StartsWith("[Hint 3/3]"), $"Expected [Hint 3/3] in stage {stageNum}, got: {h3}");
        }

        private IEnumerator CompleteKeyOrExternalStageAndVerifyCoins(int stageNum, string keyId)
        {
            int coinsBefore = CoinManager.Instance.Balance;
            if (!string.IsNullOrEmpty(keyId)) InventoryManager.Instance.SelectKey(keyId);
            var kh = Object.FindAnyObjectByType<KeyholeController>();
            var locker = Object.FindAnyObjectByType<LockerController>();
            if (kh != null && !locker.IsExternalMechanismSolved)
                kh.Interact(InteractionManager.Instance);
            else
                locker.Interact(InteractionManager.Instance);

            float wait = 3.5f;
            while (!StageManager.Instance.IsStageCompleted && wait > 0f)
            {
                wait -= Time.unscaledDeltaTime;
                yield return null;
            }
            Assert.IsTrue(StageManager.Instance.IsStageCompleted, $"Stage {stageNum} did not complete!");
            yield return new WaitForSeconds(0.35f);

            Assert.AreEqual(coinsBefore + 50, CoinManager.Instance.Balance, $"Stage {stageNum} must award +50 coins");
            Assert.IsTrue(SaveManager.Instance.IsStageCompleted(stageNum));
            Assert.IsTrue(SaveManager.Instance.IsStageRewardClaimed(stageNum));
            if (stageNum < 70)
                Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(stageNum + 1), $"Stage {stageNum + 1} must unlock!");

            // Replay guard -> empty coin pile & 0 extra coins
            yield return LoadAndAuditStage(stageNum, resetSave: false);
            var reward = Object.FindAnyObjectByType<CoinRewardController>();
            Assert.IsFalse(reward.IsCoinPileVisible, $"Stage {stageNum} replay locker must be empty!");
        }

        private IEnumerator CompletePasswordStageAndVerifyCoins(int stageNum, string code)
        {
            int coinsBefore = CoinManager.Instance.Balance;
            var kp = Object.FindAnyObjectByType<PasswordLockController>();
            Assert.IsFalse(kp.SubmitPassword("0000", out _), $"Stage {stageNum} wrong password must fail");
            Assert.IsTrue(kp.SubmitPassword(code, out _), $"Stage {stageNum} password {code} must succeed");

            float wait = 3.5f;
            while (!StageManager.Instance.IsStageCompleted && wait > 0f)
            {
                wait -= Time.unscaledDeltaTime;
                yield return null;
            }
            Assert.IsTrue(StageManager.Instance.IsStageCompleted, $"Stage {stageNum} did not complete!");
            yield return new WaitForSeconds(0.35f);

            Assert.AreEqual(coinsBefore + 50, CoinManager.Instance.Balance, $"Stage {stageNum} must award +50 coins");
            Assert.IsTrue(SaveManager.Instance.IsStageCompleted(stageNum));
            if (stageNum < 70)
                Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(stageNum + 1), $"Stage {stageNum + 1} must unlock!");

            yield return LoadAndAuditStage(stageNum, resetSave: false);
            Assert.IsFalse(Object.FindAnyObjectByType<CoinRewardController>().IsCoinPileVisible, $"Stage {stageNum} replay locker must be empty!");
        }

        [UnityTest]
        public IEnumerator Stage41_ForgottenMuseum_Passes()
        {
            yield return LoadAndAuditStage(41);
            var ctrl = Object.FindAnyObjectByType<Stage41MuseumController>();
            var arts = Object.FindObjectsByType<Stage41MuseumArtifact>(FindObjectsSortMode.None).OrderBy(a => a.ChronoIndex).ToArray();
            Assert.IsFalse(ctrl.SelectArtifactForTimeline(arts[2])); // wrong order resets
            for (int i = 0; i < 5; i++) Assert.IsTrue(ctrl.SelectArtifactForTimeline(arts[i]));
            Assert.IsTrue(ctrl.IsSolved);
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(41, Stage41MuseumController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage42_PuppetMaster_Passes()
        {
            yield return LoadAndAuditStage(42);
            var ctrl = Object.FindAnyObjectByType<Stage42PuppetController>();
            // Initial heights {0,0,2}, Target {1,2,0}: pull L0 x1, L1 x2, L2 x1
            ctrl.PullLever(0);
            ctrl.PullLever(1); ctrl.PullLever(1);
            ctrl.PullLever(2);
            Assert.IsTrue(ctrl.IsSolved);
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(42, Stage42PuppetController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage43_ClockmakerWorkshop_Passes()
        {
            yield return LoadAndAuditStage(43);
            var ctrl = Object.FindAnyObjectByType<Stage43ClockworkController>();
            foreach (var k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None)) k.Interact(InteractionManager.Instance);
            // Initial currentDirs {-1, 1, -1}, Target {1, -1, 1}: install then flip each shaft once
            for (int i = 0; i < 3; i++)
            {
                ctrl.InteractShaft(i); // install
                ctrl.InteractShaft(i); // flip to target dir
            }
            Assert.IsTrue(ctrl.IsSolved);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(43, null);
        }

        [UnityTest]
        public IEnumerator Stage44_SecretGreenhouse_Passes()
        {
            yield return LoadAndAuditStage(44);
            var ctrl = Object.FindAnyObjectByType<Stage44GreenhouseController>();
            Assert.IsFalse(ctrl.ApplyCareStep(1)); // blocked before seed
            Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage44GreenhouseController.SeedId).Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.ApplyCareStep(0));
            Assert.IsTrue(ctrl.ApplyCareStep(1));
            Assert.IsTrue(ctrl.ApplyCareStep(2));
            Assert.IsTrue(ctrl.ApplyCareStep(3));
            Assert.IsTrue(ctrl.IsSolved);
            Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage44GreenhouseController.KeyId).Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(44, Stage44GreenhouseController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage45_PostmansSecret_Passes()
        {
            yield return LoadAndAuditStage(45);
            var ctrl = Object.FindAnyObjectByType<Stage45PostmanController>();
            foreach (var k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None)) k.Interact(InteractionManager.Instance);
            InventoryManager.Instance.SelectKey(Stage45PostmanController.LetterKeyIds[1]);
            Assert.IsFalse(ctrl.TryDeliverSelectedToMailbox(0)); // wrong match provides clue
            for (int i = 0; i < 3; i++)
            {
                InventoryManager.Instance.SelectKey(Stage45PostmanController.LetterKeyIds[i]);
                Assert.IsTrue(ctrl.TryDeliverSelectedToMailbox(i));
            }
            Assert.IsTrue(ctrl.IsSolved);
            yield return CompletePasswordStageAndVerifyCoins(45, Stage45PostmanController.PostCode);
        }

        [UnityTest]
        public IEnumerator Stage46_TailorsSecret_Passes()
        {
            yield return LoadAndAuditStage(46);
            var ctrl = Object.FindAnyObjectByType<Stage46TailorController>();
            Assert.IsFalse(ctrl.ApplyStitch(0, 0, 0));
            Assert.IsFalse(ctrl.ApplyStitch(1, 1, 1));
            Assert.IsTrue(ctrl.ApplyStitch(2, 2, 2));
            Assert.IsTrue(ctrl.IsSolved);
            yield return CompletePasswordStageAndVerifyCoins(46, Stage46TailorController.SafeCode);
        }

        [UnityTest]
        public IEnumerator Stage47_LostTransmission_Passes()
        {
            yield return LoadAndAuditStage(47);
            var ctrl = Object.FindAnyObjectByType<Stage47RadioController>();
            ctrl.SetPresetIndex(0); Assert.IsFalse(ctrl.LockCurrentFrequency());
            ctrl.SetPresetIndex(1); Assert.IsTrue(ctrl.LockCurrentFrequency());
            ctrl.SetPresetIndex(3); Assert.IsTrue(ctrl.LockCurrentFrequency());
            ctrl.SetPresetIndex(5); Assert.IsTrue(ctrl.LockCurrentFrequency());
            Assert.IsTrue(ctrl.IsSolved);
            yield return CompletePasswordStageAndVerifyCoins(47, Stage47RadioController.DecodedPasscode);
        }

        [UnityTest]
        public IEnumerator Stage48_BrokenToyFactory_Passes()
        {
            yield return LoadAndAuditStage(48);
            var ctrl = Object.FindAnyObjectByType<Stage48ToyFactoryController>();
            Assert.IsFalse(ctrl.TryAssembleToy());
            foreach (var k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).Where(x => x.KeyId != Stage48ToyFactoryController.KeyId))
                k.Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.TryAssembleToy());
            ctrl.ToggleDirection(); ctrl.ToggleSpeed();
            Assert.IsTrue(ctrl.KeyDelivered);
            Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage48ToyFactoryController.KeyId).Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(48, Stage48ToyFactoryController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage49_FakeMasterpiece_Passes()
        {
            yield return LoadAndAuditStage(49);
            var kp = Object.FindAnyObjectByType<PasswordLockController>();
            Assert.IsFalse(kp.SubmitPassword(Stage49GalleryController.SafeCode, out _)); // offline until certified
            var ctrl = Object.FindAnyObjectByType<Stage49GalleryController>();
            Assert.IsFalse(ctrl.CertifyPainting(0));
            Assert.IsTrue(ctrl.CertifyPainting(Stage49GalleryController.AuthenticIndex));
            Assert.IsTrue(ctrl.IsSolved);
            yield return CompletePasswordStageAndVerifyCoins(49, Stage49GalleryController.SafeCode);
        }

        [UnityTest]
        public IEnumerator Stage50_ImpossibleBankVault_Passes()
        {
            yield return LoadAndAuditStage(50);
            var kp = Object.FindAnyObjectByType<PasswordLockController>();
            Assert.IsFalse(kp.SubmitPassword(Stage50BankVaultController.MasterVaultCode, out _));
            var ctrl = Object.FindAnyObjectByType<Stage50BankVaultController>();
            ctrl.SetTumblerIndex(2); // 38
            ctrl.ToggleBreaker(0); ctrl.ToggleBreaker(2);
            Assert.IsTrue(ctrl.IsMasterArmed);
            yield return CompletePasswordStageAndVerifyCoins(50, Stage50BankVaultController.MasterVaultCode);
        }

        [UnityTest]
        public IEnumerator Stage51_BuriedTemple_Passes()
        {
            yield return LoadAndAuditStage(51);
            var ctrl = Object.FindAnyObjectByType<Stage51TempleSandController>();
            Assert.IsFalse(ctrl.BrushSandMound(0));
            Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage51TempleSandController.BrushId).Interact(InteractionManager.Instance);
            for (int i = 0; i < 4; i++) Assert.IsTrue(ctrl.BrushSandMound(i));
            for (int i = 0; i < 3; i++)
                Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage51TempleSandController.FragmentIds[i]).Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.ReconstructMap());
            Assert.IsFalse(ctrl.ExcavateTargetSpot(0));
            Assert.IsTrue(ctrl.ExcavateTargetSpot(Stage51TempleSandController.TargetSpotIndex));
            Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage51TempleSandController.KeyId).Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(51, Stage51TempleSandController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage52_FrozenSecret_Passes()
        {
            yield return LoadAndAuditStage(52);
            var ctrl = Object.FindAnyObjectByType<Stage52FrozenSecretController>();
            Assert.IsFalse(ctrl.AttemptMeltBlock(1));
            ctrl.SetHeaterLevel(2);
            Assert.IsFalse(ctrl.AttemptMeltBlock(1)); // wrong channel
            ctrl.ToggleChannel();
            Assert.IsTrue(ctrl.AttemptMeltBlock(1));
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(52, Stage52FrozenSecretController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage53_ChessmastersRoom_Passes()
        {
            yield return LoadAndAuditStage(53);
            var ctrl = Object.FindAnyObjectByType<Stage53ChessmasterController>();
            Assert.IsFalse(ctrl.PlayPieceMove(2));
            ctrl.ResetBoard();
            Assert.IsTrue(ctrl.PlayPieceMove(0));
            Assert.IsTrue(ctrl.PlayPieceMove(1));
            Assert.IsTrue(ctrl.IsSolved);
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(53, Stage53ChessmasterController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage54_AquariumKeeper_Passes()
        {
            yield return LoadAndAuditStage(54);
            var ctrl = Object.FindAnyObjectByType<Stage54AquariumController>();
            for (int i = 0; i < 3; i++)
                Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage54AquariumController.FoodIds[i]).Interact(InteractionManager.Instance);
            for (int i = 0; i < 3; i++)
            {
                InventoryManager.Instance.SelectKey(Stage54AquariumController.FoodIds[i]);
                Assert.IsTrue(ctrl.FeedTank(i));
            }
            ctrl.CycleValve(0); ctrl.CycleValve(1);
            ctrl.CycleValve(2); ctrl.CycleValve(2); // CLOSED->OPEN->DIVERT
            Assert.IsTrue(ctrl.IsSolved);
            Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage54AquariumController.KeyId).Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(54, Stage54AquariumController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage55_EndlessElevator_Passes()
        {
            yield return LoadAndAuditStage(55);
            var ctrl = Object.FindAnyObjectByType<Stage55ElevatorController>();
            Assert.IsFalse(ctrl.SelectFloor(-9));
            Assert.IsTrue(ctrl.SelectFloor(7));
            Assert.IsTrue(ctrl.SelectFloor(3));
            Assert.IsTrue(ctrl.SelectFloor(12));
            Assert.IsTrue(ctrl.SelectFloor(-9));
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(55, Stage55ElevatorController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage56_LastLighthouse_Passes()
        {
            yield return LoadAndAuditStage(56);
            var ctrl = Object.FindAnyObjectByType<Stage56LighthouseController>();
            Assert.IsFalse(ctrl.LockCoastalSignal());
            foreach (var k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None)) k.Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.InstallOptics());
            ctrl.SetAngle(45); Assert.IsTrue(ctrl.LockCoastalSignal());
            ctrl.SetAngle(135); Assert.IsTrue(ctrl.LockCoastalSignal());
            ctrl.SetAngle(180); Assert.IsTrue(ctrl.LockCoastalSignal());
            Assert.IsTrue(ctrl.IsSolved);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(56, null);
        }

        [UnityTest]
        public IEnumerator Stage57_CarnivalOfLies_Passes()
        {
            yield return LoadAndAuditStage(57);
            var ctrl = Object.FindAnyObjectByType<Stage57CarnivalController>();
            Assert.IsFalse(ctrl.SelectBooth(0));
            Assert.IsFalse(ctrl.SelectBooth(1));
            Assert.IsTrue(ctrl.SelectBooth(Stage57CarnivalController.TruthBoothIndex));
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(57, Stage57CarnivalController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage58_BlacksmithsTrial_Passes()
        {
            yield return LoadAndAuditStage(58);
            var ctrl = Object.FindAnyObjectByType<Stage58BlacksmithController>();
            foreach (var k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).Where(x => x.KeyId != Stage58BlacksmithController.KeyId))
                k.Interact(InteractionManager.Instance);
            Assert.IsFalse(ctrl.SmeltInFurnace()); // not hot
            ctrl.ToggleFurnaceHeat();
            Assert.IsTrue(ctrl.SmeltInFurnace());
            for (int i = 0; i < 3; i++) Assert.IsTrue(ctrl.HammerAnvil());
            Assert.IsTrue(ctrl.QuenchInWater());
            Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage58BlacksmithController.KeyId).Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(58, Stage58BlacksmithController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage59_LanguageOfSecrets_Passes()
        {
            yield return LoadAndAuditStage(59);
            var ctrl = Object.FindAnyObjectByType<Stage59LanguageController>();
            Assert.IsFalse(ctrl.ActivateInscription(0));
            Assert.IsTrue(ctrl.ActivateInscription(1)); // SUN
            Assert.IsTrue(ctrl.ActivateInscription(0)); // RISES
            Assert.IsTrue(ctrl.ActivateInscription(2)); // UNDER MOON
            Assert.IsTrue(ctrl.IsSolved);
            yield return CompletePasswordStageAndVerifyCoins(59, Stage59LanguageController.CipherCode);
        }

        [UnityTest]
        public IEnumerator Stage60_FactoryShutdown_Passes()
        {
            yield return LoadAndAuditStage(60);
            var ctrl = Object.FindAnyObjectByType<Stage60FactoryController>();
            Assert.IsFalse(ctrl.ShutdownMachine(0));
            ctrl.RouteCrateToPlate();
            Assert.IsFalse(ctrl.ShutdownMachine(2));
            Assert.IsTrue(ctrl.ShutdownMachine(0));
            Assert.IsTrue(ctrl.ShutdownMachine(1));
            Assert.IsTrue(ctrl.ShutdownMachine(2));
            Assert.IsTrue(ctrl.IsSolved);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(60, null);
        }

        [UnityTest]
        public IEnumerator Stage61_LivingPortraits_Passes()
        {
            yield return LoadAndAuditStage(61);
            var ctrl = Object.FindAnyObjectByType<Stage61PortraitsController>();
            for (int i = 0; i < 5; i++)
                Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage61PortraitsController.KeepsakeIds[i]).Interact(InteractionManager.Instance);
            for (int i = 0; i < 5; i++)
            {
                InventoryManager.Instance.SelectKey(Stage61PortraitsController.KeepsakeIds[i]);
                Assert.IsTrue(ctrl.TryOfferToPortrait(i));
            }
            Assert.IsTrue(ctrl.IsSolved);
            Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage61PortraitsController.KeyId).Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(61, Stage61PortraitsController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage62_SilentCinema_Passes()
        {
            yield return LoadAndAuditStage(62);
            var ctrl = Object.FindAnyObjectByType<Stage62CinemaController>();
            for (int i = 0; i < 4; i++)
                Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage62CinemaController.ReelIds[i]).Interact(InteractionManager.Instance);
            Assert.IsFalse(ctrl.LoadNextReel(2));
            for (int i = 0; i < 4; i++) Assert.IsTrue(ctrl.LoadNextReel(i));
            Assert.IsTrue(ctrl.IsProjected);
            yield return CompletePasswordStageAndVerifyCoins(62, Stage62CinemaController.CinemaCode);
        }

        [UnityTest]
        public IEnumerator Stage63_AlchemistsBalance_Passes()
        {
            yield return LoadAndAuditStage(63);
            var ctrl = Object.FindAnyObjectByType<Stage63AlchemyController>();
            ctrl.SetScaleOption(0, 2); ctrl.SetScaleOption(1, 2); ctrl.SetScaleOption(2, 2);
            Assert.IsTrue(ctrl.IsSolved);
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(63, Stage63AlchemyController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage64_MechanicalOcean_Passes()
        {
            yield return LoadAndAuditStage(64);
            var ctrl = Object.FindAnyObjectByType<Stage64MechOceanController>();
            ctrl.SetChamberLevel(0, 2); ctrl.SetChamberLevel(1, 1); ctrl.SetChamberLevel(2, 2);
            Assert.IsTrue(ctrl.IsSolved);
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(64, Stage64MechOceanController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage65_FinalVerdict_Passes()
        {
            yield return LoadAndAuditStage(65);
            var ctrl = Object.FindAnyObjectByType<Stage65VerdictController>();
            Assert.IsFalse(ctrl.SubmitVerdict(0, 0, 0));
            Assert.IsTrue(ctrl.SubmitVerdict(1, 1, 1));
            Assert.IsTrue(ctrl.IsSolved);
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(65, Stage65VerdictController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage66_ParallelRoom_Passes()
        {
            yield return LoadAndAuditStage(66);
            var ctrl = Object.FindAnyObjectByType<Stage66ParallelRoomController>();
            Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage66ParallelRoomController.RealityKeyId).Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.MoveRealityABlock());
            ctrl.ToggleReality();
            Assert.IsTrue(ctrl.OpenRealityBChest());
            yield return CompletePasswordStageAndVerifyCoins(66, Stage66ParallelRoomController.ParallelCode);
        }

        [UnityTest]
        public IEnumerator Stage67_StainedCathedral_Passes()
        {
            yield return LoadAndAuditStage(67);
            var ctrl = Object.FindAnyObjectByType<Stage67CathedralController>();
            ctrl.SetConfiguration(1, 1, 2, 0);
            Assert.IsTrue(ctrl.IsSolved);
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(67, Stage67CathedralController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage68_GrandEstate_Passes()
        {
            yield return LoadAndAuditStage(68);
            var ctrl = Object.FindAnyObjectByType<Stage68CollectorController>();
            Assert.IsFalse(ctrl.ActivateAlcove(2));
            for (int i = 0; i < 4; i++)
            {
                Assert.IsTrue(ctrl.ActivateAlcove(i));
                Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage68CollectorController.RelicIds[i]).Interact(InteractionManager.Instance);
            }
            Assert.IsTrue(ctrl.PlaceRelicsOnPedestal());
            Assert.IsTrue(ctrl.IsSolved);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(68, null);
        }

        [UnityTest]
        public IEnumerator Stage69_LocksmithsGauntlet_Passes()
        {
            yield return LoadAndAuditStage(69);
            var ctrl = Object.FindAnyObjectByType<Stage69LocksmithController>();
            Assert.IsFalse(ctrl.PressSymbol(0));
            ctrl.StepMechDial(); ctrl.StepMechDial(); // -> 529
            Assert.IsTrue(ctrl.Phase1Done);
            Assert.IsTrue(ctrl.PressSymbol(0)); Assert.IsTrue(ctrl.PressSymbol(1)); Assert.IsTrue(ctrl.PressSymbol(2));
            Assert.IsTrue(ctrl.Phase2Done);
            Assert.IsTrue(ctrl.PressSequencePin(2)); Assert.IsTrue(ctrl.PressSequencePin(4));
            Assert.IsTrue(ctrl.PressSequencePin(1)); Assert.IsTrue(ctrl.PressSequencePin(3));
            Assert.IsTrue(ctrl.Phase3Done);
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyOrExternalStageAndVerifyCoins(69, Stage69LocksmithController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage70_TheOriginChamber_UltimateBoss_And_FinalVictory_Pass()
        {
            yield return LoadAndAuditStage(70);
            var ctrl = Object.FindAnyObjectByType<Stage70OriginBossController>();
            Assert.IsFalse(ctrl.UniteOriginPedestal());
            for (int i = 0; i < 4; i++)
            {
                Assert.IsTrue(ctrl.ConquerChamber(i));
                Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).First(k => k.KeyId == Stage70OriginBossController.RelicIds[i]).Interact(InteractionManager.Instance);
            }
            Assert.IsTrue(ctrl.UniteOriginPedestal());
            Assert.IsTrue(ctrl.IsOriginUnlocked);

            // Verify coins & replay
            yield return CompleteKeyOrExternalStageAndVerifyCoins(70, null);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(71), "Stage 71 must unlock after completing Stage 70!");
        }
    }
}
