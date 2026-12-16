using NUnit.Framework;

namespace NeonReels.Tests
{
    [TestFixture]
    public class ReelStripTests
    {
        [Test]
        public void FillerIsDeterministicForSeedAndIndex()
        {
            var a = new ReelStrip(7);
            var b = new ReelStrip(7);
            for (int i = -50; i < 50; i++) Assert.AreEqual(a.SymbolAt(i), b.SymbolAt(i));
        }

        [Test]
        public void FillerUsesAllFourSymbols()
        {
            var strip = new ReelStrip(3);
            var seen = new bool[SlotSymbols.Count];
            for (int i = 0; i < 400; i++) seen[(int)strip.SymbolAt(i)] = true;
            foreach (bool s in seen) Assert.IsTrue(s);
        }

        [Test]
        public void FillerStaysInsideEnumRange()
        {
            for (int seed = 0; seed < 20; seed++)
                for (int i = -300; i < 300; i++)
                {
                    int v = (int)ReelStrip.Filler(i, seed);
                    Assert.IsTrue(v >= 0 && v < SlotSymbols.Count);
                }
        }

        [Test]
        public void PinnedSymbolOverridesFillerAndClearRestoresIt()
        {
            var strip = new ReelStrip(1);
            SlotSymbol original = strip.SymbolAt(10);
            SlotSymbol other = original == SlotSymbol.Bar ? SlotSymbol.Seven : SlotSymbol.Bar;
            strip.Pin(10, other);
            Assert.AreEqual(other, strip.SymbolAt(10));
            strip.ClearPins();
            Assert.AreEqual(original, strip.SymbolAt(10));
        }

        [Test]
        public void LocateSplitsPositionIntoIndexAndFraction()
        {
            int i; float f;
            ReelStrip.Locate(3.25f, out i, out f);
            Assert.AreEqual(3, i); Assert.AreEqual(0.25f, f, 1e-5f);
            ReelStrip.Locate(-0.75f, out i, out f);
            Assert.AreEqual(-1, i); Assert.AreEqual(0.25f, f, 1e-5f);
            ReelStrip.Locate(5f, out i, out f);
            Assert.AreEqual(5, i); Assert.AreEqual(0f, f, 1e-5f);
        }

        [Test]
        public void CenterIndexRoundsToNearest()
        {
            Assert.AreEqual(4, ReelStrip.CenterIndex(4.0f));
            Assert.AreEqual(4, ReelStrip.CenterIndex(4.49f));
            Assert.AreEqual(5, ReelStrip.CenterIndex(4.5f));
            Assert.AreEqual(4, ReelStrip.CenterIndex(3.99f) );
        }

        [Test]
        public void SlotYIsContinuousAcrossAWrap()
        {
            // Just before and just after p crosses an integer, every symbol is at (almost) the same height.
            const float cell = 105f;
            for (int slot = -1; slot <= 2; slot++)
            {
                int bi; float f;
                ReelStrip.Locate(2.9999f, out bi, out f);
                float before = ReelStrip.SlotY(slot, f, cell);
                var s = new ReelStrip(5);
                SlotSymbol shownBefore = s.SymbolAt(bi + slot);
                ReelStrip.Locate(3.0001f, out bi, out f);
                // The symbol that was in `slot` is now in slot-1.
                float after = ReelStrip.SlotY(slot - 1, f, cell);
                SlotSymbol shownAfter = s.SymbolAt(bi + slot - 1);
                Assert.AreEqual(shownBefore, shownAfter);
                Assert.AreEqual(before, after, 0.1f);
            }
        }

        [Test]
        public void ContentMovesDownwardAsPositionIncreases()
        {
            // Slot +1 (above centre) moves toward centre: its y decreases.
            float y0 = ReelStrip.SlotY(1, 0.0f, 105f);
            float y1 = ReelStrip.SlotY(1, 0.5f, 105f);
            Assert.Less(y1, y0);
        }

        [Test]
        public void StopTargetIsBetweenThreeAndFourCellsAhead()
        {
            for (float p = 0f; p < 20f; p += 0.137f)
            {
                int t = ReelStrip.StopTarget(p, 3);
                Assert.GreaterOrEqual(t - p, 3f);
                Assert.Less(t - p, 4f + 1e-4f);
            }
        }

        [Test]
        public void StopTargetIsNotYetVisibleWhenPinned()
        {
            // The pinned final symbol must be beyond the top visible slot (+2) so it cannot pop in.
            for (float p = 0f; p < 20f; p += 0.11f)
            {
                int bi; float f;
                ReelStrip.Locate(p, out bi, out f);
                Assert.Greater(ReelStrip.StopTarget(p, 3), bi + 2);
            }
        }

        [Test]
        public void EaseOutBackHitsEndpointsAndStaysSane()
        {
            Assert.AreEqual(0f, ReelStrip.EaseOutBack(0f), 1e-6f);
            Assert.AreEqual(1f, ReelStrip.EaseOutBack(1f), 1e-6f);
            float max = 0f, prev = 0f; bool monotonicUpToPeak = true;
            for (float t = 0f; t <= 1f; t += 0.01f)
            {
                float v = ReelStrip.EaseOutBack(t);
                if (v > max) max = v;
                if (v < prev - 1e-6f && max < 1.0f) monotonicUpToPeak = false;
                prev = v;
            }
            Assert.IsTrue(monotonicUpToPeak);
            Assert.Less(max, 1.12f, "overshoot should be small");
            Assert.Greater(max, 1.0f, "there should be a slight overshoot");
        }

        [Test]
        public void SimulatedStopAlwaysLandsOnPinnedSymbolAtCentre()
        {
            const float cell = 105f;
            for (int seed = 0; seed < 50; seed++)
            {
                var strip = new ReelStrip(seed);
                SlotSymbol result = (SlotSymbol)(seed % SlotSymbols.Count);
                float p = 0.37f * seed;               // arbitrary mid-spin position
                int target = ReelStrip.StopTarget(p, 3);
                strip.Pin(target, result);
                float start = p, dist = target - start;
                for (float t = 0f; t <= 1.0001f; t += 0.02f)
                {
                    float pos = start + dist * ReelStrip.EaseOutBack(t > 1f ? 1f : t);
                    int bi; float f;
                    ReelStrip.Locate(pos, out bi, out f);
                    // slot 0 must always be within one cell of the window centre
                    Assert.LessOrEqual(System.Math.Abs(ReelStrip.SlotY(0, f, cell)), cell + 0.001f);
                }
                Assert.AreEqual(result, strip.SymbolAt(ReelStrip.CenterIndex(target)));
                int bi2; float f2; ReelStrip.Locate(target, out bi2, out f2);
                Assert.AreEqual(0f, ReelStrip.SlotY(0, f2, cell), 1e-4f);
            }
        }
    }
}
