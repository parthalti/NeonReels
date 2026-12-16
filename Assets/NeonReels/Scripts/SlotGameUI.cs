using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NeonReels
{
    /// <summary>Connects the UI to the engine-free <see cref="SlotGameModel"/>.
    /// Virtual points only - no real-money wagering.</summary>
    public sealed class SlotGameUI : MonoBehaviour
    {
        public const string ScorePrefix = "POINTS  ";
        public const string MsgReady = "PRESS SPIN OR PULL THE LEVER";
        public const string MsgSpinning = "SPINNING...";
        public const string MsgNoMatch = "NO MATCH - TRY AGAIN";
        public const string MsgNewGame = "NEW GAME - 100 POINTS";
        public const string MsgOutOfPoints = "NO MATCH - OUT OF POINTS. PRESS NEW GAME";
        public const string MsgNotEnough = "NOT ENOUGH POINTS (NEED 10) - PRESS NEW GAME";

        public static string WinMessage(SlotSymbol symbol, int award)
        {
            string head = symbol == SlotSymbol.Seven ? "JACKPOT! " : "WIN! ";
            return head + "THREE " + SlotSymbols.PluralName(symbol) + "  +" + award + " POINTS";
        }

        [Header("Reels")]
        [SerializeField] private ReelView[] reels = new ReelView[3];

        [Header("HUD")]
        [SerializeField] private Text scoreText;
        [SerializeField] private Text statusText;
        [SerializeField] private Button spinButton;
        [SerializeField] private Button resetButton;

        [Header("Lever & payline (optional)")]
        [SerializeField] private Button leverButton;
        [SerializeField] private GameObject leverUp;
        [SerializeField] private GameObject leverDown;
        [SerializeField] private Image paylineImage;

        [Header("Timing")]
        [SerializeField] private float firstReelSpinSeconds = 0.8f;
        [SerializeField] private float reelStaggerSeconds = 0.4f;
        [SerializeField] private float reelCellsPerSecond = 16f;

        private static readonly SlotSymbol[] InitialSymbols = { SlotSymbol.Seven, SlotSymbol.Cherries, SlotSymbol.Bell };
        private static readonly Color PaylineIdle = new Color(1f, 0.45f, 0.2f, 0.55f);
        private static readonly Color PaylineWin = new Color(1f, 0.95f, 0.4f, 1f);

        private SlotGameModel model;
        private bool spinning;
        private int displayedScore;

        public bool IsSpinning { get { return spinning; } }
        public int Score { get { return model != null ? model.Score : 0; } }
        public SlotGameModel Model { get { return model; } }
        public string StatusMessage { get { return statusText != null ? statusText.text : string.Empty; } }
        public string ScoreLabel { get { return scoreText != null ? scoreText.text : string.Empty; } }

        public SlotSymbol[] CenterSymbols
        {
            get
            {
                var result = new SlotSymbol[3];
                for (int i = 0; i < 3 && reels != null && i < reels.Length; i++)
                    if (reels[i] != null) result[i] = reels[i].CenterSymbol;
                return result;
            }
        }

        private void Awake()
        {
            model = new SlotGameModel(new UnitySymbolRandom());
            if (spinButton != null) spinButton.onClick.AddListener(OnSpinClicked);
            if (resetButton != null) resetButton.onClick.AddListener(ResetGame);
            if (leverButton != null) leverButton.onClick.AddListener(OnSpinClicked);
            ShowInitialSymbols();
            SetLever(false);
            ClearWinFx();
            Refresh();
            SetStatus(MsgReady);
        }

        private void OnDestroy()
        {
            if (spinButton != null) spinButton.onClick.RemoveListener(OnSpinClicked);
            if (resetButton != null) resetButton.onClick.RemoveListener(ResetGame);
            if (leverButton != null) leverButton.onClick.RemoveListener(OnSpinClicked);
        }

        /// <summary>Test seam: replaces the random source, keeping the current score.</summary>
        public void UseRandomSource(ISymbolRandom source)
        {
            int score = model != null ? model.Score : SlotGameModel.StartingScore;
            model = new SlotGameModel(source, score);
            Refresh();
        }

        private void OnSpinClicked() { Spin(); }

        /// <summary>Starts a spin. Returns false if a spin is running or the player cannot afford one.</summary>
        public bool Spin()
        {
            if (spinning || model == null) return false;
            if (!model.CanSpin)
            {
                SetStatus(MsgNotEnough);
                return false;
            }
            StartCoroutine(SpinRoutine());
            return true;
        }

        private IEnumerator SpinRoutine()
        {
            spinning = true;
            ClearWinFx();

            int scoreBefore = model.Score;
            SpinResult result = model.Spin();            // cost paid + award credited inside the model
            displayedScore = scoreBefore - SlotGameModel.SpinCost;   // HUD shows the cost immediately
            SetStatus(MsgSpinning);
            Refresh();
            StartCoroutine(LeverRoutine());

            SlotSymbol[] symbols = { result.Left, result.Middle, result.Right };
            for (int i = 0; i < 3 && reels != null && i < reels.Length; i++)
                if (reels[i] != null)
                    reels[i].BeginSpin(symbols[i], firstReelSpinSeconds + i * reelStaggerSeconds, reelCellsPerSecond);

            while (AnyReelSpinning()) yield return null;

            if (result.Award > 0) yield return AnimateScore(displayedScore, model.Score, 0.4f);
            displayedScore = model.Score;

            spinning = false;
            Refresh();

            if (result.IsWin)
            {
                SetStatus(WinMessage(result.Left, result.Award));
                StartCoroutine(WinFxRoutine());
            }
            else if (!model.CanSpin)
            {
                SetStatus(MsgOutOfPoints);
                StartCoroutine(PromptResetRoutine());
            }
            else
            {
                SetStatus(MsgNoMatch);
            }
        }

        /// <summary>New Game: cancels any running spin and restores 100 points.</summary>
        public void ResetGame()
        {
            StopAllCoroutines();
            if (reels != null)
                for (int i = 0; i < reels.Length; i++)
                    if (reels[i] != null) reels[i].CancelSpin();
            spinning = false;
            model.Reset();
            displayedScore = model.Score;
            ShowInitialSymbols();
            SetLever(false);
            ClearWinFx();
            Refresh();
            SetStatus(MsgNewGame);
        }

        private bool AnyReelSpinning()
        {
            if (reels == null) return false;
            for (int i = 0; i < reels.Length; i++)
                if (reels[i] != null && reels[i].IsSpinning) return true;
            return false;
        }

        private void ShowInitialSymbols()
        {
            if (reels == null) return;
            for (int i = 0; i < reels.Length && i < InitialSymbols.Length; i++)
                if (reels[i] != null) reels[i].ShowSymbol(InitialSymbols[i]);
        }

        private IEnumerator LeverRoutine()
        {
            SetLever(true);
            yield return new WaitForSeconds(0.25f);
            SetLever(false);
        }

        private void SetLever(bool pulled)
        {
            if (leverUp != null) leverUp.SetActive(!pulled);
            if (leverDown != null) leverDown.SetActive(pulled);
        }

        private IEnumerator AnimateScore(int from, int to, float seconds)
        {
            float t = 0f;
            while (t < seconds)
            {
                t += Time.deltaTime;
                displayedScore = Mathf.RoundToInt(Mathf.Lerp(from, to, Mathf.Clamp01(t / seconds)));
                SetScoreLabel(displayedScore);
                yield return null;
            }
            displayedScore = to;
            SetScoreLabel(to);
        }

        private IEnumerator WinFxRoutine()
        {
            const float seconds = 1.6f;
            if (reels != null)
                for (int i = 0; i < reels.Length; i++)
                    if (reels[i] != null) reels[i].Pulse(seconds);

            float t = 0f;
            while (t < seconds)
            {
                t += Time.deltaTime;
                float k = Mathf.Sin(t * Mathf.PI * 6f) * 0.5f + 0.5f;
                if (paylineImage != null) paylineImage.color = Color.Lerp(PaylineIdle, PaylineWin, k);
                yield return null;
            }
            if (paylineImage != null) paylineImage.color = PaylineIdle;
        }

        private IEnumerator PromptResetRoutine()
        {
            if (resetButton == null) yield break;
            float t = 0f;
            while (true)
            {
                t += Time.deltaTime;
                float k = Mathf.Sin(t * Mathf.PI * 2f) * 0.5f + 0.5f;
                resetButton.transform.localScale = Vector3.one * (1f + 0.07f * k);
                yield return null;
            }
        }

        private void ClearWinFx()
        {
            if (reels != null)
                for (int i = 0; i < reels.Length; i++)
                    if (reels[i] != null) reels[i].StopPulse();
            if (paylineImage != null) paylineImage.color = PaylineIdle;
            if (resetButton != null) resetButton.transform.localScale = Vector3.one;
        }

        private void Refresh()
        {
            SetScoreLabel(spinning ? displayedScore : model.Score);
            if (spinButton != null) spinButton.interactable = !spinning && model.CanSpin;
            if (leverButton != null) leverButton.interactable = !spinning;
            if (resetButton != null) resetButton.interactable = true;
        }

        private void SetScoreLabel(int value)
        {
            if (scoreText != null) scoreText.text = ScorePrefix + value;
        }

        private void SetStatus(string message)
        {
            if (statusText != null) statusText.text = message;
        }
    }
}
