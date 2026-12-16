using System;
using System.Collections.Generic;

namespace NeonReels
{
    /// <summary>
    /// Pure (engine-free) maths for a scrolling reel. The reel is an endless strip of symbols
    /// addressed by an integer index. The centre of the window shows index floor(p + 0.5)
    /// for scroll position p; slot s (-2..+2) shows index floor(p) + s at height (s - frac) * cell.
    /// Filler symbols are deterministic per seed; the final symbol is "pinned" at a chosen index.
    /// </summary>
    public sealed class ReelStrip
    {
        private readonly Dictionary<int, SlotSymbol> pinned = new Dictionary<int, SlotSymbol>();
        private int seed;

        public ReelStrip(int seed = 1) { this.seed = seed; }

        public void Reseed(int newSeed) { seed = newSeed; }
        public void ClearPins() { pinned.Clear(); }
        public void Pin(int index, SlotSymbol symbol) { pinned[index] = symbol; }

        public SlotSymbol SymbolAt(int index)
        {
            SlotSymbol s;
            if (pinned.TryGetValue(index, out s)) return s;
            return Filler(index, seed);
        }

        public static SlotSymbol Filler(int index, int seed)
        {
            unchecked
            {
                uint x = (uint)index * 2654435761u + (uint)seed * 40503u + 12345u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                x *= 3266489917u;
                x ^= x >> 16;
                return (SlotSymbol)(int)(x % (uint)SlotSymbols.Count);
            }
        }

        public static void Locate(float position, out int baseIndex, out float fraction)
        {
            baseIndex = (int)Math.Floor(position);
            fraction = position - baseIndex;
        }

        /// <summary>Index shown in the centre of the window.</summary>
        public static int CenterIndex(float position)
        {
            return (int)Math.Floor(position + 0.5f);
        }

        /// <summary>Vertical offset (UI units, +up) of slot s for the given fraction.</summary>
        public static float SlotY(int slot, float fraction, float cellHeight)
        {
            return (slot - fraction) * cellHeight;
        }

        /// <summary>First integer index at least minCells ahead of the current position.</summary>
        public static int StopTarget(float position, int minCells)
        {
            return (int)Math.Ceiling(position) + minCells;
        }

        /// <summary>Ease-out with a small overshoot. f(0)=0, f(1)=1.</summary>
        public static float EaseOutBack(float t)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            const float c1 = 0.9f;
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }
    }
}
