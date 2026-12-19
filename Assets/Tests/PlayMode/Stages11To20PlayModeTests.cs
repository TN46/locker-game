using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class Stages11To20PlayModeTests
    {
        private static IEnumerator LoadAndCheckScene(string sceneName)
        {
            AsyncOperation load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            while (!load.isDone) yield return null;
            yield return null;
            yield return null;

            Assert.IsNull(GameObject.Find("HintButton"), $"No free HintButton allowed in {sceneName}");
            Assert.IsNull(GameObject.Find("Objective"), $"No explanation Objective text allowed in {sceneName}");

            foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                foreach (Material m in r.sharedMaterials)
                {
                    Assert.IsNotNull(m, $"Null material on {r.gameObject.name} in {sceneName}");
                    Assert.AreNotEqual("Default-Material", m.name, $"Default-Material on {r.gameObject.name} in {sceneName}");
                }
            }
        }

        private static IEnumerator WaitStageDone(StageManager stage, float timeout = 5.0f)
        {
            while (!stage.IsStageCompleted && timeout > 0f)
            {
                timeout -= Time.unscaledDeltaTime;
                yield return null;
            }
            Assert.IsTrue(stage.IsStageCompleted, "Stage did not complete within timeout");
        }

        [UnityTest]
        public IEnumerator Stage11_SecretBookshelfSlidingCompartment_Passes()
        {
            yield return LoadAndCheckScene("MainMenu");
            SaveManager.Instance.ResetAllProgress();

            yield return LoadAndCheckScene("Stage11_Room");
            var ctrl = Object.FindAnyObjectByType<Stage11BookshelfController>();
            var key = Object.FindAnyObjectByType<KeyItem>();
            var kh = Object.FindAnyObjectByType<KeyholeController>();
            var reward = Object.FindAnyObjectByType<CoinRewardController>();

            Assert.IsFalse(ctrl.IsSolved);
            Assert.IsFalse(key.IsRevealed);
            Assert.IsTrue(reward.IsCoinPileVisible);
            StringAssert.Contains("blue", ClueManager.Instance.EvaluateSmartClue(11).ToLowerInvariant());

            // Wrong order must not open shelf
            ctrl.SwapSlots(0, 1);
            Assert.IsFalse(ctrl.IsSolved);

            // Target: Blue(0), Yellow(1), Red(2), Purple(3), Green(4)
            // Start: Red(0), Blue(1), Green(2), Yellow(3), Purple(4)
            ctrl.MoveBookToSlot(System.Array.IndexOf(ctrl.GetCurrentColorOrder(), "Blue"), 0);
            ctrl.MoveBookToSlot(System.Array.IndexOf(ctrl.GetCurrentColorOrder(), "Yellow"), 1);
            ctrl.MoveBookToSlot(System.Array.IndexOf(ctrl.GetCurrentColorOrder(), "Red"), 2);
            ctrl.MoveBookToSlot(System.Array.IndexOf(ctrl.GetCurrentColorOrder(), "Purple"), 3);
            ctrl.MoveBookToSlot(System.Array.IndexOf(ctrl.GetCurrentColorOrder(), "Green"), 4);

            Assert.IsTrue(ctrl.IsSolved, "Bookshelf must solve for Blue->Yellow->Red->Purple->Green");
            float w = 2.0f;
            while (!key.IsRevealed && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
            Assert.IsTrue(key.IsRevealed, "Secret compartment key must reveal after shelf slides");

            key.Interact(InteractionManager.Instance);
            kh.Interact(InteractionManager.Instance);
            yield return WaitStageDone(StageManager.Instance);

            Assert.AreEqual(50, CoinManager.Instance.Balance);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(12));
        }

        [UnityTest]
        public IEnumerator Stage12_FlashlightShadowAlignment_Passes()
        {
            yield return LoadAndCheckScene("Stage12_Room");
            var ctrl = Object.FindAnyObjectByType<Stage12ShadowController>();
            var flash = Object.FindAnyObjectByType<KeyItem>();
            var pass = Object.FindAnyObjectByType<PasswordLockController>();

            Assert.IsFalse(ctrl.IsFlashlightCollected);
            Assert.IsFalse(ctrl.IsSolved);
            Assert.IsFalse(pass.SubmitPassword("1111", out string wrong));
            Assert.AreEqual("Incorrect Password. Try Again.", wrong);

            // Cannot solve before flashlight ON (and live cast shadow stencils stay hidden until Flashlight ON)
            Stage12ShadowObject[] objs = Object.FindObjectsByType<Stage12ShadowObject>(FindObjectsSortMode.None);
            foreach (var o in objs)
            {
                if (o.LiveCastShadow != null) Assert.IsFalse(o.LiveCastShadow.gameObject.activeSelf, "Live shadow stencil hidden before flashlight ON");
                if (o.ItemLabel.Contains("Chair")) { o.SetSlot(0); while (!o.IsAligned) o.RotateStep(1); }
                else if (o.ItemLabel.Contains("Statue")) { o.SetSlot(1); while (!o.IsAligned) o.RotateStep(1); }
                else { o.SetSlot(2); while (!o.IsAligned) o.RotateStep(1); }
            }
            // Verify swapping never stacked two objects in the same slot
            var uniqueSlots = new System.Collections.Generic.HashSet<int>();
            foreach (var o in objs) uniqueSlots.Add(o.CurrentSlotIndex);
            Assert.AreEqual(3, uniqueSlots.Count, "All 3 shadow objects must occupy distinct non-overlapping slots!");
            Assert.IsFalse(ctrl.IsSolved, "Shadow puzzle must NOT solve before flashlight collected and switched ON");

            flash.Interact(InteractionManager.Instance);
            Assert.IsTrue(ctrl.IsFlashlightCollected);
            ctrl.SetFlashlightOn(true);
            Assert.IsTrue(ctrl.IsFlashlightOn);
            foreach (var o in objs)
            {
                if (o.LiveCastShadow != null) Assert.IsTrue(o.LiveCastShadow.gameObject.activeSelf, "Live shadow stencil must project onto wall when Flashlight is ON");
            }
            Assert.IsTrue(ctrl.IsSolved, "Shadow puzzle should solve once objects aligned & flashlight ON");
            Assert.IsNotNull(ctrl.WallCodeRevealText, "WallCodeRevealText must be wired");
            Assert.IsTrue(ctrl.WallCodeRevealText.gameObject.activeInHierarchy, "Wall code 4826 must activate visibly when solved");
            Assert.AreEqual("4826", ctrl.WallCodeRevealText.text);
            StringAssert.Contains("4826", GameObject.Find("Stage12ShadowHudCard")?.GetComponentInChildren<TMPro.TextMeshProUGUI>()?.text);
            StringAssert.Contains("4826", ClueManager.Instance.EvaluateSmartClue(12));

            Assert.IsTrue(pass.SubmitPassword("4826", out _));
            yield return WaitStageDone(StageManager.Instance);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(13));
        }

        [UnityTest]
        public IEnumerator Stage13_WaterPipeValvesTankFill_Passes()
        {
            yield return LoadAndCheckScene("Stage13_Room");
            var pipeCtrl = Object.FindAnyObjectByType<Stage13PipePuzzleController>();
            var key = Object.FindAnyObjectByType<KeyItem>();
            var kh = Object.FindAnyObjectByType<KeyholeController>();
            Stage13Valve[] valves = Object.FindObjectsByType<Stage13Valve>(FindObjectsSortMode.None);

            Assert.IsFalse(pipeCtrl.IsTankFull);
            Assert.IsFalse(key.IsRevealed);
            valves[0].Interact(InteractionManager.Instance);
            Assert.IsFalse(pipeCtrl.AreAllValvesConfigured());

            foreach (var v in valves)
            {
                if (!v.IsOpen) v.Interact(InteractionManager.Instance);
            }
            float w = 3.0f;
            while (!pipeCtrl.IsTankFull && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
            Assert.IsTrue(pipeCtrl.IsTankFull);
            Assert.IsTrue(key.IsRevealed);

            key.Interact(InteractionManager.Instance);
            kh.Interact(InteractionManager.Instance);
            yield return WaitStageDone(StageManager.Instance);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(14));
        }

        [UnityTest]
        public IEnumerator Stage14_LaserPhysicsReflection_Passes()
        {
            yield return LoadAndCheckScene("Stage14_Room");
            var laser = Object.FindAnyObjectByType<Stage14LaserController>();
            var emitter = Object.FindAnyObjectByType<Stage14LaserEmitter>();
            var locker = Object.FindAnyObjectByType<LockerController>();

            Assert.IsFalse(laser.IsLaserOn);
            Assert.IsFalse(laser.IsReceiverActivated);
            locker.Interact(InteractionManager.Instance);
            Assert.IsFalse(locker.IsOpen, "Electronic locker must NOT open before laser hits receiver");

            emitter.Interact(InteractionManager.Instance);
            Assert.IsTrue(laser.IsLaserOn);
            Assert.IsFalse(laser.IsReceiverActivated, "Misaligned mirrors must NOT activate receiver");

            // Rotate all 4 mirrors +45 deg to align Emitter -> M1 -> M2 -> M3 -> M4 -> Receiver
            foreach (var m in Object.FindObjectsByType<Stage14Mirror>(FindObjectsSortMode.None))
            {
                m.Interact(InteractionManager.Instance);
            }

            Assert.IsTrue(laser.IsReceiverActivated, "Real raycast + Vector3.Reflect must hit all 4 mirrors and Receiver!");
            locker.Interact(InteractionManager.Instance);
            yield return WaitStageDone(StageManager.Instance);
            Assert.IsTrue(locker.IsOpen);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(15));
        }

        [UnityTest]
        public IEnumerator Stage15_ChessBoardPieces_Passes()
        {
            yield return LoadAndCheckScene("Stage15_Room");
            var chess = Object.FindAnyObjectByType<Stage15ChessController>();
            var key = Object.FindAnyObjectByType<KeyItem>();
            var kh = Object.FindAnyObjectByType<KeyholeController>();

            Assert.IsFalse(chess.IsSolved);
            Assert.IsTrue(chess.MovePiece(ChessPieceKind.Knight, "C3"));
            Assert.IsFalse(chess.IsSolved);

            Assert.IsTrue(chess.MovePiece(ChessPieceKind.Knight, "F6"));
            Assert.IsTrue(chess.MovePiece(ChessPieceKind.Rook, "A4"));
            Assert.IsTrue(chess.MovePiece(ChessPieceKind.Bishop, "C5"));
            Assert.IsTrue(chess.IsSolved);

            float w = 2.0f;
            while (!key.IsRevealed && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
            Assert.IsTrue(key.IsRevealed);

            key.Interact(InteractionManager.Instance);
            kh.Interact(InteractionManager.Instance);
            yield return WaitStageDone(StageManager.Instance);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(16));
        }

        [UnityTest]
        public IEnumerator Stage16_PianoSequence_Passes()
        {
            yield return LoadAndCheckScene("Stage16_Room");
            var piano = Object.FindAnyObjectByType<Stage16PianoController>();
            var key = Object.FindAnyObjectByType<KeyItem>();
            var kh = Object.FindAnyObjectByType<KeyholeController>();

            Assert.IsFalse(piano.PressNote("D", out string bad));
            Assert.AreEqual("Wrong Sequence! Try Again.", bad);

            Assert.IsTrue(piano.PressNote("C", out _));
            Assert.IsTrue(piano.PressNote("E", out _));
            Assert.IsTrue(piano.PressNote("G", out _));
            Assert.IsTrue(piano.PressNote("C", out _));
            Assert.IsTrue(piano.IsSolved);

            float w = 2.5f;
            while (!key.IsRevealed && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
            Assert.IsTrue(key.IsRevealed);

            key.Interact(InteractionManager.Instance);
            kh.Interact(InteractionManager.Instance);
            yield return WaitStageDone(StageManager.Instance);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(17));
        }

        [UnityTest]
        public IEnumerator Stage17_WeightBalanceScale_Passes()
        {
            yield return LoadAndCheckScene("Stage17_Room");
            var bal = Object.FindAnyObjectByType<Stage17BalanceController>();
            var key = Object.FindAnyObjectByType<KeyItem>();
            var kh = Object.FindAnyObjectByType<KeyholeController>();

            bal.SetItemPlacement(0, PanSide.LeftPan);
            bal.SetItemPlacement(1, PanSide.RightPan);
            Assert.IsFalse(bal.IsSolved, "Unequal 2kg vs 3kg must NOT solve balance");

            // Left: Iron(2) + Ball(5) = 7kg; Right: Wood(3) + Stone(4) = 7kg
            bal.SetItemPlacement(3, PanSide.LeftPan);
            bal.SetItemPlacement(2, PanSide.RightPan);
            Assert.AreEqual(7, bal.LeftWeight);
            Assert.AreEqual(7, bal.RightWeight);
            Assert.IsTrue(bal.IsSolved);

            float w = 2.0f;
            while (!key.IsRevealed && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
            key.Interact(InteractionManager.Instance);
            kh.Interact(InteractionManager.Instance);
            yield return WaitStageDone(StageManager.Instance);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(18));
        }

        [UnityTest]
        public IEnumerator Stage18_MagneticMazeManualPath_Passes()
        {
            yield return LoadAndCheckScene("Stage18_Room");
            var maze = Object.FindAnyObjectByType<Stage18MagneticMazeController>();
            var key = Object.FindAnyObjectByType<KeyItem>();
            var kh = Object.FindAnyObjectByType<KeyholeController>();

            // Wall collision & Hazard reset checks
            Assert.IsFalse(maze.MoveBallStep(0, 1, out _), "Baffle 1 must block moving up from (0,0)");
            for (int i = 0; i < 4; i++) Assert.IsTrue(maze.MoveBallStep(1, 0, out _)); // -> (4,0)
            for (int i = 0; i < 2; i++) Assert.IsTrue(maze.MoveBallStep(0, 1, out _)); // -> (4,2)
            for (int i = 0; i < 4; i++) Assert.IsTrue(maze.MoveBallStep(-1, 0, out _)); // -> (0,2)
            for (int i = 0; i < 2; i++) Assert.IsTrue(maze.MoveBallStep(0, 1, out _)); // -> (0,4)
            for (int i = 0; i < 4; i++) Assert.IsTrue(maze.MoveBallStep(1, 0, out _)); // -> (4,4) GOAL!

            Assert.IsTrue(maze.IsSolved);
            float w = 2.0f;
            while (!key.IsRevealed && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
            key.Interact(InteractionManager.Instance);
            kh.Interact(InteractionManager.Instance);
            yield return WaitStageDone(StageManager.Instance);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(19));
        }

        [UnityTest]
        public IEnumerator Stage19_AncientSymbolWheels_Passes()
        {
            yield return LoadAndCheckScene("Stage19_Room");
            var temple = Object.FindAnyObjectByType<Stage19TempleController>();
            var locker = Object.FindAnyObjectByType<LockerController>();

            Stage19SymbolWheel[] wheels = Object.FindObjectsByType<Stage19SymbolWheel>(FindObjectsSortMode.None);
            locker.Interact(InteractionManager.Instance);
            Assert.IsFalse(locker.IsOpen);

            foreach (var wWheel in wheels)
            {
                TempleSymbol goal = wWheel.WheelIndex == 1 ? TempleSymbol.Moon : (wWheel.WheelIndex == 2 ? TempleSymbol.Sun : TempleSymbol.Eye);
                while (wWheel.CurrentSymbol != goal) wWheel.Interact(InteractionManager.Instance);
            }

            Assert.IsTrue(temple.IsDoorOpened);
            float w = 2.0f;
            while (!locker.IsExternalMechanismSolved && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
            locker.Interact(InteractionManager.Instance);
            yield return WaitStageDone(StageManager.Instance);
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(20));
        }

        [UnityTest]
        public IEnumerator Stage20_SecurityCctv4729_Final20StageVictory_And_Coins_Pass()
        {
            yield return LoadAndCheckScene("MainMenu");
            SaveManager.Instance.ResetAllProgress();

            yield return LoadAndCheckScene("Stage20_Room");
            var sec = Object.FindAnyObjectByType<Stage20SecurityController>();
            var pass = Object.FindAnyObjectByType<PasswordLockController>();
            var locker = Object.FindAnyObjectByType<LockerController>();
            var reward = Object.FindAnyObjectByType<CoinRewardController>();

            Assert.IsTrue(reward.IsCoinPileVisible);
            Assert.IsFalse(sec.IsDoorOpened);
            Assert.IsFalse(pass.SubmitPassword("1111", out string denied));
            Assert.AreEqual("ACCESS DENIED. TRY AGAIN.", denied);

            // Inspect all 4 CCTV cameras -> clues advance progressively then reveal 4729
            StringAssert.Contains("camera 1", ClueManager.Instance.EvaluateSmartClue(20).ToLowerInvariant());
            sec.SwitchCamera(1);
            StringAssert.Contains("camera 2", ClueManager.Instance.EvaluateSmartClue(20).ToLowerInvariant());
            sec.SwitchCamera(2);
            StringAssert.Contains("camera 3", ClueManager.Instance.EvaluateSmartClue(20).ToLowerInvariant());
            sec.SwitchCamera(3);
            StringAssert.Contains("camera 4", ClueManager.Instance.EvaluateSmartClue(20).ToLowerInvariant());
            sec.SwitchCamera(4);
            StringAssert.Contains("4729", ClueManager.Instance.EvaluateSmartClue(20));

            Assert.IsTrue(pass.SubmitPassword("4729", out string granted));
            Assert.AreEqual("ACCESS GRANTED.", granted);
            Assert.IsTrue(sec.IsDoorOpened);

            float w = 2.0f;
            while (!locker.IsExternalMechanismSolved && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }

            locker.Interact(InteractionManager.Instance);
            yield return WaitStageDone(StageManager.Instance);
            yield return new WaitForSeconds(1.1f);

            Assert.IsTrue(locker.IsOpen);
            Assert.AreEqual(50, CoinManager.Instance.Balance, "Stage 20 must award 50 gold coins on first clear");
            Assert.IsTrue(SaveManager.Instance.IsStageRewardClaimed(20));
            Assert.IsTrue(SaveManager.Instance.IsStageCompleted(20));
            Assert.IsTrue(SaveManager.Instance.IsStageUnlocked(21), "Stage 21 must unlock after completing Stage 20");
            Assert.IsNotNull(GameObject.Find("StageCompletePanel"), "Stage Complete Panel unlocking Stage 21 must appear!");

            // Replay Stage 20 -> empty locker & no duplicate coins!
            yield return LoadAndCheckScene("Stage20_Room");
            var s20Replay = Object.FindAnyObjectByType<CoinRewardController>();
            Assert.IsFalse(s20Replay.IsCoinPileVisible, "Replayed Stage 20 locker must be empty");
        }
    }
}
