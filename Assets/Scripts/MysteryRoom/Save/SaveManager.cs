using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    [Serializable]
    public class PlayerSaveData
    {
        public string playerId = "local_player";
        public string playerName = "Detective";
        public int highestUnlockedStage = 1;
        public bool[] completedStages = new bool[3];
        public float[] bestCompletionTimes = new float[3];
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
        public const int MaxSupportedStages = 3;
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
            if (Data.completedStages == null || Data.completedStages.Length < MaxSupportedStages)
            {
                bool[] resized = new bool[MaxSupportedStages];
                if (Data.completedStages != null)
                    Array.Copy(Data.completedStages, resized, Mathf.Min(Data.completedStages.Length, MaxSupportedStages));
                Data.completedStages = resized;
            }
            if (Data.bestCompletionTimes == null || Data.bestCompletionTimes.Length < MaxSupportedStages)
            {
                float[] resized = new float[MaxSupportedStages];
                if (Data.bestCompletionTimes != null)
                    Array.Copy(Data.bestCompletionTimes, resized, Mathf.Min(Data.bestCompletionTimes.Length, MaxSupportedStages));
                Data.bestCompletionTimes = resized;
            }

            // Completed stages must never cause earlier or unlocked stages to re-lock.
            int impliedUnlocked = 1;
            for (int i = 0; i < MaxSupportedStages; i++)
            {
                if (Data.completedStages[i])
                {
                    impliedUnlocked = Mathf.Max(impliedUnlocked, Mathf.Min(MaxSupportedStages, i + 2));
                }
            }
            Data.highestUnlockedStage = Mathf.Clamp(Mathf.Max(Data.highestUnlockedStage, impliedUnlocked), 1, MaxSupportedStages);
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
            if (stageNumber < 1 || stageNumber > MaxSupportedStages) return false;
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

            if (stageNumber < MaxSupportedStages)
            {
                Data.highestUnlockedStage = Mathf.Max(Data.highestUnlockedStage, stageNumber + 1);
            }
            Save();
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
                for (int i = 0; i < MaxSupportedStages; i++)
                {
                    if (remote.completedStages != null && i < remote.completedStages.Length && remote.completedStages[i])
                    {
                        Data.completedStages[i] = true;
                    }
                }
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
