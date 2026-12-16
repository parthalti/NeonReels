using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NeonReels
{
    /// <summary>
    /// One animated reel. Five symbol cells live inside a RectMask2D window and scroll downward
    /// (see <see cref="ReelStrip"/> for the maths). The result symbol is pinned ahead of the scroll
    /// position and the reel eases to a stop with it centred on the payline.
    /// </summary>
    public sealed class ReelView : MonoBehaviour
    {
        private const int SlotsEachSide = 2;

        [SerializeField] private Image[] cells = new Image[5];
        [SerializeField] private Sprite[] symbolSprites = new Sprite[SlotSymbols.Count];
        [SerializeField] private SlotSymbol initialSymbol = SlotSymbol.Seven;
        [SerializeField] private float cellHeight = NeonReelsLayout.CellHeight;
        [SerializeField, Range(0f, 1f)] private float edgeAlpha = 0.55f;
        [SerializeField] private float stopSeconds = 0.6f;
        [SerializeField] private int stopExtraCells = 3;

        private readonly ReelStrip strip = new ReelStrip(1);
        private float position;
        private int spinCounter;
        private bool initialised;
        private Coroutine pulseRoutine;

        public bool IsSpinning { get; private set; }

        /// <summary>Symbol currently on the payline (the centre of the window).</summary>
        public SlotSymbol CenterSymbol
        {
            get { return strip.SymbolAt(ReelStrip.CenterIndex(position)); }
        }

        private void Awake()
        {
            if (!initialised) ShowSymbol(initialSymbol);
        }

        /// <summary>Instantly shows <paramref name="symbol"/> on the payline, with filler above and below.</summary>
        public void ShowSymbol(SlotSymbol symbol)
        {
            initialised = true;
            strip.ClearPins();
            strip.Reseed(++spinCounter + GetInstanceID());
            strip.Pin(0, symbol);
            position = 0f;
            Render();
        }

        /// <summary>Starts a spin that will stop with <paramref name="result"/> on the payline.</summary>
        public void BeginSpin(SlotSymbol result, float spinSeconds, float cellsPerSecond)
        {
            if (IsSpinning) return;
            RebaseKeepingVisibleSymbols();
            IsSpinning = true;
            StopPulse();
            StartCoroutine(SpinRoutine(result, spinSeconds, cellsPerSecond));
        }

        /// <summary>Aborts a running spin and leaves the reel at rest on its current centre symbol.</summary>
        public void CancelSpin()
        {
            StopAllCoroutines();
            pulseRoutine = null;
            IsSpinning = false;
            position = Mathf.Round(position);
            ResetCellScales();
            Render();
        }

        public void Pulse(float seconds)
        {
            StopPulse();
            pulseRoutine = StartCoroutine(PulseRoutine(seconds));
        }

        public void StopPulse()
        {
            if (pulseRoutine != null) StopCoroutine(pulseRoutine);
            pulseRoutine = null;
            ResetCellScales();
        }

        private IEnumerator SpinRoutine(SlotSymbol result, float spinSeconds, float cellsPerSecond)
        {
            float elapsed = 0f;
            while (elapsed < spinSeconds)
            {
                float dt = Time.deltaTime;
                elapsed += dt;
                position += cellsPerSecond * dt;
                Render();
                yield return null;
            }

            int target = ReelStrip.StopTarget(position, stopExtraCells);
            strip.Pin(target, result);
            float start = position;
            float distance = target - start;
            float t = 0f;
            while (t < stopSeconds)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / stopSeconds);
                position = start + distance * ReelStrip.EaseOutBack(k);
                Render();
                yield return null;
            }

            position = target;
            Render();
            IsSpinning = false;
        }

        private IEnumerator PulseRoutine(float seconds)
        {
            RectTransform centre = CentreCellTransform();
            float t = 0f;
            while (t < seconds)
            {
                t += Time.deltaTime;
                float k = Mathf.Sin(t * Mathf.PI * 6f) * 0.5f + 0.5f;
                if (centre != null) centre.localScale = Vector3.one * (1f + 0.18f * k);
                yield return null;
            }
            ResetCellScales();
            pulseRoutine = null;
        }

        private RectTransform CentreCellTransform()
        {
            int k = cells.Length / 2;
            return (cells != null && k < cells.Length && cells[k] != null) ? cells[k].rectTransform : null;
        }

        private void ResetCellScales()
        {
            if (cells == null) return;
            for (int i = 0; i < cells.Length; i++)
                if (cells[i] != null) cells[i].rectTransform.localScale = Vector3.one;
        }

        /// <summary>Restarts the strip at position 0 but keeps what is on screen, so a new spin
        /// begins seamlessly from the symbols the player last saw.</summary>
        private void RebaseKeepingVisibleSymbols()
        {
            int centre = ReelStrip.CenterIndex(position);
            SlotSymbol[] visible = new SlotSymbol[SlotsEachSide * 2 + 1];
            for (int s = -SlotsEachSide; s <= SlotsEachSide; s++)
                visible[s + SlotsEachSide] = strip.SymbolAt(centre + s);

            strip.ClearPins();
            strip.Reseed(++spinCounter + GetInstanceID());
            for (int s = -SlotsEachSide; s <= SlotsEachSide; s++)
                strip.Pin(s, visible[s + SlotsEachSide]);
            position = 0f;
            Render();
        }

        private Sprite SpriteFor(SlotSymbol symbol)
        {
            int index = (int)symbol;
            return symbolSprites != null && index >= 0 && index < symbolSprites.Length ? symbolSprites[index] : null;
        }

        private void Render()
        {
            if (cells == null) return;
            int baseIndex;
            float fraction;
            ReelStrip.Locate(position, out baseIndex, out fraction);

            for (int k = 0; k < cells.Length; k++)
            {
                Image image = cells[k];
                if (image == null) continue;
                int slot = k - cells.Length / 2;
                float y = ReelStrip.SlotY(slot, fraction, cellHeight);
                image.rectTransform.anchoredPosition = new Vector2(0f, y);
                image.sprite = SpriteFor(strip.SymbolAt(baseIndex + slot));
                Color c = image.color;
                c.a = Mathf.Lerp(1f, edgeAlpha, Mathf.Clamp01(Mathf.Abs(y) / cellHeight));
                image.color = c;
            }
        }
    }
}
