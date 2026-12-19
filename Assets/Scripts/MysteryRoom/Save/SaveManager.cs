using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    [Serializable]
    public class StageProgressSnapshot
    {
        public int stageNumber;
        public System.Collections.Generic.List<string> solvedPuzzles = new System.Collections.Generic.List<string>();
        public System.Collections.Generic.List<string> collectedKeys = new System.Collections.Generic.List<string>();
        public System.Collections.Generic.List<string> insertedKeyholes = new System.Collections.Generic.List<string>();
    }

    [Serializable]
    public class PlayerSaveData
    {
        public string playerId = "local_player";
        public string playerName = "Detective";
        public int highestUnlockedStage = 1;
        public bool[] completedStages = new bool[100];
        public float[] bestCompletionTimes = new float[100];
        public int coinBalance = 0;
        public bool[] stageRewardsClaimed = new bool[100];
        public StageRewardData[] stageRewardRecords = new StageRewardData[100];
        public int totalCluesPurchased = 0;
        public string[] persistentClueNotes = new string[100];
        public System.Collections.Generic.List<StageProgressSnapshot> stageSnapshots = new System.Collections.Generic.List<StageProgressSnapshot>();
        public float musicVolume = 0.7f;
        public float sfxVolume = 0.85f;
        public float lookSensitivity = 1.0f;
        public long lastSavedUnixUtc = 0;
    }

    /// <summary>
    /// Interface for cloud progress sync (Firebase Auth + Firestore/Realtime DB).
    /// </summary>
    public interface ICloudSaveProvider
    {
        bool IsSignedIn { get; }
        string ProviderStatus { get; }
        Task<bool> SignInAnonymouslyAsync();
        Task<bool> UploadProgressAsync(PlayerSaveData data);
        Task<PlayerSaveData> DownloadProgressAsync();
    }

    /// <summary>
    /// Firebase integration adapter. Compiles cleanly before Firebase SDK import, and activates
    /// full Firebase Auth + Cloud Firestore sync when FIREBASE_ENABLED scripting define is added.
    /// </summary>
    public class FirebaseSyncService : ICloudSaveProvider
    {
        public bool IsSignedIn { get; private set; }
        public string ProviderStatus { get; private set; } = "Local Mode (Firebase SDK ready)";

        public async Task<bool> SignInAnonymouslyAsync()
        {
#if FIREBASE_ENABLED
            try
            {
                var auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
                if (auth.CurrentUser == null)
                {
                    await auth.SignInAnonymouslyAsync();
                }
                IsSignedIn = auth.CurrentUser != null;
                ProviderStatus = IsSignedIn ? $"Firebase Connected ({auth.CurrentUser.UserId})" : "Firebase Sign-In Failed";
                return IsSignedIn;
            }
            catch (Exception ex)
            {
                ProviderStatus = $"Firebase Error: {ex.Message}";
                return false;
            }
#else
            await Task.CompletedTask;
            IsSignedIn = false;
            ProviderStatus = "Local Save Active (Add Firebase SDK + FIREBASE_ENABLED for Cloud Sync)";
            return false;
#endif
        }

        public async Task<bool> UploadProgressAsync(PlayerSaveData data)
        {
#if FIREBASE_ENABLED
            if (!IsSignedIn) await SignInAnonymouslyAsync();
            var auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
            if (auth.CurrentUser == null) return false;

            var db = Firebase.Firestore.FirebaseFirestore.DefaultInstance;
            string json = JsonUtility.ToJson(data);
            var docRef = db.Collection("players").Document(auth.CurrentUser.UserId);
            await docRef.SetAsync(new System.Collections.Generic.Dictionary<string, object>
            {
                { "saveJson", json },
                { "highestUnlockedStage", data.highestUnlockedStage },
                { "updatedAt", DateTimeOffset.UtcNow.ToUnixTimeSeconds() }
            });
            ProviderStatus = "Synced to Firebase Cloud";
            return true;
#else
            await Task.CompletedTask;
            return false;
#endif
        }

        public async Task<PlayerSaveData> DownloadProgressAsync()
        {
#if FIREBASE_ENABLED
            if (!IsSignedIn) await SignInAnonymouslyAsync();
            var auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
            if (auth.CurrentUser == null) return null;

            var db = Firebase.Firestore.FirebaseFirestore.DefaultInstance;
            var snap = await db.Collection("players").Document(auth.CurrentUser.UserId).GetSnapshotAsync();
            if (snap.Exists && snap.TryGetValue("saveJson", out string json))
            {
                return JsonUtility.FromJson<PlayerSaveData>(json);
            }
            return null;
#else
            await Task.CompletedTask;
            return null;
#endif
        }
    }

    /// <summary>
    /// Manages persistent local save data and optional Firebase cloud synchronization.
    /// Guarantees completed stages remain permanently unlocked.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        public const int MaxSupportedStages = 100;
        public const int MaxTrackableUnlockStage = 100;
        public const int MaxRewardStages = 100;
        private const string SaveFileName = "mystery_room_save.json";
        private const string PrefsFallbackKey = "MysteryRoom_SaveJson";

        public static SaveManager Instance { get; private set; }
        public PlayerSaveData Data { get; private set; }
        public ICloudSaveProvider CloudProvider { get; private set; }

        public event Action OnProgressChanged;

        private string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CloudProvider = new FirebaseSyncService();
            Load();
        }

        public void Load()
        {
            PlayerSaveData loaded = null;
            try
            {
                if (File.Exists(SaveFilePath))
                {
                    string json = File.ReadAllText(SaveFilePath);
                    loaded = JsonUtility.FromJson<PlayerSaveData>(json);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"SaveManager file read fallback: {ex.Message}");
            }

            if (loaded == null && PlayerPrefs.HasKey(PrefsFallbackKey))
            {
                loaded = JsonUtility.FromJson<PlayerSaveData>(PlayerPrefs.GetString(PrefsFallbackKey));
            }

            Data = loaded ?? new PlayerSaveData();
            NormalizeData();
        }

        private void NormalizeData()
        {
            if (Data.completedStages == null || Data.completedStages.Length < MaxRewardStages)
            {
                bool[] resized = new bool[MaxRewardStages];
                if (Data.completedStages != null)
                    Array.Copy(Data.completedStages, resized, Mathf.Min(Data.completedStages.Length, MaxRewardStages));
                Data.completedStages = resized;
            }
            if (Data.bestCompletionTimes == null || Data.bestCompletionTimes.Length < MaxRewardStages)
            {
                float[] resized = new float[MaxRewardStages];
                if (Data.bestCompletionTimes != null)
                    Array.Copy(Data.bestCompletionTimes, resized, Mathf.Min(Data.bestCompletionTimes.Length, MaxRewardStages));
                Data.bestCompletionTimes = resized;
            }
            if (Data.stageRewardsClaimed == null || Data.stageRewardsClaimed.Length < MaxRewardStages)
            {
                bool[] resized = new bool[MaxRewardStages];
                if (Data.stageRewardsClaimed != null)
                    Array.Copy(Data.stageRewardsClaimed, resized, Mathf.Min(Data.stageRewardsClaimed.Length, MaxRewardStages));
                Data.stageRewardsClaimed = resized;
            }
            if (Data.stageRewardRecords == null || Data.stageRewardRecords.Length < MaxRewardStages)
            {
                StageRewardData[] resized = new StageRewardData[MaxRewardStages];
                if (Data.stageRewardRecords != null)
                    Array.Copy(Data.stageRewardRecords, resized, Mathf.Min(Data.stageRewardRecords.Length, MaxRewardStages));
                Data.stageRewardRecords = resized;
            }
            if (Data.persistentClueNotes == null || Data.persistentClueNotes.Length < MaxRewardStages)
            {
                string[] resized = new string[MaxRewardStages];
                if (Data.persistentClueNotes != null)
                    Array.Copy(Data.persistentClueNotes, resized, Mathf.Min(Data.persistentClueNotes.Length, MaxRewardStages));
                Data.persistentClueNotes = resized;
            }
            for (int i = 0; i < MaxRewardStages; i++)
            {
                Data.stageRewardRecords[i].stageId = i + 1;
                if (Data.stageRewardRecords[i].rewardClaimed) Data.stageRewardsClaimed[i] = true;
                else Data.stageRewardRecords[i].rewardClaimed = Data.stageRewardsClaimed[i];
            }
            if (Data.stageSnapshots == null)
                Data.stageSnapshots = new System.Collections.Generic.List<StageProgressSnapshot>();
            Data.coinBalance = Mathf.Max(0, Data.coinBalance);
            Data.totalCluesPurchased = Mathf.Max(0, Data.totalCluesPurchased);

            // Completed stages must never cause earlier or unlocked stages to re-lock.
            int impliedUnlocked = 1;
            for (int i = 0; i < MaxSupportedStages; i++)
            {
                if (Data.completedStages[i])
                {
                    impliedUnlocked = Mathf.Max(impliedUnlocked, Mathf.Min(MaxTrackableUnlockStage, i + 2));
                }
            }
            Data.highestUnlockedStage = Mathf.Clamp(Mathf.Max(Data.highestUnlockedStage, impliedUnlocked), 1, MaxTrackableUnlockStage);
        }

        public void Save()
        {
            NormalizeData();
            Data.lastSavedUnixUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string json = JsonUtility.ToJson(Data, true);
            PlayerPrefs.SetString(PrefsFallbackKey, json);
            PlayerPrefs.Save();
            try
            {
                File.WriteAllText(SaveFilePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"SaveManager file write warning: {ex.Message}");
            }
            OnProgressChanged?.Invoke();
            _ = CloudProvider.UploadProgressAsync(Data);
        }

        public bool IsStageUnlocked(int stageNumber)
        {
            if (stageNumber < 1 || stageNumber > MaxTrackableUnlockStage) return false;
            if (stageNumber == 1) return true;
            if (IsStageCompleted(stageNumber) || IsStageCompleted(stageNumber - 1)) return true;
            return stageNumber <= Data.highestUnlockedStage;
        }

        public bool IsStageCompleted(int stageNumber)
        {
            int idx = stageNumber - 1;
            return idx >= 0 && idx < Data.completedStages.Length && Data.completedStages[idx];
        }

        public void MarkStageCompleted(int stageNumber, float elapsedSeconds)
        {
            int idx = stageNumber - 1;
            if (idx < 0 || idx >= MaxSupportedStages) return;

            Data.completedStages[idx] = true;
            if (elapsedSeconds > 0f && (Data.bestCompletionTimes[idx] <= 0f || elapsedSeconds < Data.bestCompletionTimes[idx]))
            {
                Data.bestCompletionTimes[idx] = elapsedSeconds;
            }

            if (stageNumber < MaxTrackableUnlockStage)
            {
                Data.highestUnlockedStage = Mathf.Max(Data.highestUnlockedStage, stageNumber + 1);
            }
            ClearStageSnapshot(stageNumber);
            Save();
        }

        public StageProgressSnapshot GetStageSnapshot(int stageNumber)
        {
            if (Data == null) return null;
            if (Data.stageSnapshots == null) Data.stageSnapshots = new System.Collections.Generic.List<StageProgressSnapshot>();
            for (int i = 0; i < Data.stageSnapshots.Count; i++)
                if (Data.stageSnapshots[i].stageNumber == stageNumber) return Data.stageSnapshots[i];
            var snap = new StageProgressSnapshot { stageNumber = stageNumber };
            Data.stageSnapshots.Add(snap);
            return snap;
        }

        public void RecordPuzzleSolved(int stageNumber, string puzzleId)
        {
            if (string.IsNullOrEmpty(puzzleId)) return;
            var s = GetStageSnapshot(stageNumber);
            if (s != null && !s.solvedPuzzles.Contains(puzzleId)) { s.solvedPuzzles.Add(puzzleId); Save(); }
        }

        public void RecordCollectedKey(int stageNumber, string keyId)
        {
            if (string.IsNullOrEmpty(keyId)) return;
            var s = GetStageSnapshot(stageNumber);
            if (s != null && !s.collectedKeys.Contains(keyId)) { s.collectedKeys.Add(keyId); Save(); }
        }

        public void RecordInsertedKeyhole(int stageNumber, string keyholeId)
        {
            if (string.IsNullOrEmpty(keyholeId)) return;
            var s = GetStageSnapshot(stageNumber);
            if (s != null && !s.insertedKeyholes.Contains(keyholeId)) { s.insertedKeyholes.Add(keyholeId); Save(); }
        }

        public bool IsPuzzlePreviouslySolved(int stageNumber, string puzzleId)
        {
            var s = GetStageSnapshot(stageNumber);
            return s != null && s.solvedPuzzles.Contains(puzzleId);
        }

        public bool IsKeyPreviouslyCollected(int stageNumber, string keyId)
        {
            var s = GetStageSnapshot(stageNumber);
            return s != null && s.collectedKeys.Contains(keyId);
        }

        public bool IsKeyholePreviouslyInserted(int stageNumber, string keyholeId)
        {
            var s = GetStageSnapshot(stageNumber);
            return s != null && s.insertedKeyholes.Contains(keyholeId);
        }

        public void ClearStageSnapshot(int stageNumber)
        {
            if (Data == null || Data.stageSnapshots == null) return;
            Data.stageSnapshots.RemoveAll(x => x.stageNumber == stageNumber);
        }

        public int GetCoinBalance()
        {
            return Data != null ? Mathf.Max(0, Data.coinBalance) : 0;
        }

        public string GetPersistentClue(int slotIndex)
        {
            if (Data == null || Data.persistentClueNotes == null || slotIndex < 0 || slotIndex >= Data.persistentClueNotes.Length)
                return string.Empty;
            return Data.persistentClueNotes[slotIndex] ?? string.Empty;
        }

        public void SetPersistentClue(int slotIndex, string value)
        {
            if (Data == null) return;
            NormalizeData();
            if (slotIndex < 0 || slotIndex >= Data.persistentClueNotes.Length) return;
            Data.persistentClueNotes[slotIndex] = value ?? string.Empty;
            Save();
        }

        public bool IsStageRewardClaimed(int stageNumber)
        {
            int idx = stageNumber - 1;
            if (Data == null || idx < 0 || idx >= MaxRewardStages) return false;
            return Data.stageRewardsClaimed[idx] || Data.stageRewardRecords[idx].rewardClaimed;
        }

        /// <summary>
        /// Atomically claims the coin reward for a stage once and saves immediately.
        /// Returns false if already claimed or invalid stage ID.
        /// </summary>
        public bool TryClaimStageReward(int stageNumber, int rewardAmount)
        {
            int idx = stageNumber - 1;
            if (Data == null || idx < 0 || idx >= MaxRewardStages || rewardAmount <= 0) return false;
            if (IsStageRewardClaimed(stageNumber)) return false;

            Data.stageRewardsClaimed[idx] = true;
            Data.stageRewardRecords[idx].stageId = stageNumber;
            Data.stageRewardRecords[idx].rewardClaimed = true;
            Data.coinBalance = Mathf.Max(0, Data.coinBalance) + rewardAmount;
            Save();
            return true;
        }

        public bool TrySpendCoins(int cost, int stageNumber = 0, string purchasedClueText = null)
        {
            if (Data == null || cost <= 0) return false;
            if (Data.coinBalance < cost) return false;

            Data.coinBalance -= cost;
            Data.totalCluesPurchased++;
            int idx = stageNumber - 1;
            if (idx >= 0 && idx < MaxRewardStages)
            {
                Data.stageRewardRecords[idx].stageId = stageNumber;
                Data.stageRewardRecords[idx].cluePurchasesCount++;
                if (!string.IsNullOrEmpty(purchasedClueText))
                {
                    Data.stageRewardRecords[idx].lastPurchasedClue = purchasedClueText;
                }
            }
            Save();
            return true;
        }

        public void SetSettings(float musicVol, float sfxVol, float lookSens)
        {
            Data.musicVolume = Mathf.Clamp01(musicVol);
            Data.sfxVolume = Mathf.Clamp01(sfxVol);
            Data.lookSensitivity = Mathf.Clamp(lookSens, 0.3f, 2.5f);
            Save();
        }

        public void SetPlayerName(string newName)
        {
            Data.playerName = string.IsNullOrWhiteSpace(newName) ? "Detective" : newName.Trim();
            Save();
        }

        public void ResetAllProgress()
        {
            Data = new PlayerSaveData
            {
                playerName = Data.playerName,
                musicVolume = Data.musicVolume,
                sfxVolume = Data.sfxVolume,
                lookSensitivity = Data.lookSensitivity
            };
            Save();
        }

        public async void SyncWithCloud()
        {
            await CloudProvider.SignInAnonymouslyAsync();
            var remote = await CloudProvider.DownloadProgressAsync();
            if (remote != null)
            {
                // Merge monotonically so completed stages are never lost
                for (int i = 0; i < MaxRewardStages; i++)
                {
                    if (remote.completedStages != null && i < remote.completedStages.Length && remote.completedStages[i])
                    {
                        Data.completedStages[i] = true;
                    }
                    if (remote.stageRewardsClaimed != null && i < remote.stageRewardsClaimed.Length && remote.stageRewardsClaimed[i])
                    {
                        Data.stageRewardsClaimed[i] = true;
                        Data.stageRewardRecords[i].rewardClaimed = true;
                    }
                }
                Data.coinBalance = Mathf.Max(Data.coinBalance, remote.coinBalance);
                Data.highestUnlockedStage = Mathf.Max(Data.highestUnlockedStage, remote.highestUnlockedStage);
                Save();
            }
            else
            {
                await CloudProvider.UploadProgressAsync(Data);
            }
            OnProgressChanged?.Invoke();
        }
    }
}
