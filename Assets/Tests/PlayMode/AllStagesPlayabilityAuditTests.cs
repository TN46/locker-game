using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MysteryRoomPuzzle.Tests
{
    /// <summary>
    /// Simulates real player eye-level camera raycasts against every puzzle object across Stages 1-10,
    /// ensuring no bookshelf, table, locker, or container collider blocks interaction on mobile/desktop.
    /// </summary>
    public class AllStagesPlayabilityAuditTests
    {
        private static IEnumerator LoadRoom(string sceneName)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return null;
            yield return null;
        }

        private static void AssertPlayerRaycastHits(InteractiveObject target, Vector3 standingEyePos, string label)
        {
            Assert.IsNotNull(target, $"Target missing: {label}");
            Collider targetCol = null;
            foreach (Collider c in target.GetComponentsInChildren<Collider>())
            {
                if (c.enabled) { targetCol = c; break; }
            }
            Assert.IsNotNull(targetCol, $"Enabled collider missing on {label}");

            Vector3 aimPoint = targetCol.bounds.center;
            Vector3 dir = (aimPoint - standingEyePos).normalized;
            float dist = Vector3.Distance(standingEyePos, aimPoint) + 0.35f;

            bool hitAny = Physics.Raycast(standingEyePos, dir, out RaycastHit hit, dist, ~0, QueryTriggerInteraction.Collide);
            Assert.IsTrue(hitAny, $"Raycast from {standingEyePos} toward {label} at {aimPoint} missed completely");

            InteractiveObject hitObj = hit.collider.GetComponentInParent<InteractiveObject>();
            Assert.AreSame(target, hitObj,
                $"Raycast to '{label}' was blocked by '{hit.collider.gameObject.name}' (InteractiveObject: {(hitObj != null ? hitObj.ObjectName : "None")})!");
            Assert.LessOrEqual(hit.distance, target.MaxInteractDistance,
                $"'{label}' distance {hit.distance:F2} exceeds MaxInteractDistance {target.MaxInteractDistance:F2}");
        }

        [UnityTest]
        public IEnumerator AllStages_1_To_10_EveryPuzzleObjectIsDirectlyRaycastable_And_Stage7BooksMove()
        {
            yield return LoadRoom("MainMenu");
            SaveManager.Instance.ResetAllProgress();

            // --- STAGE 1 ---
            yield return LoadRoom("Stage1_Room");
            Assert.IsNull(GameObject.Find("HintButton"), "Free HintButton must be removed");
            Assert.IsNull(GameObject.Find("Objective"), "Objective explanation text must be removed");
            var vase1 = GameObject.Find("FlowerVase").GetComponent<InteractiveObject>();
            var key1 = Object.FindAnyObjectByType<KeyItem>();
            var kh1 = Object.FindAnyObjectByType<KeyholeController>();
            AssertPlayerRaycastHits(vase1, new Vector3(-0.10f, 1.61f, -0.45f), "Stage1 FlowerVase");
            AssertPlayerRaycastHits(key1, new Vector3(-0.08f, 1.61f, 1.65f), "Stage1 Key behind Vase");
            AssertPlayerRaycastHits(kh1, kh1.transform.position + kh1.transform.forward * 1.1f, "Stage1 TopKeyhole");

            // --- STAGE 2 ---
            yield return LoadRoom("Stage2_Room");
            var cup2 = GameObject.Find("CeramicCup").GetComponent<InteractiveObject>();
            var clue2 = Object.FindAnyObjectByType<ClueObject>();
            var pass2 = Object.FindAnyObjectByType<PasswordLockController>();
            AssertPlayerRaycastHits(cup2, new Vector3(-1.45f, 1.61f, -0.25f), "Stage2 CeramicCup");
            AssertPlayerRaycastHits(clue2, new Vector3(-1.18f, 1.61f, -0.25f), "Stage2 ClueNote");
            AssertPlayerRaycastHits(pass2, pass2.transform.position + pass2.transform.forward * 1.1f, "Stage2 Keypad");

            // --- STAGE 3 (Bookshelf Key MUST NOT be blocked by Bookshelf!) ---
            yield return LoadRoom("Stage3_Room");
            KeyItem key3Fan = null, key3Shelf = null;
            foreach (var k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None))
            {
                if (k.KeyId == "key_stage3_fan") key3Fan = k;
                else if (k.KeyId == "key_stage3_bookshelf") key3Shelf = k;
            }
            AssertPlayerRaycastHits(key3Shelf, new Vector3(-1.15f, 1.40f, 1.98f), "Stage3 Bookshelf Key");
            AssertPlayerRaycastHits(key3Fan, new Vector3(0.35f, 1.61f, 0.35f), "Stage3 Fan Key");
            foreach (var kh in Object.FindObjectsByType<KeyholeController>(FindObjectsSortMode.None))
            {
                AssertPlayerRaycastHits(kh, kh.transform.position + kh.transform.forward * 1.1f, $"Stage3 {kh.ObjectName}");
            }

            // --- STAGE 4 ---
            yield return LoadRoom("Stage4_Room");
            var vase4 = Object.FindAnyObjectByType<MovableVase>();
            var key4 = Object.FindAnyObjectByType<KeyItem>();
            var kh4 = Object.FindAnyObjectByType<KeyholeController>();
            AssertPlayerRaycastHits(vase4, new Vector3(-0.75f, 1.61f, -0.35f), "Stage4 MovableVase");
            vase4.Interact(InteractionManager.Instance);
            float w = 1.5f;
            while (!vase4.HasMoved && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
            AssertPlayerRaycastHits(key4, new Vector3(-0.75f, 1.61f, -0.35f), "Stage4 Revealed Golden Key");
            AssertPlayerRaycastHits(kh4, kh4.transform.position + kh4.transform.forward * 1.1f, "Stage4 TopKeyhole");

            // --- STAGE 5 ---
            yield return LoadRoom("Stage5_Room");
            var clock5 = Object.FindAnyObjectByType<WallClockController>();
            var pass5 = Object.FindAnyObjectByType<PasswordLockController>();
            AssertPlayerRaycastHits(clock5, new Vector3(-0.35f, 1.61f, 2.0f), "Stage5 WallClock");
            AssertPlayerRaycastHits(pass5, pass5.transform.position + pass5.transform.forward * 1.1f, "Stage5 Keypad");

            // --- STAGE 6 ---
            yield return LoadRoom("Stage6_Room");
            var sw6 = Object.FindAnyObjectByType<FanSwitchController>();
            var dropper6 = Object.FindAnyObjectByType<DroppingKeyController>();
            var key6 = Object.FindAnyObjectByType<KeyItem>();
            var kh6 = Object.FindAnyObjectByType<KeyholeController>();
            AssertPlayerRaycastHits(sw6, new Vector3(-2.10f, 1.61f, 2.20f), "Stage6 Wall Fan Switch");
            sw6.Interact(InteractionManager.Instance);
            w = 2.5f;
            while ((!dropper6.HasDropped || !key6.IsRevealed) && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }
            yield return new WaitForSeconds(0.85f);
            AssertPlayerRaycastHits(key6, new Vector3(0.22f, 1.61f, -0.45f), "Stage6 Dropped Key on Table");
            AssertPlayerRaycastHits(kh6, kh6.transform.position + kh6.transform.forward * 1.1f, "Stage6 TopKeyhole");

            // --- STAGE 7 (All 4 books raycastable, numbers face outward, and books ACTUALLY MOVE & SWAP!) ---
            yield return LoadRoom("Stage7_Room");
            NumberedBook red = null, blue = null, green = null, yellow = null;
            foreach (var b in Object.FindObjectsByType<NumberedBook>(FindObjectsSortMode.None))
            {
                Assert.Greater(Vector3.Dot(-b.transform.forward, Vector3.right), 0.9f, $"{b.ObjectName} spine must face +X toward player!");
                AssertPlayerRaycastHits(b, new Vector3(-1.05f, 1.45f, b.transform.position.z), $"Stage7 {b.ObjectName}");
                if (b.BookColorName == "Red") red = b;
                else if (b.BookColorName == "Blue") blue = b;
                else if (b.BookColorName == "Green") green = b;
                else if (b.BookColorName == "Yellow") yellow = b;
            }
            var clue7 = Object.FindAnyObjectByType<ClueObject>();
            var pass7 = Object.FindAnyObjectByType<PasswordLockController>();
            AssertPlayerRaycastHits(clue7, new Vector3(-0.30f, 1.61f, -0.45f), "Stage7 Order Clue Paper");
            AssertPlayerRaycastHits(pass7, pass7.transform.position + pass7.transform.forward * 1.1f, "Stage7 Keypad");

            // Test physically pulling and swapping books into Yellow -> Red -> Green -> Blue!
            // Initial slots z: Red(0=1.14), Blue(1=1.36), Green(2=1.58), Yellow(3=1.80)
            // Swap Yellow <-> Red -> [Yellow, Blue, Green, Red]
            yellow.Interact(InteractionManager.Instance);
            yield return new WaitForSeconds(0.35f);
            Assert.IsTrue(yellow.IsPulledOut, "Tapping Yellow Book should pull it out smoothly");
            red.Interact(InteractionManager.Instance);
            yield return new WaitForSeconds(0.45f);

            // Swap Blue <-> Red -> [Yellow, Red, Green, Blue] == arranged!
            blue.Interact(InteractionManager.Instance);
            yield return new WaitForSeconds(0.35f);
            red.Interact(InteractionManager.Instance);
            yield return new WaitForSeconds(0.45f);
            Assert.IsTrue(NumberedBook.IsArrangedYellowRedGreenBlue(), "Books must physically rearrange into Yellow -> Red -> Green -> Blue order!");

            // Also test tapping pulled-out book twice enters Inspect zoom cleanly
            yellow.Interact(InteractionManager.Instance);
            yield return new WaitForSeconds(0.35f);
            yellow.Interact(InteractionManager.Instance);
            yield return new WaitForSeconds(0.30f);
            Assert.AreEqual(GameState.Inspecting, GameManager.Instance.CurrentState, "Second tap on pulled book must inspect");
            InteractionManager.Instance.EndInspect();

            // --- STAGE 8 ---
            yield return LoadRoom("Stage8_Room");
            var mirror8 = Object.FindAnyObjectByType<WallMirrorController>();
            var plaque8 = Object.FindAnyObjectByType<ClueObject>();
            var pass8 = Object.FindAnyObjectByType<PasswordLockController>();
            AssertPlayerRaycastHits(mirror8, new Vector3(-0.35f, 1.61f, 2.0f), "Stage8 WallMirror");
            AssertPlayerRaycastHits(plaque8, new Vector3(-1.45f, 1.61f, 2.0f), "Stage8 Mirror Plaque");
            AssertPlayerRaycastHits(pass8, pass8.transform.position + pass8.transform.forward * 1.1f, "Stage8 Keypad");

            // --- STAGE 9 ---
            yield return LoadRoom("Stage9_Room");
            var wireBox = Object.FindAnyObjectByType<WirePuzzleController>();
            var pass9 = Object.FindAnyObjectByType<PasswordLockController>();
            ClueObject wireManual = null, codeClue = null;
            foreach (var c in Object.FindObjectsByType<ClueObject>(FindObjectsSortMode.None))
            {
                if (c.gameObject.name == "WireOrderNote") wireManual = c;
                else if (c.gameObject.name == "PowerCodeCluePaper") codeClue = c;
            }
            AssertPlayerRaycastHits(wireManual, new Vector3(-1.25f, 1.61f, -0.25f), "Stage9 WireOrderNote");
            AssertPlayerRaycastHits(wireBox, new Vector3(-0.75f, 1.61f, -0.25f), "Stage9 WireTerminalBox");
            wireBox.TryConnectWire("Green", out _, out _);
            wireBox.TryConnectWire("Red", out _, out _);
            wireBox.TryConnectWire("Blue", out _, out _);
            AssertPlayerRaycastHits(codeClue, new Vector3(-0.22f, 1.61f, -0.25f), "Stage9 PowerCodeCluePaper");
            AssertPlayerRaycastHits(pass9, pass9.transform.position + pass9.transform.forward * 1.1f, "Stage9 Keypad");

            // --- STAGE 10 (Matchbox NOT blocked by Side Bookshelf + Golden Key visible inside IceBlock!) ---
            yield return LoadRoom("Stage10_Room");
            KeyItem matchbox = null, key10 = null;
            foreach (var k in Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None))
            {
                if (k.KeyId == CandleController.MatchboxItemId) matchbox = k;
                else if (k.KeyId == "key_stage10_final") key10 = k;
            }
            var candle10 = Object.FindAnyObjectByType<CandleController>();
            var ice10 = Object.FindAnyObjectByType<IceBlockController>();
            var kh10 = Object.FindAnyObjectByType<KeyholeController>();

            AssertPlayerRaycastHits(matchbox, new Vector3(-1.25f, 1.35f, 0.25f), "Stage10 Matchbox on Side Bookshelf");
            AssertPlayerRaycastHits(candle10, new Vector3(-0.98f, 1.61f, -0.25f), "Stage10 Candle");
            AssertPlayerRaycastHits(ice10, new Vector3(-0.18f, 1.61f, -0.25f), "Stage10 IceBlock");

            foreach (Renderer r in key10.GetComponentsInChildren<Renderer>(true))
            {
                Assert.IsTrue(r.enabled, "Stage 10 trapped Golden Key must be VISIBLE inside the unmelted ice block at runtime!");
            }

            matchbox.Interact(InteractionManager.Instance);
            candle10.Interact(InteractionManager.Instance);
            candle10.Interact(InteractionManager.Instance);
            candle10.transform.position = ice10.transform.position + Vector3.forward * 0.4f;
            w = 4.0f;
            while (!ice10.IsMelted && w > 0f) { w -= Time.unscaledDeltaTime; yield return null; }

            AssertPlayerRaycastHits(key10, new Vector3(-0.18f, 1.61f, -0.25f), "Stage10 Melted Golden Key");
            AssertPlayerRaycastHits(kh10, kh10.transform.position + kh10.transform.forward * 1.1f, "Stage10 Final Keyhole");
        }
    }
}
