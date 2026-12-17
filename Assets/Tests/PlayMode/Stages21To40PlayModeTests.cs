using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class Stages21To40PlayModeTests
    {
        private IEnumerator LoadStageAndDismissIntro(string sceneName, bool resetSave = true)
        {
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
            {
                Assert.IsNotNull(io.GetComponentInChildren<Collider>(), $"InteractiveObject '{io.name}' has no Collider in {sceneName}");
            }

            Assert.IsNull(GameObject.Find("HintButton"), $"Free HintButton must not exist in {sceneName}");
            Assert.IsNull(GameObject.Find("StageIntroModal"), $"No intro instruction banner should appear in {sceneName}");
            Assert.IsNull(GameObject.Find("ObjectiveChecklistCard"), $"No instruction checklist should appear in {sceneName}");
            Assert.IsNotNull(Object.FindAnyObjectByType<SafeAreaFitter>(), $"SafeAreaFitter missing in {sceneName}");

            var objHud = StageObjectiveHUD.Instance;
            Assert.IsNotNull(objHud, $"StageObjectiveHUD missing in {sceneName}");
            Assert.IsFalse(objHud.IsIntroOpen, $"Stage {sceneName} should start directly in Playing without intro popup");
            Assert.AreEqual(GameState.Playing, GameManager.Instance.CurrentState);
        }

        private IEnumerator CompleteKeyholeLockerAndVerify50Coins(int stageNum, string keyId, bool unlockNext = true)
        {
            int coinsBefore = CoinManager.Instance.Balance;
            if (!string.IsNullOrEmpty(keyId)) InventoryManager.Instance.SelectKey(keyId);
            var kh = Object.FindAnyObjectByType<KeyholeController>();
            var locker = Object.FindAnyObjectByType<LockerController>();
            if (kh != null && !locker.IsExternalMechanismSolved)
            {
                kh.Interact(InteractionManager.Instance);
            }
            else
            {
                locker.Interact(InteractionManager.Instance);
            }

            float wait = 3.5f;
            while (!StageManager.Instance.IsStageCompleted && wait > 0f)
            {
                wait -= Time.unscaledDeltaTime;
                yield return null;
            }
            Assert.IsTrue(StageManager.Instance.IsStageCompleted, $"Stage {stageNum} did not complete!");
            yield return new WaitForSeconds(0.4f);

            Assert.AreEqual(coinsBefore + 50, CoinManager.Instance.Balance, $"Stage {stageNum} must grant +50 coins");
            Assert.IsTrue(SaveManager.Instance.IsStageCompleted(stageNum));
            Assert.IsTrue(SaveManager.Instance.IsStageRewardClaimed(stageNum));
            if (unlockNext && stageNum < 40)
                Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(stageNum + 1), $"Stage {stageNum + 1} must unlock");

            // Replay verification -> empty locker, 0 extra coins
            yield return LoadStageAndDismissIntro($"Stage{stageNum}_Room", resetSave: false);
            var replayReward = Object.FindAnyObjectByType<CoinRewardController>();
            Assert.IsFalse(replayReward.IsCoinPileVisible, $"Stage {stageNum} replay locker must be empty");
        }

        [UnityTest]
        public IEnumerator Stage21_MovingFloorTrap_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage21_Room");
            var ctrl = Object.FindAnyObjectByType<Stage21FloorTrapController>();
            var tiles = Object.FindObjectsByType<Stage21FloorTrapTile>(FindObjectsSortMode.None);

            // Wrong tile triggers trap reset
            var trapTile = tiles.First(t => t.SymbolName == "Skull");
            Assert.IsFalse(ctrl.StepOnTile(trapTile));
            yield return new WaitForSeconds(0.65f);
            Assert.AreEqual(0, ctrl.CurrentStep);

            foreach (string sym in Stage21FloorTrapController.SafeSequence)
            {
                var safe = tiles.First(t => t.SymbolName == sym);
                Assert.IsTrue(ctrl.StepOnTile(safe));
            }
            Assert.IsTrue(ctrl.IsSolved);

            var key = Object.FindAnyObjectByType<KeyItem>();
            key.Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(21, "key_stage21_trap");
        }

        [UnityTest]
        public IEnumerator Stage22_TimeBomb_Passes()
        {
            yield return LoadStageAndDismissIntro("Stage22_Room");
            var ctrl = Object.FindAnyObjectByType<Stage22TimeBombController>();
            Assert.IsNotNull(ctrl.GetComponent<Collider>(), "TimeBomb itself must have a Collider to open modal on tap");
            ctrl.Interact(InteractionManager.Instance);
            Assert.IsNotNull(GameObject.Find("Stage22BombPanel"), "Interacting with TimeBomb must open 4-wire UI modal");
            ctrl.CloseModal();

            float tBefore = ctrl.RemainingSeconds;
            ctrl.CutWire("Red", out _); // wrong first wire -25s
            Assert.Less(ctrl.RemainingSeconds, tBefore - 20f);

            // Verify cutting Blue cleanly + re-tapping Blue does NOT penalize!
            var wires = Object.FindObjectsByType<Stage22BombWireButton>(FindObjectsSortMode.None);
            var blueWire = wires.First(w => w.WireColor == "Blue");
            blueWire.Interact(InteractionManager.Instance);
            float afterBlue = ctrl.RemainingSeconds;
            blueWire.Interact(InteractionManager.Instance); // double tap safe
            Assert.GreaterOrEqual(ctrl.RemainingSeconds, afterBlue - 1f, "Re-tapping already cut Blue wire must not penalize -25s");

            foreach (string w in Stage22TimeBombController.RequiredOrder.Skip(1))
                wires.First(b => b.WireColor == w).Interact(InteractionManager.Instance);

            Assert.IsTrue(ctrl.IsDefused);
            yield return new WaitForSeconds(0.85f);
            var key = Object.FindAnyObjectByType<KeyItem>();
            Assert.IsNotNull(key, "Defuse key should be revealed");
            key.Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(22, "key_stage22_bomb");
        }

        [UnityTest]
        public IEnumerator Stage23_InvisibleInk_And_UvLight_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage23_Room");
            var ctrl = Object.FindAnyObjectByType<Stage23InvisibleInkController>();
            Assert.IsFalse(ctrl.IsUvCollected);
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.IsUvCollected);
            ctrl.SetUvOn(true);
            Assert.IsTrue(ctrl.IsUvOn);

            var surfaces = Object.FindObjectsByType<Stage23UvSurface>(FindObjectsSortMode.None);
            foreach (var s in surfaces) s.Interact(InteractionManager.Instance);

            var pass = Object.FindAnyObjectByType<PasswordLockController>();
            Assert.IsFalse(pass.SubmitPassword("0000", out _));
            Assert.IsTrue(pass.SubmitPassword("7391", out _));
            yield return CompleteKeyholeLockerAndVerify50Coins(23, null);
        }

        [UnityTest]
        public IEnumerator Stage24_RotatingRoom_Passes()
        {
            yield return LoadStageAndDismissIntro("Stage24_Room");
            var ctrl = Object.FindAnyObjectByType<Stage24RotatingRoomController>();
            Assert.IsNotNull(ctrl.GetComponent<Collider>(), "Rotating board must have a Collider so player can open Rotate modal");
            Assert.IsNotNull(GameObject.Find("Stage24RotateHudCard"), "Stage 24 HUD quick rotate bar must exist");
            ctrl.Interact(InteractionManager.Instance);
            Assert.IsNotNull(GameObject.Find("Stage24RotatePanel"), "Interacting with MagneticMazeBoard must open Stage24RotatePanel");
            ctrl.CloseModal();

            foreach (int deg in Stage24RotatingRoomController.RequiredSequence)
                ctrl.RotateRoomToStep(deg);

            Assert.IsTrue(ctrl.IsSolved);
            yield return new WaitForSeconds(0.85f);
            var rotKey = Object.FindAnyObjectByType<KeyItem>();
            Assert.IsNotNull(rotKey, "Stage 24 key should be revealed");
            rotKey.Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(24, "key_stage24_rot");
        }

        [UnityTest]
        public IEnumerator Stage25_MirrorClone_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage25_Room");
            var ctrl = Object.FindAnyObjectByType<Stage25MirrorCloneController>();
            ctrl.AlignAllMirrorsForTest();
            Assert.IsTrue(ctrl.MirrorsAligned);

            var kp = Object.FindAnyObjectByType<PasswordLockController>();
            Assert.IsTrue(kp.SubmitPassword(Stage25MirrorCloneController.DoorCode, out _));
            Assert.IsTrue(ctrl.DoorOpened);

            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(25, Stage25MirrorCloneController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage26_SoundDetective_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage26_Room");
            var ctrl = Object.FindAnyObjectByType<Stage26SoundDetectiveController>();
            foreach (int s in Stage26SoundDetectiveController.Round1Sequence) ctrl.PressSpeaker(s);
            Assert.AreEqual(2, ctrl.CurrentRound);
            foreach (int s in Stage26SoundDetectiveController.Round2Sequence) ctrl.PressSpeaker(s);
            Assert.IsTrue(ctrl.IsSolved);

            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(26, "key_stage26_sound");
        }

        [UnityTest]
        public IEnumerator Stage27_ShadowMan_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage27_Room");
            var ctrl = Object.FindAnyObjectByType<Stage27ShadowManController>();
            ctrl.SetHiddenForTest(true);
            Assert.IsTrue(ctrl.IsPlayerHidden);
            foreach (var sw in Object.FindObjectsByType<Stage27PowerSwitch>(FindObjectsSortMode.None))
                sw.Interact(InteractionManager.Instance);

            Assert.IsTrue(ctrl.IsSolved);
            yield return CompleteKeyholeLockerAndVerify50Coins(27, null);
        }

        [UnityTest]
        public IEnumerator Stage28_ChemicalLab_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage28_Room");
            var ctrl = Object.FindAnyObjectByType<Stage28ChemicalLabController>();
            ctrl.PourChemicalByName("Crimson", Color.red); // wrong decoy resets
            Assert.AreEqual(0, ctrl.StepIndex);

            foreach (string chem in Stage28ChemicalLabController.RequiredOrder)
                ctrl.PourChemicalByName(chem, Color.cyan);
            Assert.IsTrue(ctrl.IsSolved);

            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(28, Stage28ChemicalLabController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage29_TrainEscape_Passes()
        {
            yield return LoadStageAndDismissIntro("Stage29_Room");
            var ctrl = Object.FindAnyObjectByType<Stage29TrainController>();
            Assert.IsFalse(ctrl.SubmitLuggageCode("111"));
            Assert.IsTrue(ctrl.SubmitLuggageCode(Stage29TrainController.LuggageCode));
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.TryActivateBrake());
            Assert.IsTrue(ctrl.TrainStopped);
            yield return CompleteKeyholeLockerAndVerify50Coins(29, null);
        }

        [UnityTest]
        public IEnumerator Stage30_AncientGuardian_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage30_Room");
            var ctrl = Object.FindAnyObjectByType<Stage30GuardianController>();
            foreach (var rel in Object.FindObjectsByType<Stage30SymbolRelic>(FindObjectsSortMode.None).Where(r => !r.IsStatueRune))
                rel.Interact(InteractionManager.Instance);

            Assert.AreEqual(4, ctrl.TryPlaceAllCollectedRelics());
            foreach (int r in Stage30GuardianController.Round1Seq) ctrl.InteractStatueRune(r);
            foreach (int r in Stage30GuardianController.Round2Seq) ctrl.InteractStatueRune(r);
            Assert.IsTrue(ctrl.IsSolved);
            yield return CompleteKeyholeLockerAndVerify50Coins(30, null);
        }

        [UnityTest]
        public IEnumerator Stage31_TimeLoop_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage31_Room");
            var ctrl = Object.FindAnyObjectByType<Stage31TimeLoopController>();
            var clues = Resources.FindObjectsOfTypeAll<Stage31LoopClueObject>();

            for (int p = 1; p <= 3; p++)
            {
                var cObj = clues.First(c => c.gameObject.scene.IsValid() && c.RequiredPhase == p);
                ctrl.DiscoverLoopClue(cObj);
                if (p < 3) ctrl.AdvanceLoop();
            }

            var kp = Object.FindAnyObjectByType<PasswordLockController>();
            Assert.IsTrue(kp.SubmitPassword(Stage31TimeLoopController.FinalPassword, out _));
            yield return CompleteKeyholeLockerAndVerify50Coins(31, null);
        }

        [UnityTest]
        public IEnumerator Stage32_LaserMaze_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage32_Room");
            var ctrl = Object.FindAnyObjectByType<Stage32LaserCorridorController>();
            ctrl.ToggleSecuritySwitch(0);
            ctrl.ToggleSecuritySwitch(1);
            Assert.IsFalse(ctrl.BankAOn);
            Assert.IsFalse(ctrl.BankBOn);
            Assert.IsFalse(ctrl.BankCOn);

            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(32, Stage32LaserCorridorController.KeycardId);
        }

        [UnityTest]
        public IEnumerator Stage33_MagneticCrane_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage33_Room");
            var ctrl = Object.FindAnyObjectByType<Stage33CraneController>();
            ctrl.SolveCraneStepForTest(0);
            ctrl.SolveCraneStepForTest(1);
            ctrl.SolveCraneStepForTest(2);
            Assert.IsTrue(ctrl.IsSolved);

            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(33, Stage33CraneController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage34_PrisonEscape_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage34_Room");
            var ctrl = Object.FindAnyObjectByType<Stage34PrisonController>();
            var props = Object.FindObjectsByType<Stage34PrisonProp>(FindObjectsSortMode.None);
            props.First(p => p.PropType == PrisonObjectType.Spoon).Interact(InteractionManager.Instance);
            props.First(p => p.PropType == PrisonObjectType.LooseWallPanel).Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.CellBreached);

            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(34, Stage34PrisonController.SecurityKeyId);
        }

        [UnityTest]
        public IEnumerator Stage35_UnderwaterMystery_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage35_Room");
            var ctrl = Object.FindAnyObjectByType<Stage35UnderwaterController>();
            ctrl.SetLowOxygenForTest(40f);
            var valves = Object.FindObjectsByType<Stage35OxygenPipeValve>(FindObjectsSortMode.None);
            valves.First(v => v.IsO2RefillStation).Interact(InteractionManager.Instance);
            Assert.Greater(ctrl.Oxygen, 90f);

            foreach (int idx in Stage35UnderwaterController.RequiredValveOrder)
                valves.First(v => !v.IsO2RefillStation && v.ValveIndex == idx).Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.IsSolved);

            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(35, Stage35UnderwaterController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage36_HologramPuzzle_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage36_Room");
            var ctrl = Object.FindAnyObjectByType<Stage36HologramController>();
            ctrl.AlignAllForTest();
            Assert.IsTrue(ctrl.IsAligned);

            var kp = Object.FindAnyObjectByType<PasswordLockController>();
            Assert.IsTrue(kp.SubmitPassword(Stage36HologramController.SecurityCode, out _));
            yield return CompleteKeyholeLockerAndVerify50Coins(36, null);
        }

        [UnityTest]
        public IEnumerator Stage37_CrimeScene_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage37_Room");
            var ctrl = Object.FindAnyObjectByType<Stage37CrimeBoardController>();
            Assert.IsFalse(ctrl.SubmitTheory("suspect_harlan", Stage37CrimeBoardController.CorrectLocation, Stage37CrimeBoardController.CorrectTime));
            Assert.IsTrue(ctrl.SubmitTheory(Stage37CrimeBoardController.CorrectSuspect, Stage37CrimeBoardController.CorrectLocation, Stage37CrimeBoardController.CorrectTime));
            Assert.IsTrue(ctrl.IsSolved);

            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(37, Stage37CrimeBoardController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage38_GravitySwitch_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage38_Room");
            var ctrl = Object.FindAnyObjectByType<Stage38GravityController>();
            foreach (var d in Stage38GravityController.RequiredSequence)
                ctrl.SetGravityDirection((int)d);
            Assert.IsTrue(ctrl.IsSolved);

            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            yield return CompleteKeyholeLockerAndVerify50Coins(38, Stage38GravityController.KeyId);
        }

        [UnityTest]
        public IEnumerator Stage39_MultiRoomMystery_Passes()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage39_Room");
            var ctrl = Object.FindAnyObjectByType<Stage39MultiRoomController>();
            var items = Object.FindObjectsByType<Stage39RoomInteractable>(FindObjectsSortMode.None);

            foreach (string sym in Stage39MultiRoomController.Room1Order)
                items.First(i => !i.IsLaserMirror && i.SymbolName == sym).Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.Room1Solved);

            ctrl.SolveRoom2MirrorsForTest();
            Assert.IsTrue(ctrl.Room2Solved);

            var kp = Object.FindAnyObjectByType<PasswordLockController>();
            Assert.IsTrue(kp.SubmitPassword(Stage39MultiRoomController.FinalRoom3Code, out _));
            Assert.IsTrue(ctrl.Room3Solved);
            yield return CompleteKeyholeLockerAndVerify50Coins(39, null);
        }

        [UnityTest]
        public IEnumerator Stage40_MysteryMansion_Final40Victory_And_Coins_Pass()
        {
            SaveManager.Instance?.ResetAllProgress();
            yield return LoadStageAndDismissIntro("Stage40_Room");
            var ctrl = Object.FindAnyObjectByType<Stage40MansionController>();
            var nodes = Object.FindObjectsByType<Stage40MansionNode>(FindObjectsSortMode.None);

            // Wing 1 (3 seals), Wing 2 (2 turns), Wing 3 (3 turns), Wing 4 (4080)
            for (int i = 0; i < 3; i++) nodes.First(n => n.NodeType == MansionNodeType.Wing1AncientRune && n.Index == i).Interact(InteractionManager.Instance);
            var w2 = nodes.First(n => n.NodeType == MansionNodeType.Wing2CrystalPrism); w2.Interact(InteractionManager.Instance); w2.Interact(InteractionManager.Instance);
            var w3 = nodes.First(n => n.NodeType == MansionNodeType.Wing3GearDial); w3.Interact(InteractionManager.Instance); w3.Interact(InteractionManager.Instance); w3.Interact(InteractionManager.Instance);
            var kp4 = Object.FindAnyObjectByType<PasswordLockController>();
            Assert.IsTrue(kp4.SubmitPassword(Stage40MansionController.Wing4Password, out _));

            // Collect all 4 Artifacts
            foreach (var art in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None))
                art.Interact(InteractionManager.Instance);

            Assert.IsTrue(ctrl.TryPlaceArtifactsOnPedestal());
            Assert.IsTrue(ctrl.VaultOpened);

            yield return CompleteKeyholeLockerAndVerify50Coins(40, null, unlockNext: false);

            // Re-run locker completion UI check directly since CompleteKeyholeLockerAndVerify50Coins reloads scene
            yield return LoadStageAndDismissIntro("Stage40_Room");
            var ctrl2 = Object.FindAnyObjectByType<Stage40MansionController>();
            for (int i = 0; i < 3; i++) Object.FindObjectsByType<Stage40MansionNode>(FindObjectsSortMode.None).First(n => n.NodeType == MansionNodeType.Wing1AncientRune && n.Index == i).Interact(InteractionManager.Instance);
            var w2b = Object.FindObjectsByType<Stage40MansionNode>(FindObjectsSortMode.None).First(n => n.NodeType == MansionNodeType.Wing2CrystalPrism); w2b.Interact(InteractionManager.Instance); w2b.Interact(InteractionManager.Instance);
            var w3b = Object.FindObjectsByType<Stage40MansionNode>(FindObjectsSortMode.None).First(n => n.NodeType == MansionNodeType.Wing3GearDial); w3b.Interact(InteractionManager.Instance); w3b.Interact(InteractionManager.Instance); w3b.Interact(InteractionManager.Instance);
            Object.FindAnyObjectByType<PasswordLockController>().SubmitPassword(Stage40MansionController.Wing4Password, out _);
            foreach (var art in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None)) art.Interact(InteractionManager.Instance);
            ctrl2.TryPlaceArtifactsOnPedestal();
            Object.FindAnyObjectByType<LockerController>().Interact(InteractionManager.Instance);

            float wait = 3.5f;
            while (!StageManager.Instance.IsStageCompleted && wait > 0f) { wait -= Time.unscaledDeltaTime; yield return null; }
            yield return new WaitForSeconds(1.1f);

            Assert.IsNotNull(GameObject.Find("FinalVictoryPanel"), "Stage 40 Final Victory Panel must appear!");
            Assert.IsNotNull(GameObject.Find("MasterBadge40"), "40-Stages Badge missing!");
            Assert.IsNotNull(GameObject.Find("StageIcon_40"), "All 40 Stage Stars must appear!");
        }
    }
}
