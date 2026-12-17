using System.Collections.Generic;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    public enum SfxType
    {
        UiClick,
        PickupKey,
        KeyInsert,
        WrongAction,
        KeypadBeep,
        LockerUnlock,
        StageComplete,
        Inspect,
        FanStart,
        KeyDrop,
        BookInspect,
        WireConnect,
        PowerActivated,
        MatchStrike,
        IceMelt,
        VictoryFanfare,
        CoinReward,
        CluePurchase,
        SlideDoor,
        WaterFlow,
        LaserBeam,
        StoneGrind,
        SecurityBeep,
        TrapSnap,
        ExplosionBoom,
        AlarmSiren,
        CraneMove,
        HologramLock,
        GravityShift,
        MirrorRotate = StoneGrind,
        DoorUnlock = LockerUnlock,
        ErrorBuzz = WrongAction,
        KeyPickup = PickupKey
    }

    /// <summary>
    /// Manages mystery background music and procedural/clip sound effects with saved volume controls.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Optional Clips (Procedural fallback used if null)")]
        [SerializeField] private AudioClip backgroundMusicClip;
        [SerializeField] private AudioClip victoryMusicClip;
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] private AudioClip unlockClip;
        [SerializeField] private AudioClip clickClip;

        private AudioSource musicSource;
        private AudioSource sfxSource;
        private readonly Dictionary<SfxType, AudioClip> generatedClips = new Dictionary<SfxType, AudioClip>();

        public float MusicVolume { get; private set; } = 0.7f;
        public float SfxVolume { get; private set; } = 0.85f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            BuildFallbackClips();
        }

        private void Start()
        {
            if (SaveManager.Instance != null)
            {
                SetVolumes(SaveManager.Instance.Data.musicVolume, SaveManager.Instance.Data.sfxVolume);
            }
            PlayBackgroundMusic();
        }

        public void SetMusicClip(AudioClip clip, AudioClip victoryClip = null)
        {
            if (victoryClip != null) victoryMusicClip = victoryClip;
            if (clip == null) return;
            backgroundMusicClip = clip;
            if (musicSource != null && musicSource.clip != clip)
            {
                musicSource.clip = clip;
                if (Application.isPlaying) musicSource.Play();
            }
        }

        public void PlayVictoryMusic()
        {
            if (musicSource == null) return;
            AudioClip clip = victoryMusicClip != null ? victoryMusicClip : CreateChimeClip("BGM_Victory", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 1.8f);
            musicSource.clip = clip;
            musicSource.volume = MusicVolume;
            musicSource.Play();
        }

        public void SetClipOverrides(AudioClip pickup, AudioClip unlock, AudioClip click)
        {
            if (pickup != null) pickupClip = pickup;
            if (unlock != null) unlockClip = unlock;
            if (click != null) clickClip = click;
        }

        public void PlayBackgroundMusic()
        {
            AudioClip clip = backgroundMusicClip != null ? backgroundMusicClip : BuildAmbientPadClip();
            if (musicSource.clip == clip && musicSource.isPlaying) return;
            musicSource.clip = clip;
            musicSource.volume = MusicVolume;
            musicSource.Play();
        }

        public void SetVolumes(float musicVol, float sfxVol)
        {
            MusicVolume = Mathf.Clamp01(musicVol);
            SfxVolume = Mathf.Clamp01(sfxVol);
            if (musicSource != null) musicSource.volume = MusicVolume;
            if (sfxSource != null) sfxSource.volume = SfxVolume;
        }

        public void SetPausedDuck(bool paused)
        {
            if (musicSource != null)
            {
                musicSource.volume = paused ? MusicVolume * 0.45f : MusicVolume;
            }
        }

        public void PlaySfx(SfxType type)
        {
            if (sfxSource == null || SfxVolume <= 0.001f) return;
            AudioClip clip = ResolveClip(type);
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip, SfxVolume);
            }
        }

        public void PlayFrequency(float hz, float duration = 0.28f, float volumeScale = 0.42f)
        {
            if (sfxSource == null || SfxVolume <= 0.001f) return;
            AudioClip noteClip = CreateToneClip($"Note_{Mathf.RoundToInt(hz)}", hz, hz, duration, volumeScale);
            sfxSource.PlayOneShot(noteClip, SfxVolume);
        }

        private AudioClip ResolveClip(SfxType type)
        {
            if (type == SfxType.PickupKey && pickupClip != null) return pickupClip;
            if ((type == SfxType.LockerUnlock || type == SfxType.StageComplete) && unlockClip != null) return unlockClip;
            if (type == SfxType.UiClick && clickClip != null) return clickClip;
            return generatedClips.TryGetValue(type, out AudioClip clip) ? clip : null;
        }

        private void BuildFallbackClips()
        {
            generatedClips[SfxType.UiClick]      = CreateToneClip("SFX_UiClick", 680f, 520f, 0.06f, 0.35f);
            generatedClips[SfxType.KeypadBeep]   = CreateToneClip("SFX_Keypad", 920f, 920f, 0.07f, 0.35f);
            generatedClips[SfxType.Inspect]      = CreateToneClip("SFX_Inspect", 420f, 580f, 0.12f, 0.30f);
            generatedClips[SfxType.PickupKey]    = CreateChimeClip("SFX_Pickup", new[] { 784f, 1046.5f }, 0.22f);
            generatedClips[SfxType.KeyInsert]    = CreateToneClip("SFX_KeyInsert", 310f, 540f, 0.18f, 0.45f);
            generatedClips[SfxType.WrongAction]  = CreateToneClip("SFX_Wrong", 170f, 130f, 0.25f, 0.45f);
            generatedClips[SfxType.LockerUnlock]   = CreateChimeClip("SFX_Unlock", new[] { 523.25f, 659.25f, 783.99f }, 0.38f);
            generatedClips[SfxType.StageComplete]  = CreateChimeClip("SFX_StageWin", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.65f);
            generatedClips[SfxType.FanStart]       = CreateToneClip("SFX_FanStart", 110f, 240f, 0.35f, 0.38f);
            generatedClips[SfxType.KeyDrop]        = CreateChimeClip("SFX_KeyDrop", new[] { 980f, 720f }, 0.18f);
            generatedClips[SfxType.BookInspect]    = CreateToneClip("SFX_BookInspect", 360f, 480f, 0.10f, 0.32f);
            generatedClips[SfxType.WireConnect]    = CreateToneClip("SFX_WireConnect", 620f, 880f, 0.12f, 0.38f);
            generatedClips[SfxType.PowerActivated] = CreateChimeClip("SFX_PowerOn", new[] { 440f, 660f, 880f, 1174.66f }, 0.45f);
            generatedClips[SfxType.MatchStrike]    = CreateToneClip("SFX_MatchStrike", 1200f, 450f, 0.18f, 0.36f);
            generatedClips[SfxType.IceMelt]        = CreateToneClip("SFX_IceMelt", 520f, 340f, 0.30f, 0.25f);
            generatedClips[SfxType.VictoryFanfare] = CreateChimeClip("SFX_Victory", new[] { 523.25f, 659.25f, 783.99f, 1046.5f, 1318.5f }, 0.95f);
            generatedClips[SfxType.CoinReward]     = CreateChimeClip("SFX_CoinReward", new[] { 987.77f, 1318.51f, 1567.98f, 2093.0f }, 0.42f);
            generatedClips[SfxType.CluePurchase]   = CreateChimeClip("SFX_CluePurchase", new[] { 587.33f, 880.0f, 1174.66f }, 0.34f);
            generatedClips[SfxType.SlideDoor]      = CreateToneClip("SFX_SlideDoor", 150f, 95f, 0.45f, 0.40f);
            generatedClips[SfxType.WaterFlow]      = CreateToneClip("SFX_WaterFlow", 280f, 420f, 0.45f, 0.28f);
            generatedClips[SfxType.LaserBeam]      = CreateToneClip("SFX_Laser", 1200f, 1480f, 0.16f, 0.34f);
            generatedClips[SfxType.StoneGrind]     = CreateToneClip("SFX_Stone", 130f, 105f, 0.24f, 0.38f);
            generatedClips[SfxType.SecurityBeep]   = CreateChimeClip("SFX_Security", new[] { 784f, 987.77f, 1318.51f }, 0.32f);
            generatedClips[SfxType.TrapSnap]       = CreateToneClip("SFX_Trap", 240f, 90f, 0.22f, 0.45f);
            generatedClips[SfxType.ExplosionBoom]  = CreateToneClip("SFX_Boom", 95f, 45f, 0.55f, 0.55f);
            generatedClips[SfxType.AlarmSiren]     = CreateChimeClip("SFX_Alarm", new[] { 880f, 660f, 880f, 660f }, 0.48f);
            generatedClips[SfxType.CraneMove]      = CreateToneClip("SFX_Crane", 160f, 210f, 0.24f, 0.32f);
            generatedClips[SfxType.HologramLock]   = CreateChimeClip("SFX_Holo", new[] { 587.33f, 880f, 1318.51f }, 0.35f);
            generatedClips[SfxType.GravityShift]   = CreateToneClip("SFX_Gravity", 420f, 140f, 0.38f, 0.42f);
        }

        private static AudioClip CreateToneClip(string name, float startHz, float endHz, float duration, float amp)
        {
            const int sampleRate = 22050;
            int count = Mathf.Max(256, Mathf.RoundToInt(sampleRate * duration));
            float[] samples = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float hz = Mathf.Lerp(startHz, endHz, t);
                phase += 2f * Mathf.PI * hz / sampleRate;
                float env = Mathf.Sin(t * Mathf.PI);
                samples[i] = Mathf.Sin(phase) * env * amp;
            }
            AudioClip clip = AudioClip.Create(name, count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateChimeClip(string name, float[] notes, float totalDuration)
        {
            const int sampleRate = 22050;
            int count = Mathf.Max(512, Mathf.RoundToInt(sampleRate * totalDuration));
            float[] samples = new float[count];
            float noteLen = totalDuration / notes.Length;

            for (int i = 0; i < count; i++)
            {
                float sec = (float)i / sampleRate;
                float sum = 0f;
                for (int n = 0; n < notes.Length; n++)
                {
                    float local = sec - n * noteLen * 0.65f;
                    if (local < 0f) continue;
                    float env = Mathf.Exp(-local * 6.5f) * Mathf.Min(1f, local * 40f);
                    sum += Mathf.Sin(2f * Mathf.PI * notes[n] * local) * env * 0.25f;
                }
                samples[i] = Mathf.Clamp(sum, -0.9f, 0.9f);
            }
            AudioClip clip = AudioClip.Create(name, count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip BuildAmbientPadClip()
        {
            const int sampleRate = 22050;
            const float duration = 6f;
            int count = Mathf.RoundToInt(sampleRate * duration);
            float[] samples = new float[count];
            float[] freqs = { 110f, 164.81f, 196f, 261.63f };
            for (int i = 0; i < count; i++)
            {
                float sec = (float)i / sampleRate;
                float mod = 0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * (sec / duration));
                float v = 0f;
                for (int f = 0; f < freqs.Length; f++)
                {
                    v += Mathf.Sin(2f * Mathf.PI * freqs[f] * sec) * 0.06f;
                }
                samples[i] = v * mod;
            }
            AudioClip clip = AudioClip.Create("BGM_MysteryPad", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
