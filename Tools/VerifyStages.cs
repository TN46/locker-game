using System;
using System.Collections;
using System.Threading.Tasks;
using MysteryRoomPuzzle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class VerifyStages
{
    public static string CheckCompileAndMaterials()
    {
        int defaultMatCount = 0;
        foreach (Renderer r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            foreach (Material m in r.sharedMaterials)
            {
                if (m == null || m.name == "Default-Material") defaultMatCount++;
            }
        }
        return $"Scene={SceneManager.GetActiveScene().name}, DefaultMaterials={defaultMatCount}";
    }

    public static async Task<string> VerifyStage1PlayMode()
    {
        // Must be called while in PlayMode on Stage1_Room
        await WaitFrames(3);
        var locker = UnityEngine.Object.FindFirstObjectByType<LockerController>();
        var kh = UnityEngine.Object.FindFirstObjectByType<KeyholeController>();
        var key = UnityEngine.Object.FindFirstObjectByType<KeyItem>();
        var inter = InteractionManager.Instance;
        var inv = InventoryManager.Instance;
        var stage = StageManager.Instance;

        if (locker == null || kh == null || key == null || inter == null || inv == null || stage == null)
            throw new Exception("Stage 1 missing core objects.");

        inv.ClearInventory();
        if (locker.IsOpen) throw new Exception("Stage 1 locker started open!");

        // 1. Try keyhole without key -> must stay locked
        kh.Interact(inter);
        if (kh.IsUnlocked || locker.IsOpen) throw new Exception("Stage 1 unlocked without key!");

        // 2. Inspect Flower Vase
        var vase = GameObject.Find("FlowerVase")?.GetComponent<InteractiveObject>();
        if (vase == null) throw new Exception("FlowerVase InteractiveObject missing!");
        vase.Interact(inter);
        if (GameManager.Instance.CurrentState != GameState.Inspecting) throw new Exception("Inspect state failed!");
        inter.EndInspect();
        if (GameManager.Instance.CurrentState != GameState.Playing) throw new Exception("EndInspect state failed!");

        // 3. Collect hidden key behind vase
        key.Interact(inter);
        if (!inv.HasKey("key_stage1_vase") || inv.SelectedKeyId != "key_stage1_vase")
            throw new Exception("Key collection/selection failed!");

        // 4. Insert key into TopKeyhole
        kh.Interact(inter);
        await WaitSecondsRealtime(2.5f);

        if (!kh.IsUnlocked) throw new Exception("Stage 1 TopKeyhole did not unlock!");
        if (!locker.IsOpen) throw new Exception("Stage 1 Locker did not open!");
        if (!stage.IsStageCompleted) throw new Exception("Stage 1 did not mark completed!");
        if (!SaveManager.Instance.IsStageUnlocked(2)) throw new Exception("Stage 2 was not unlocked!");

        return "STAGE 1 PASS: Vase inspect, hidden key pickup, top keyhole insert, locker open, Stage 2 unlocked.";
    }

    public static async Task<string> VerifyStage2PlayMode()
    {
        await WaitFrames(3);
        var locker = UnityEngine.Object.FindFirstObjectByType<LockerController>();
        var pass = UnityEngine.Object.FindFirstObjectByType<PasswordLockController>();
        var clue = UnityEngine.Object.FindFirstObjectByType<ClueObject>();
        var stage = StageManager.Instance;

        if (locker == null || pass == null || clue == null || stage == null)
            throw new Exception("Stage 2 missing core objects.");

        if (pass.DisplayMask != "123_56") throw new Exception($"Expected mask 123_56, got {pass.DisplayMask}");

        // Wrong passwords must fail
        if (pass.SubmitPassword("123056", out _)) throw new Exception("Wrong password accepted!");
        if (pass.SubmitPassword("123", out _)) throw new Exception("Short password accepted!");
        if (locker.IsOpen) throw new Exception("Stage 2 locker opened on wrong password!");

        // Correct password 123456
        if (!pass.SubmitPassword("123456", out _)) throw new Exception("Correct password 123456 rejected!");
        await WaitSecondsRealtime(2.3f);

        if (!locker.IsOpen || !stage.IsStageCompleted) throw new Exception("Stage 2 locker/completion failed!");
        if (!SaveManager.Instance.IsStageUnlocked(3)) throw new Exception("Stage 3 was not unlocked!");

        return "STAGE 2 PASS: Clue present, 123_56 mask verified, wrong code rejected, 123456 opened vault, Stage 3 unlocked.";
    }

    public static async Task<string> VerifyStage3PlayMode()
    {
        await WaitFrames(3);
        var locker = UnityEngine.Object.FindFirstObjectByType<LockerController>();
        var keyholes = UnityEngine.Object.FindObjectsByType<KeyholeController>(FindObjectsSortMode.None);
        var keys = UnityEngine.Object.FindObjectsByType<KeyItem>(FindObjectsSortMode.None);
        var inter = InteractionManager.Instance;
        var inv = InventoryManager.Instance;
        var stage = StageManager.Instance;

        KeyholeController topKh = null, botKh = null;
        foreach (var k in keyholes)
        {
            if (k.KeyholeId == "top_keyhole") topKh = k;
            else if (k.KeyholeId == "bottom_keyhole") botKh = k;
        }
        KeyItem fanKey = null, shelfKey = null;
        foreach (var k in keys)
        {
            if (k.KeyId == "key_stage3_fan") fanKey = k;
            else if (k.KeyId == "key_stage3_bookshelf") shelfKey = k;
        }

        if (locker == null || topKh == null || botKh == null || fanKey == null || shelfKey == null)
            throw new Exception("Stage 3 missing required keyholes or keys.");

        inv.ClearInventory();
        fanKey.Interact(inter);
        shelfKey.Interact(inter);

        // Wrong mapping test 1: Bookshelf key into TOP keyhole -> MUST FAIL
        inv.SelectKey("key_stage3_bookshelf");
        topKh.Interact(inter);
        if (topKh.IsUnlocked) throw new Exception("Bookshelf key unlocked TOP keyhole (wrong mapping)!");

        // Wrong mapping test 2: Fan key into BOTTOM keyhole -> MUST FAIL
        inv.SelectKey("key_stage3_fan");
        botKh.Interact(inter);
        if (botKh.IsUnlocked) throw new Exception("Fan key unlocked BOTTOM keyhole (wrong mapping)!");

        // Correct mapping 1: Fan key -> TOP keyhole (locker must remain CLOSED)
        inv.SelectKey("key_stage3_fan");
        topKh.Interact(inter);
        await WaitSecondsRealtime(0.9f);
        if (!topKh.IsUnlocked) throw new Exception("Fan key failed to unlock TOP keyhole!");
        if (locker.IsOpen) throw new Exception("Stage 3 locker opened with only 1 keyhole unlocked!");

        // Correct mapping 2: Bookshelf key -> BOTTOM keyhole (locker must now OPEN)
        inv.SelectKey("key_stage3_bookshelf");
        botKh.Interact(inter);
        await WaitSecondsRealtime(2.3f);
        if (!botKh.IsUnlocked || !locker.IsOpen || !stage.IsStageCompleted)
            throw new Exception("Stage 3 locker did not open after BOTH keys inserted!");

        // Verify completed stages never re-lock
        if (!SaveManager.Instance.IsStageUnlocked(1) || !SaveManager.Instance.IsStageUnlocked(2) || !SaveManager.Instance.IsStageUnlocked(3))
            throw new Exception("Stages became re-locked!");

        return "STAGE 3 PASS: Wrong key mappings rejected, single key kept locker closed, Fan->Top + Bookshelf->Bottom opened locker & completed all 3 stages.";
    }

    private static async Task WaitFrames(int count)
    {
        int start = Time.frameCount;
        while (Time.frameCount < start + count) await Task.Yield();
    }

    private static async Task WaitSecondsRealtime(float sec)
    {
        float end = Time.realtimeSinceStartup + sec;
        while (Time.realtimeSinceStartup < end) await Task.Yield();
    }
}
