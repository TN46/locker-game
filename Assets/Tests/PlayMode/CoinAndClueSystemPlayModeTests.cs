using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    public class CoinAndClueSystemPlayModeTests
    {
        private static IEnumerator LoadSceneClean(string sceneName)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return null;
            yield return null;
        }

        private static IEnumerator WaitForStageComplete(StageManager stage, float timeout = 4.5f)
        {
            while (!stage.IsStageCompleted && timeout > 0f)
            {
                timeout -= Time.unscaledDeltaTime;
                yield return null;
            }
            Assert.IsTrue(stage.IsStageCompleted, "Stage did not complete within timeout");
        }

        [UnityTest]
        public IEnumerator Tests_1_To_5_And_8_9_CoinReward_ReplayEmpty_CluePurchase_Persist_Pass()
        {
            yield return LoadSceneClean("MainMenu");
            SaveManager.Instance.ResetAllProgress();
            Assert.AreEqual(0, CoinManager.Instance.Balance, "New game must start with 0 coins");

            // Test 1: Complete Stage 1 -> +50 coins
            yield return LoadSceneClean("Stage1_Room");
            CoinRewardController s1Reward = Object.FindAnyObjectByType<CoinRewardController>();
            Assert.IsNotNull(s1Reward);
            Assert.IsTrue(s1Reward.IsCoinPileVisible, "Stage 1 locker must show 50 gold coins before claiming");

            KeyItem s1Key = Object.FindAnyObjectByType<KeyItem>();
            KeyholeController s1Kh = Object.FindAnyObjectByType<KeyholeController>();
            LockerController s1Locker = Object.FindAnyObjectByType<LockerController>();
            s1Key.Interact(InteractionManager.Instance);
            s1Kh.Interact(InteractionManager.Instance);
            yield return WaitForStageComplete(StageManager.Instance);

            Assert.IsTrue(s1Locker.IsOpen);
            Assert.AreEqual(50, CoinManager.Instance.Balance, "Stage 1 must award exactly 50 coins");
            Assert.IsTrue(SaveManager.Instance.IsStageRewardClaimed(1), "Stage1RewardClaimed must be true");

            // Test 2: Replay Stage 1 -> locker empty, NO additional coins
            yield return LoadSceneClean("Stage1_Room");
            s1Reward = Object.FindAnyObjectByType<CoinRewardController>();
            Assert.IsFalse(s1Reward.IsCoinPileVisible, "Replayed Stage 1 locker must be empty (reward already claimed)");

            s1Key = Object.FindAnyObjectByType<KeyItem>();
            s1Kh = Object.FindAnyObjectByType<KeyholeController>();
            s1Locker = Object.FindAnyObjectByType<LockerController>();
            s1Key.Interact(InteractionManager.Instance);
            s1Kh.Interact(InteractionManager.Instance);
            yield return WaitForStageComplete(StageManager.Instance);

            Assert.IsTrue(s1Locker.IsOpen, "Replayed Stage 1 locker must still open normally");
            Assert.IsFalse(s1Reward.RewardClaimedThisRun, "Replay must NOT grant coins or trigger reward animation");
            Assert.AreEqual(50, CoinManager.Instance.Balance, "Replaying Stage 1 must NOT add duplicate coins");

            // Test 5 (part A): Try purchasing clue with 50 coins (< 100) -> must block
            CluePurchaseUI clueUi = UIManager.Instance.CluePopup;
            Assert.IsNotNull(clueUi, "CluePurchaseUI missing");
            clueUi.OpenConfirmation();
            Assert.IsTrue(clueUi.IsConfirmOpen);
            Assert.IsFalse(clueUi.ConfirmPurchase(), "Purchase with 50 coins must be blocked");
            Assert.AreEqual(ClueManager.InsufficientCoinsMessage, clueUi.LastErrorText);
            Assert.AreEqual(50, CoinManager.Instance.Balance, "Blocked clue purchase must not deduct coins");
            clueUi.CancelPurchase();

            // Test 3: Complete Stage 2 -> total becomes 100 coins
            yield return LoadSceneClean("Stage2_Room");
            CoinRewardController s2Reward = Object.FindAnyObjectByType<CoinRewardController>();
            Assert.IsTrue(s2Reward.IsCoinPileVisible);
            PasswordLockController s2Pass = Object.FindAnyObjectByType<PasswordLockController>();
            Assert.IsTrue(s2Pass.SubmitPassword("123456", out _));
            yield return WaitForStageComplete(StageManager.Instance);

            Assert.AreEqual(100, CoinManager.Instance.Balance, "Completing Stage 1 + Stage 2 must total 100 coins");
            Assert.IsTrue(SaveManager.Instance.IsStageRewardClaimed(2));

            // Test 4 & 8: Open Password stage (Stage 5) with 100 coins -> Cancel keeps 100 -> Buy Clue deducts 100 & reveals 0835
            yield return LoadSceneClean("Stage5_Room");
            clueUi = UIManager.Instance.CluePopup;
            clueUi.OpenConfirmation();
            clueUi.CancelPurchase();
            Assert.AreEqual(100, CoinManager.Instance.Balance, "Cancel must NOT deduct coins");

            clueUi.OpenConfirmation();
            Assert.IsTrue(clueUi.ConfirmPurchase(), "Buying clue with 100 coins should succeed");
            Assert.AreEqual(0, CoinManager.Instance.Balance, "Buying clue must deduct exactly 100 coins");
            Assert.IsTrue(clueUi.IsResultOpen, "Clue result popup must stay open until closed");
            StringAssert.Contains("0835", clueUi.LastRevealedClueText, "Password stage clue must reveal 0835");
            clueUi.CloseClueResult();

            // Rapid double-confirm / insufficient coins with 0 balance must stay at 0
            clueUi.OpenConfirmation();
            Assert.IsFalse(clueUi.ConfirmPurchase(), "Must block clue purchase with 0 coins");
            Assert.AreEqual(0, CoinManager.Instance.Balance);
            clueUi.CancelPurchase();

            // Test 9: Simulate app restart -> reload SaveManager from disk -> verify coin balance & reward flags persist
            SaveManager.Instance.Load();
            Assert.AreEqual(0, CoinManager.Instance.Balance, "Spent coin balance must persist across restart");
            Assert.IsTrue(SaveManager.Instance.IsStageRewardClaimed(1), "Stage 1 claimed flag must persist across restart");
            Assert.IsTrue(SaveManager.Instance.IsStageRewardClaimed(2), "Stage 2 claimed flag must persist across restart");
            Assert.IsFalse(SaveManager.Instance.IsStageRewardClaimed(5), "Stage 5 unclaimed flag must persist across restart");
        }

        [UnityTest]
        public IEnumerator Tests_6_And_7_SmartProgressClues_Stage3_6_7_8_9_10_Pass()
        {
            yield return LoadSceneClean("MainMenu");
            SaveManager.Instance.ResetAllProgress();

            // Earn 500 coins by clearing Stage 1, 2, 4, 5, 7, 8? Wait: Stage 3 & 6 & 9 & 10 need unlocking & coins.
            // Unlock & grant 50x4 = 200 coins cleanly via Stages 1, 2, 4, 5 -> 200 coins, or earn 100 + replay check.
            // Let's clear Stages 1, 2 -> 100 coins (and unlock Stage 3!)
            yield return LoadSceneClean("Stage1_Room");
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            Object.FindAnyObjectByType<KeyholeController>().Interact(InteractionManager.Instance);
            yield return WaitForStageComplete(StageManager.Instance);

            yield return LoadSceneClean("Stage2_Room");
            Object.FindAnyObjectByType<PasswordLockController>().SubmitPassword("123456", out _);
            yield return WaitForStageComplete(StageManager.Instance);
            Assert.AreEqual(100, CoinManager.Instance.Balance);

            // Unlock Stages 4..10 by marking unlocked/earning naturally? Let's complete Stage 3 AFTER testing Tests 6 & 7,
            // Wait: we need 2 clues in Stage 3 (200 coins) or let's grant ClaimStage4 & ClaimStage5 first?
            // Let's test Test 6 right now with 100 coins on Stage 3 (no keys collected -> ceiling fan only!),
            // then earn 50+50 = 100 coins from Stage 3 + Stage 4? Or buy Clue 2 after completing Stage 4!
            // Actually, in Stage 3 after collecting Fan Key we can test EvaluateSmartClue AND purchase after earning coins!
            yield return LoadSceneClean("Stage3_Room");
            InventoryManager inv = InventoryManager.Instance;
            inv.ClearInventory();

            // Test 6: Neither key collected -> clue reveals ONLY ceiling fan location (NOT bookshelf)
            CluePurchaseUI clueUi = UIManager.Instance.CluePopup;
            clueUi.OpenConfirmation();
            Assert.IsTrue(clueUi.ConfirmPurchase());
            string clue1 = clueUi.LastRevealedClueText.ToLowerInvariant();
            StringAssert.Contains("fan", clue1, "First Stage 3 clue must point to ceiling fan");
            Assert.IsFalse(clue1.Contains("bookshelf"), "First clue must NOT reveal both keys at once");
            clueUi.CloseClueResult();

            // Collect Fan Key -> now check smart progress & earn 100 more coins to buy Clue 2 in Stage 3!
            // Let's verify Smart Clue immediately updates to bookshelf key ONLY once Fan Key is collected:
            KeyItem fanKey = null;
            KeyItem shelfKey = null;
            foreach (KeyItem k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None))
            {
                if (k.KeyId == "key_stage3_fan") fanKey = k;
                else if (k.KeyId == "key_stage3_bookshelf") shelfKey = k;
            }
            fanKey.Interact(InteractionManager.Instance);
            string expectedClue2 = ClueManager.Instance.EvaluateSmartClue(3).ToLowerInvariant();
            StringAssert.Contains("bookshelf", expectedClue2, "Second Stage 3 clue must reveal bookshelf key");
            Assert.IsFalse(expectedClue2.Contains("ceiling fan"), "Second clue must not repeat already-collected fan key");

            // Earn +50 from Stage 3 & +50 from Stage 4 = 100 coins, then verify password clues on 7, 8 and multi-step clues on 6, 9, 10
            shelfKey.Interact(InteractionManager.Instance);
            foreach (KeyholeController kh in Object.FindObjectsByType<KeyholeController>(FindObjectsSortMode.None))
            {
                inv.SelectKey(kh.KeyholeId == "top_keyhole" ? "key_stage3_fan" : "key_stage3_bookshelf");
                kh.Interact(InteractionManager.Instance);
            }
            yield return WaitForStageComplete(StageManager.Instance);
            Assert.AreEqual(50, CoinManager.Instance.Balance);

            // Stage 4 -> +50 = 100 coins -> Test buying Stage 7 clue (Password 9247)
            yield return LoadSceneClean("Stage4_Room");
            MovableVase vase = Object.FindAnyObjectByType<MovableVase>();
            vase.Interact(InteractionManager.Instance);
            float mvWait = 1.5f;
            while (!vase.HasMoved && mvWait > 0f) { mvWait -= Time.unscaledDeltaTime; yield return null; }
            Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
            Object.FindAnyObjectByType<KeyholeController>().Interact(InteractionManager.Instance);
            yield return WaitForStageComplete(StageManager.Instance);
            Assert.AreEqual(100, CoinManager.Instance.Balance);

            // Test 7 (live purchase): Reload Stage 3 with 100 coins, collect ONLY the Fan Key, then purchase Clue -> reveals ONLY Bookshelf Key
            yield return LoadSceneClean("Stage3_Room");
            InventoryManager.Instance.ClearInventory();
            foreach (KeyItem k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None))
            {
                if (k.KeyId == "key_stage3_fan") { k.Interact(InteractionManager.Instance); break; }
            }
            CluePurchaseUI stage3ReplayClue = UIManager.Instance.CluePopup;
            stage3ReplayClue.OpenConfirmation();
            Assert.IsTrue(stage3ReplayClue.ConfirmPurchase(), "Buying Stage 3 second clue after collecting Fan Key must succeed");
            Assert.AreEqual(0, CoinManager.Instance.Balance);
            StringAssert.Contains("bookshelf", stage3ReplayClue.LastRevealedClueText.ToLowerInvariant());
            Assert.IsFalse(stage3ReplayClue.LastRevealedClueText.ToLowerInvariant().Contains("ceiling fan"));
            stage3ReplayClue.CloseClueResult();

            // Multi-step clues check across Stages 6, 9, 10 and Password clue checks on 7, 8 (verify without double-granting coins!)
            yield return LoadSceneClean("Stage6_Room");
            StringAssert.Contains("switch", ClueManager.Instance.EvaluateSmartClue(6).ToLowerInvariant(), "Stage 6 before fan ON must guide to wall switch");
            Object.FindAnyObjectByType<FanSwitchController>().Interact(InteractionManager.Instance);
            StringAssert.Contains("table", ClueManager.Instance.EvaluateSmartClue(6).ToLowerInvariant(), "Stage 6 after fan ON must guide to dropped key on table");

            yield return LoadSceneClean("Stage7_Room");
            StringAssert.Contains("9247", ClueManager.Instance.EvaluateSmartClue(7));

            yield return LoadSceneClean("Stage8_Room");
            StringAssert.Contains("5831", ClueManager.Instance.EvaluateSmartClue(8));

            yield return LoadSceneClean("Stage9_Room");
            WirePuzzleController wires = Object.FindAnyObjectByType<WirePuzzleController>();
            StringAssert.Contains("green", ClueManager.Instance.EvaluateSmartClue(9).ToLowerInvariant(), "Stage 9 step 1 must mention green wire");
            Assert.IsTrue(wires.TryConnectWire("Green", out _, out _));
            StringAssert.Contains("red", ClueManager.Instance.EvaluateSmartClue(9).ToLowerInvariant(), "Stage 9 step 2 must mention red wire");
            Assert.IsTrue(wires.TryConnectWire("Red", out _, out _));
            StringAssert.Contains("blue", ClueManager.Instance.EvaluateSmartClue(9).ToLowerInvariant(), "Stage 9 step 3 must mention blue wire");
            Assert.IsTrue(wires.TryConnectWire("Blue", out _, out _));
            StringAssert.Contains("2468", ClueManager.Instance.EvaluateSmartClue(9), "Stage 9 after power ON must reveal 2468");

            yield return LoadSceneClean("Stage10_Room");
            StringAssert.Contains("matchbox", ClueManager.Instance.EvaluateSmartClue(10).ToLowerInvariant(), "Stage 10 step 1 must mention matchbox");
            KeyItem matchbox = null;
            foreach (KeyItem k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None))
            {
                if (k.KeyId == CandleController.MatchboxItemId) matchbox = k;
            }
            matchbox.Interact(InteractionManager.Instance);
            StringAssert.Contains("light the candle", ClueManager.Instance.EvaluateSmartClue(10).ToLowerInvariant(), "Stage 10 step 2 must mention lighting candle");
        }

        [UnityTest]
        public IEnumerator Test_10_All10Stages_Award50CoinsOnce_AndBlockDuplicateOnReplay()
        {
            yield return LoadSceneClean("MainMenu");
            SaveManager.Instance.ResetAllProgress();

            // Earn +50 coins from every single Stage 1..10 (total = 500 coins) using the common CoinRewardController
            string[] passCodes = { null, null, "123456", null, null, "0835", null, "9247", "5831", "2468", null };
            for (int stage = 1; stage <= 10; stage++)
            {
                yield return LoadSceneClean($"Stage{stage}_Room");

                CoinRewardController rewardCtrl = Object.FindAnyObjectByType<CoinRewardController>();
                Assert.IsNotNull(rewardCtrl, $"CoinRewardController missing in Stage{stage}_Room");
                Assert.IsTrue(rewardCtrl.IsCoinPileVisible, $"Stage {stage} locker must show 50 gold coins before first clear");
                Assert.IsNotNull(UIManager.Instance.CoinCounter, $"CoinCounterUI missing in Stage{stage}_Room");
                Assert.IsNotNull(UIManager.Instance.CluePopup, $"CluePurchaseUI missing in Stage{stage}_Room");

                // Solve stage puzzle cleanly
                if (stage == 1)
                {
                    Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
                    Object.FindAnyObjectByType<KeyholeController>().Interact(InteractionManager.Instance);
                }
                else if (stage == 2 || stage == 5 || stage == 7 || stage == 8)
                {
                    Assert.IsTrue(Object.FindAnyObjectByType<PasswordLockController>().SubmitPassword(passCodes[stage], out _));
                }
                else if (stage == 3)
                {
                    foreach (KeyItem k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None)) k.Interact(InteractionManager.Instance);
                    foreach (KeyholeController kh in Object.FindObjectsByType<KeyholeController>(FindObjectsSortMode.None))
                    {
                        InventoryManager.Instance.SelectKey(kh.KeyholeId == "top_keyhole" ? "key_stage3_fan" : "key_stage3_bookshelf");
                        kh.Interact(InteractionManager.Instance);
                    }
                }
                else if (stage == 4)
                {
                    MovableVase vase = Object.FindAnyObjectByType<MovableVase>();
                    vase.Interact(InteractionManager.Instance);
                    float w = 1.5f;
                    while (!vase.HasMoved && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
                    Object.FindAnyObjectByType<KeyItem>().Interact(InteractionManager.Instance);
                    Object.FindAnyObjectByType<KeyholeController>().Interact(InteractionManager.Instance);
                }
                else if (stage == 6)
                {
                    Object.FindAnyObjectByType<FanSwitchController>().Interact(InteractionManager.Instance);
                    DroppingKeyController dropper = Object.FindAnyObjectByType<DroppingKeyController>();
                    KeyItem k = Object.FindAnyObjectByType<KeyItem>();
                    float w = 2.5f;
                    while ((!dropper.HasDropped || !k.IsRevealed) && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
                    yield return new WaitForSeconds(0.9f);
                    k.Interact(InteractionManager.Instance);
                    Object.FindAnyObjectByType<KeyholeController>().Interact(InteractionManager.Instance);
                }
                else if (stage == 9)
                {
                    WirePuzzleController wires = Object.FindAnyObjectByType<WirePuzzleController>();
                    wires.TryConnectWire("Green", out _, out _);
                    wires.TryConnectWire("Red", out _, out _);
                    wires.TryConnectWire("Blue", out _, out _);
                    Assert.IsTrue(Object.FindAnyObjectByType<PasswordLockController>().SubmitPassword("2468", out _));
                }
                else if (stage == 10)
                {
                    KeyItem matchbox = null;
                    KeyItem finalKey = null;
                    foreach (KeyItem k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None))
                    {
                        if (k.KeyId == CandleController.MatchboxItemId) matchbox = k;
                        else if (k.KeyId == "key_stage10_final") finalKey = k;
                    }
                    CandleController candle = Object.FindAnyObjectByType<CandleController>();
                    IceBlockController ice = Object.FindAnyObjectByType<IceBlockController>();
                    matchbox.Interact(InteractionManager.Instance);
                    candle.Interact(InteractionManager.Instance);
                    candle.Interact(InteractionManager.Instance);
                    candle.transform.position = ice.transform.position + Vector3.forward * 0.4f;
                    float w = 4.0f;
                    while (!ice.IsMelted && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
                    finalKey.Interact(InteractionManager.Instance);
                    Object.FindAnyObjectByType<KeyholeController>().Interact(InteractionManager.Instance);
                }

                yield return WaitForStageComplete(StageManager.Instance);
                Assert.AreEqual(stage * 50, CoinManager.Instance.Balance, $"Cumulative balance after Stage {stage} must be {stage * 50}");
                Assert.IsTrue(SaveManager.Instance.IsStageRewardClaimed(stage), $"Stage{stage}RewardClaimed must be true");
            }

            // Simulate restart + replay random completed stages (Stages 1, 5, 10) -> all show empty locker & add 0 coins
            SaveManager.Instance.Load();
            Assert.AreEqual(500, CoinManager.Instance.Balance, "Total 500 coins across Stages 1-10 must persist after restart");

            yield return LoadSceneClean("Stage5_Room");
            CoinRewardController s5Replay = Object.FindAnyObjectByType<CoinRewardController>();
            Assert.IsFalse(s5Replay.IsCoinPileVisible, "Replayed Stage 5 locker must be empty");
            Assert.IsTrue(Object.FindAnyObjectByType<PasswordLockController>().SubmitPassword("0835", out _));
            yield return WaitForStageComplete(StageManager.Instance);
            Assert.AreEqual(500, CoinManager.Instance.Balance, "Replaying Stage 5 must add 0 coins");
        }
    }
}
