using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public class Stage40MansionController : MonoBehaviour
    {
        public const string Art1KeyId = "art_stage40_key";
        public const string Art2CrystalId = "art_stage40_crystal";
        public const string Art3SymbolId = "art_stage40_symbol";
        public const string Art4MedallionId = "art_stage40_medallion";
        public const string Wing4Password = "4080";

        [SerializeField] private KeyItem wing1Artifact;
        [SerializeField] private KeyItem wing2Artifact;
        [SerializeField] private KeyItem wing3Artifact;
        [SerializeField] private KeyItem wing4Artifact;
        [SerializeField] private PasswordLockController wing4Keypad;
        [SerializeField] private Transform vaultGate;
        [SerializeField] private LockerController ultimateLocker;

        private int wing1Step;
        private int wing2Clicks;
        private int wing3Gears;
        private bool wing1Done;
        private bool wing2Done;
        private bool wing3Done;
        private bool wing4Done;
        private bool vaultOpened;
        private TextMeshProUGUI hudTxt;

        public bool VaultOpened => vaultOpened;

        public void ConfigureMansion(KeyItem a1, KeyItem a2, KeyItem a3, KeyItem a4, PasswordLockController w4Keypad, Transform gate, LockerController locker)
        {
            wing1Artifact = a1; wing2Artifact = a2; wing3Artifact = a3; wing4Artifact = a4;
            wing4Keypad = w4Keypad; vaultGate = gate; ultimateLocker = locker;
            if (wing1Artifact != null) wing1Artifact.SetRevealed(false);
            if (wing2Artifact != null) wing2Artifact.SetRevealed(false);
            if (wing3Artifact != null) wing3Artifact.SetRevealed(false);
            if (wing4Artifact != null) wing4Artifact.SetRevealed(false);
            if (ultimateLocker != null) ultimateLocker.ConfigureExternalLock("Discover all 4 Artifacts across the Mansion Wings and place them on the Central Pedestal.");
        }

        private void Start()
        {
            if (wing4Keypad != null) wing4Keypad.OnPasswordUnlocked += HandleWing4Unlocked;
            if (InventoryManager.Instance != null) InventoryManager.Instance.OnInventoryChanged += RefreshHud;
            EnsureHud();
            RefreshHud();
        }

        private void OnDestroy()
        {
            if (wing4Keypad != null) wing4Keypad.OnPasswordUnlocked -= HandleWing4Unlocked;
            if (InventoryManager.Instance != null) InventoryManager.Instance.OnInventoryChanged -= RefreshHud;
        }

        public void HandleNodeInteraction(Stage40MansionNode node)
        {
            if (node == null) return;
            switch (node.NodeType)
            {
                case MansionNodeType.Wing1AncientRune:
                    if (wing1Done) return;
                    if (node.Index == wing1Step)
                    {
                        wing1Step++;
                        AudioManager.Instance?.PlaySfx(SfxType.KeyInsert);
                        if (wing1Step >= 3)
                        {
                            wing1Done = true;
                            if (wing1Artifact != null) wing1Artifact.SetRevealed(true);
                            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                            UIManager.Instance?.ShowToast("Wing 1 Solved! Collect the ANCIENT KEY!", false, 3.2f);
                        }
                    }
                    else
                    {
                        wing1Step = 0;
                        AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                        UIManager.Instance?.ShowToast("Wing 1 Seal Reset! Activate seals 1 -> 2 -> 3.", true, 2.2f);
                    }
                    break;

                case MansionNodeType.Wing2CrystalPrism:
                    if (wing2Done) return;
                    wing2Clicks++;
                    node.transform.Rotate(0f, 90f, 0f);
                    AudioManager.Instance?.PlaySfx(SfxType.MirrorRotate);
                    if (wing2Clicks >= 2)
                    {
                        wing2Done = true;
                        if (wing2Artifact != null) wing2Artifact.SetRevealed(true);
                        AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                        UIManager.Instance?.ShowToast("Crystal Beam Aligned! Collect the MANSION CRYSTAL!", false, 3.2f);
                    }
                    break;

                case MansionNodeType.Wing3GearDial:
                    if (wing3Done) return;
                    wing3Gears++;
                    node.transform.Rotate(0f, 0f, 60f);
                    AudioManager.Instance?.PlaySfx(SfxType.CraneMove);
                    if (wing3Gears >= 3)
                    {
                        wing3Done = true;
                        if (wing3Artifact != null) wing3Artifact.SetRevealed(true);
                        AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
                        UIManager.Instance?.ShowToast("Clockwork Mechanism Synced! Collect the GOLDEN SYMBOL!", false, 3.2f);
                    }
                    break;

                case MansionNodeType.CentralVaultPedestal:
                    TryPlaceArtifactsOnPedestal();
                    break;
            }
            RefreshHud();
        }

        private void HandleWing4Unlocked()
        {
            if (wing4Done) return;
            wing4Done = true;
            if (wing4Artifact != null) wing4Artifact.SetRevealed(true);
            AudioManager.Instance?.PlaySfx(SfxType.PowerActivated);
            UIManager.Instance?.ShowToast("Wing 4 Vault Open! Collect the SECRET MEDALLION!", false, 3.2f);
            RefreshHud();
        }

        public bool TryPlaceArtifactsOnPedestal()
        {
            if (vaultOpened) return true;
            if (InventoryManager.Instance == null ||
                !InventoryManager.Instance.HasKey(Art1KeyId) ||
                !InventoryManager.Instance.HasKey(Art2CrystalId) ||
                !InventoryManager.Instance.HasKey(Art3SymbolId) ||
                !InventoryManager.Instance.HasKey(Art4MedallionId))
            {
                AudioManager.Instance?.PlaySfx(SfxType.ErrorBuzz);
                UIManager.Instance?.ShowToast("Collect all 4 Mansion Artifacts before activating the Grand Vault!", true, 3.0f);
                return false;
            }

            InventoryManager.Instance.MarkKeyUsed(Art1KeyId);
            InventoryManager.Instance.MarkKeyUsed(Art2CrystalId);
            InventoryManager.Instance.MarkKeyUsed(Art3SymbolId);
            InventoryManager.Instance.MarkKeyUsed(Art4MedallionId);

            vaultOpened = true;
            if (vaultGate != null) vaultGate.localPosition += new Vector3(2.4f, 0f, 0f);
            if (ultimateLocker != null) ultimateLocker.SetExternalMechanismSolved(true);
            StageObjectiveHUD.Instance?.SetStepCompleted(0);
            StageObjectiveHUD.Instance?.SetStepCompleted(1);
            StageObjectiveHUD.Instance?.SetStepCompleted(2);
            AudioManager.Instance?.PlaySfx(SfxType.DoorUnlock);
            UIManager.Instance?.ShowToast("ANCIENT MANSION VAULT OPENED! Unlock the Grand Treasure Locker!", false, 4.0f);
            RefreshHud();
            return true;
        }

        public string GetNextMansionHint()
        {
            if (vaultOpened) return "Step inside the opened Grand Vault and open the Ultimate Treasure Locker!";
            if (InventoryManager.Instance == null || !InventoryManager.Instance.HasKey(Art1KeyId))
                return "Wing 1 (North-West): Activate Ancient Seals 1 -> 2 -> 3 to claim the Ancient Key.";
            if (!InventoryManager.Instance.HasKey(Art2CrystalId))
                return "Wing 2 (North-East): Rotate the Crystal Reflection Prism twice to claim the Crystal.";
            if (!InventoryManager.Instance.HasKey(Art3SymbolId))
                return "Wing 3 (South-West): Turn the Clockwork Wing Dial 3 times to claim the Golden Symbol.";
            if (!InventoryManager.Instance.HasKey(Art4MedallionId))
                return $"Wing 4 (South-East): Enter mansion vault code {Wing4Password} to claim the Secret Medallion.";
            return "Return to the Central Hall Pedestal and place all 4 Artifacts to open the Secret Vault.";
        }

        private void RefreshHud()
        {
            if (hudTxt == null) return;
            var inv = InventoryManager.Instance;
            int cnt = 0;
            if (inv != null)
            {
                if (inv.HasKey(Art1KeyId)) cnt++;
                if (inv.HasKey(Art2CrystalId)) cnt++;
                if (inv.HasKey(Art3SymbolId)) cnt++;
                if (inv.HasKey(Art4MedallionId)) cnt++;
            }
            hudTxt.text = vaultOpened
                ? "GRAND VAULT OPEN — CLAIM FINAL MANSION TREASURE!"
                : $"MANSION ARTIFACTS COLLECTED: {cnt}/4\nAncient Key | Crystal | Golden Symbol | Medallion";
        }

        private void EnsureHud()
        {
            Canvas c = FindAnyObjectByType<Canvas>();
            Transform hud = c != null ? c.transform.Find("HUDPanel") : null;
            if (hud == null) return;
            var card = new GameObject("MansionHudCard", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            card.transform.SetParent(hud, false);
            var rt = card.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -86f); rt.sizeDelta = new Vector2(490f, 64f);
            card.GetComponent<UnityEngine.UI.Image>().color = new Color(0.14f, 0.10f, 0.03f, 0.90f);
            var t = new GameObject("T", typeof(RectTransform), typeof(TextMeshProUGUI));
            t.transform.SetParent(card.transform, false);
            var tr = t.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
            hudTxt = t.GetComponent<TextMeshProUGUI>(); hudTxt.fontSize = 14f; hudTxt.color = Palette.MansionGold; hudTxt.alignment = TextAlignmentOptions.Center;
        }
    }
}
