using UnityEngine;

namespace NeonReels
{
    /// <summary>Production random source (uniform). Unity's integer Range is max-exclusive.</summary>
    public sealed class UnitySymbolRandom : ISymbolRandom
    {
        public SlotSymbol NextSymbol()
        {
            return (SlotSymbol)Random.Range(0, SlotSymbols.Count);
        }
    }
}
