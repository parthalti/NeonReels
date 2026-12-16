using System;
using System.Collections.Generic;

namespace NeonReels
{
    /// <summary>Deterministic random source for repeatable tests and demos.</summary>
    public sealed class SequenceSymbolRandom : ISymbolRandom
    {
        private readonly Queue<SlotSymbol> sequence;

        public SequenceSymbolRandom(IEnumerable<SlotSymbol> values)
        {
            if (values == null) throw new ArgumentNullException("values");
            sequence = new Queue<SlotSymbol>(values);
        }

        public int Remaining { get { return sequence.Count; } }

        public SlotSymbol NextSymbol()
        {
            if (sequence.Count == 0) throw new InvalidOperationException("The symbol sequence is empty.");
            return sequence.Dequeue();
        }
    }
}
