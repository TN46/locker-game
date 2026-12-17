using System;
using System.Collections.Generic;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    [Serializable]
    public class KeyData
    {
        public string keyId;
        public string displayName;
        public string description;
        public Sprite icon;
        public Color tintColor = Color.white;
        public bool isUsed;

        public KeyData() { }

        public KeyData(string id, string name, string desc, Sprite ic, Color tint)
        {
            keyId = id;
            displayName = name;
            description = desc;
            icon = ic;
            tintColor = tint;
        }
    }

    /// <summary>
    /// Stores collected keys, tracks selection and usage state, and blocks uncollected/used keys.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        private readonly List<KeyData> collectedKeys = new List<KeyData>();
        private string selectedKeyId;

        public IReadOnlyList<KeyData> CollectedKeys => collectedKeys;
        public string SelectedKeyId => selectedKeyId;

        public KeyData SelectedKey
        {
            get
            {
                if (string.IsNullOrEmpty(selectedKeyId)) return null;
                return GetKey(selectedKeyId);
            }
        }

        public event Action OnInventoryChanged;
        public event Action<KeyData> OnSelectionChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public bool HasKey(string keyId)
        {
            return GetKey(keyId) != null;
        }

        public bool IsKeyAvailable(string keyId)
        {
            KeyData k = GetKey(keyId);
            return k != null && !k.isUsed;
        }

        public KeyData GetKey(string keyId)
        {
            for (int i = 0; i < collectedKeys.Count; i++)
            {
                if (collectedKeys[i].keyId == keyId) return collectedKeys[i];
            }
            return null;
        }

        public bool AddKey(KeyData newKey)
        {
            if (newKey == null || string.IsNullOrEmpty(newKey.keyId)) return false;
            if (HasKey(newKey.keyId)) return false;

            collectedKeys.Add(newKey);
            // Automatically highlight newly collected key if nothing usable is selected
            if (SelectedKey == null || SelectedKey.isUsed)
            {
                selectedKeyId = newKey.keyId;
                OnSelectionChanged?.Invoke(newKey);
            }
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool SelectKey(string keyId)
        {
            KeyData k = GetKey(keyId);
            if (k == null || k.isUsed) return false;

            selectedKeyId = keyId;
            OnSelectionChanged?.Invoke(SelectedKey);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool ToggleKeySelection(string keyId)
        {
            KeyData k = GetKey(keyId);
            if (k == null || k.isUsed) return false;

            selectedKeyId = (selectedKeyId == keyId) ? null : keyId;
            OnSelectionChanged?.Invoke(SelectedKey);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool MarkKeyUsed(string keyId)
        {
            KeyData k = GetKey(keyId);
            if (k == null || k.isUsed) return false;

            k.isUsed = true;
            if (selectedKeyId == keyId)
            {
                selectedKeyId = null;
                // Auto-select next remaining unused key if any
                for (int i = 0; i < collectedKeys.Count; i++)
                {
                    if (!collectedKeys[i].isUsed)
                    {
                        selectedKeyId = collectedKeys[i].keyId;
                        break;
                    }
                }
                OnSelectionChanged?.Invoke(SelectedKey);
            }
            OnInventoryChanged?.Invoke();
            return true;
        }

        public void ClearInventory()
        {
            collectedKeys.Clear();
            selectedKeyId = null;
            OnSelectionChanged?.Invoke(null);
            OnInventoryChanged?.Invoke();
        }
    }
}
