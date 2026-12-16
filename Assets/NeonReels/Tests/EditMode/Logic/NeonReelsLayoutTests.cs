using NUnit.Framework;

namespace NeonReels.Tests
{
    [TestFixture]
    public class NeonReelsLayoutTests
    {
        // Expected values come from measuring the transparent windows of slot-machine4.png
        // (see tools/verify_art_layout.py, which re-derives them from the PNG files).
        [Test]
        public void ReelCentresMatchMeasuredWindows()
        {
            Assert.AreEqual(-125f, NeonReelsLayout.ReelX(0), 1e-4f);
            Assert.AreEqual(5f, NeonReelsLayout.ReelX(1), 1e-4f);
            Assert.AreEqual(135f, NeonReelsLayout.ReelX(2), 1e-4f);
            Assert.AreEqual(31f, NeonReelsLayout.ReelY, 1e-4f);
        }

        [Test]
        public void ReelsAreEvenlySpaced()
        {
            float g1 = NeonReelsLayout.ReelX(1) - NeonReelsLayout.ReelX(0);
            float g2 = NeonReelsLayout.ReelX(2) - NeonReelsLayout.ReelX(1);
            Assert.AreEqual(g1, g2, 1e-4f);
            Assert.AreEqual(130f, g1, 1e-4f);
        }

        [Test]
        public void PaylineSpansAllThreeWindows()
        {
            Assert.AreEqual(368f, NeonReelsLayout.PaylineWidth, 1e-4f);
            Assert.AreEqual(5f, NeonReelsLayout.PaylineX, 1e-4f);
        }

        [Test]
        public void LeverPlacementMatchesArt()
        {
            Assert.AreEqual(311f, NeonReelsLayout.LeverX, 1e-4f);
            Assert.AreEqual(-49f, NeonReelsLayout.LeverY, 1e-4f);
        }

        [Test]
        public void SymbolFitsInsideWindowWidth()
        {
            Assert.LessOrEqual(NeonReelsLayout.SymbolSize, NeonReelsLayout.WindowWidth);
            Assert.AreEqual(NeonReelsLayout.WindowHeight / 2f, NeonReelsLayout.CellHeight, 1e-4f);
        }

        [Test]
        public void WholeLayoutFitsInsideReferenceCanvas()
        {
            float halfH = NeonReelsLayout.ReferenceHeight / 2f;
            float halfW = NeonReelsLayout.ReferenceWidth / 2f;
            Assert.LessOrEqual(NeonReelsLayout.TitleY + 40f, halfH);
            Assert.GreaterOrEqual(NeonReelsLayout.ButtonsY - 40f, -halfH);
            Assert.LessOrEqual(NeonReelsLayout.ArtWidth / 2f, halfW);
            // cabinet must not overlap the score panel
            float cabinetBottom = NeonReelsLayout.CabinetY - NeonReelsLayout.ArtHeight / 2f;
            Assert.Greater(cabinetBottom, NeonReelsLayout.ScorePanelY + 50f);
        }

        [TestCase(1920f, 1080f, 1f)]   // 16:9 landscape  -> fit height
        [TestCase(2560f, 1080f, 1f)]   // ultrawide       -> fit height
        [TestCase(1080f, 1920f, 0f)]   // phone portrait  -> fit width
        [TestCase(800f, 600f, 1f)]     // 4:3             -> fit height (4:3 > 1000:1080)
        [TestCase(1000f, 1080f, 1f)]   // exact reference
        [TestCase(900f, 1080f, 0f)]    // narrower than reference
        public void CanvasScalerMatchFitsReferenceBox(float w, float h, float expected)
        {
            Assert.AreEqual(expected, NeonReelsLayout.ComputeMatch(w, h), 1e-6f);
        }

        [Test]
        public void ZeroSizedScreenDoesNotThrowOrProduceNaN()
        {
            Assert.AreEqual(0.5f, NeonReelsLayout.ComputeMatch(0f, 0f), 1e-6f);
        }
    }
}
