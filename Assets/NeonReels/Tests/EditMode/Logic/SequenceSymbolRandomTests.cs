using System;
using NUnit.Framework;

namespace NeonReels.Tests
{
    [TestFixture]
    public class SequenceSymbolRandomTests
    {
        [Test]
        public void ReturnsValuesInOrderThenThrows()
        {
            var r = new SequenceSymbolRandom(new[] { SlotSymbol.Bar, SlotSymbol.Bell });
            Assert.AreEqual(SlotSymbol.Bar, r.NextSymbol());
            Assert.AreEqual(SlotSymbol.Bell, r.NextSymbol());
            Assert.Throws<InvalidOperationException>(() => r.NextSymbol());
        }

        [Test]
        public void NullSequenceIsRejected()
        {
            Assert.Throws<ArgumentNullException>(() => new SequenceSymbolRandom(null));
        }
    }
}
