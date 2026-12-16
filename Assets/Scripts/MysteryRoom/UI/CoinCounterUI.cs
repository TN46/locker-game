using System.Collections;
using TMPro;
using UnityEngine;

namespace MysteryRoomPuzzle
{
    /// <summary>
    /// Permanent top-right gold Coin Counter UI with smooth number-counting and bounce animation.
    /// Remains visible across Main Menu, Stage Selection, and Gameplay HUD.
    /// </summary>
    public class CoinCounterUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI coinBalanceText;
        [SerializeField] private RectTransform punchTarget;
        [SerializeField] private RectTransform coinIconTarget;

        private int displayedBalance;
        private int targetBalance;
        private Coroutine countCoroutine;
        private bool hasInitialized;

        public int DisplayedBalance => displayedBalance;
        public int TargetBalance => targetBalance;
        public RectTransform IconTargetRect => coinIconTarget != null ? coinIconTarget : punchTarget;

        public void ConfigureCounter(TextMeshProUGUI balanceTmp, RectTransform cardRect, RectTransform iconRect)
        {
            coinBalanceText = balanceTmp;
            punchTarget = cardRect;
            coinIconTarget = iconRect;
        }

        private void Start()
        {
            int initial = SaveManager.Instance != null ? SaveManager.Instance.GetCoinBalance() : 0;
            SetImmediate(initial);

            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.OnCoinBalanceChanged += HandleCoinBalanceChanged;
            }
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.OnProgressChanged += SyncFromSave;
            }
        }

        private void OnEnable()
        {
            if (hasInitialized)
            {
                SyncFromSave();
            }
        }

        private void OnDestroy()
        {
            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.OnCoinBalanceChanged -= HandleCoinBalanceChanged;
            }
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.OnProgressChanged -= SyncFromSave;
            }
        }

        public void SetImmediate(int balance)
        {
            hasInitialized = true;
            targetBalance = Mathf.Max(0, balance);
            displayedBalance = targetBalance;
            if (countCoroutine != null)
            {
                StopCoroutine(countCoroutine);
                countCoroutine = null;
            }
            if (punchTarget != null) punchTarget.localScale = Vector3.one;
            UpdateLabel(displayedBalance);
        }

        public void SyncFromSave()
        {
            if (SaveManager.Instance == null) return;
            int saved = SaveManager.Instance.GetCoinBalance();
            if (saved != targetBalance)
            {
                AnimateToBalance(saved);
            }
        }

        private void HandleCoinBalanceChanged(int previousBalance, int newBalance)
        {
            AnimateToBalance(newBalance);
        }

        public void AnimateToBalance(int newBalance)
        {
            targetBalance = Mathf.Max(0, newBalance);
            if (!gameObject.activeInHierarchy)
            {
                SetImmediate(targetBalance);
                return;
            }

            if (countCoroutine != null) StopCoroutine(countCoroutine);
            countCoroutine = StartCoroutine(AnimateCountRoutine(displayedBalance, targetBalance));
        }

        private IEnumerator AnimateCountRoutine(int from, int to)
        {
            const float duration = 0.55f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(elapsed / duration);
                float smooth = 1f - Mathf.Pow(1f - u, 3f);
                displayedBalance = Mathf.RoundToInt(Mathf.Lerp(from, to, smooth));
                UpdateLabel(displayedBalance);

                if (punchTarget != null)
                {
                    float pulse = 1f + Mathf.Sin(u * Mathf.PI) * 0.14f;
                    punchTarget.localScale = new Vector3(pulse, pulse, 1f);
                }
                yield return null;
            }

            displayedBalance = to;
            UpdateLabel(to);
            if (punchTarget != null) punchTarget.localScale = Vector3.one;
            countCoroutine = null;
        }

        private void UpdateLabel(int value)
        {
            if (coinBalanceText != null)
            {
                coinBalanceText.text = value.ToString();
            }
        }
    }
}
