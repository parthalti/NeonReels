using System;
using System.Collections.Generic;
using NUnit.Framework;
using NeonReels;

namespace NeonReels.Tests
{
    [TestFixture]
    public class SlotGameModelTests
    {
        private static SlotGameModel ModelWith(int start, params SlotSymbol[] symbols)
        {
            return new SlotGameModel(new SequenceSymbolRandom(symbols), start);
        }

        // ---- constants / initial state -------------------------------------------------
        [Test] public void StartsWith100Points() { Assert.AreEqual(100, ModelWith(100).Score); }
        [Test] public void SpinCostIsTen() { Assert.AreEqual(10, SlotGameModel.SpinCost); }
        [Test] public void NegativeStartingScoreIsClampedToZero() { Assert.AreEqual(0, ModelWith(-50).Score); }
        [Test] public void NullRandomIsRejected()
        {
            Assert.Throws<ArgumentNullException>(() => new SlotGameModel(null));
        }

        // ---- payouts (every symbol) ----------------------------------------------------
        [TestCase(SlotSymbol.Seven, 100)]
        [TestCase(SlotSymbol.Cherries, 60)]
        [TestCase(SlotSymbol.Bell, 40)]
        [TestCase(SlotSymbol.Bar, 25)]
        public void ThreeMatchingSymbolsPayTheTableAmount(SlotSymbol symbol, int payout)
        {
            var model = ModelWith(100, symbol, symbol, symbol);
            SpinResult r = model.Spin();
            Assert.IsTrue(r.IsWin);
            Assert.AreEqual(payout, r.Award);
            Assert.AreEqual(payout, SlotGameModel.PayoutFor(symbol));
            Assert.AreEqual(100 - 10 + payout, model.Score);
        }

        // ---- non-matching outcomes -----------------------------------------------------
        [Test]
        public void NonMatchingSymbolsAwardNothing()
        {
            var model = ModelWith(100, SlotSymbol.Seven, SlotSymbol.Bell, SlotSymbol.Bar);
            SpinResult r = model.Spin();
            Assert.IsFalse(r.IsWin);
            Assert.AreEqual(0, r.Award);
            Assert.AreEqual(90, model.Score);
        }

        [Test]
        public void TwoOfAKindIsNotAWin_AnyPosition()
        {
            var cases = new[]
            {
                new[] { SlotSymbol.Seven, SlotSymbol.Seven, SlotSymbol.Bell },
                new[] { SlotSymbol.Seven, SlotSymbol.Bell, SlotSymbol.Seven },
                new[] { SlotSymbol.Bell, SlotSymbol.Seven, SlotSymbol.Seven },
            };
            foreach (var c in cases)
            {
                var model = ModelWith(100, c);
                SpinResult r = model.Spin();
                Assert.IsFalse(r.IsWin, r.ToString());
                Assert.AreEqual(0, r.Award);
                Assert.AreEqual(90, model.Score);
            }
        }

        [Test]
        public void ExhaustiveAll64Outcomes_WinOnlyWhenAllThreeEqual_ScoreIsExact()
        {
            int wins = 0, total = 0, totalPayout = 0;
            for (int a = 0; a < SlotSymbols.Count; a++)
            for (int b = 0; b < SlotSymbols.Count; b++)
            for (int c = 0; c < SlotSymbols.Count; c++)
            {
                var model = ModelWith(100, (SlotSymbol)a, (SlotSymbol)b, (SlotSymbol)c);
                SpinResult r = model.Spin();
                bool shouldWin = a == b && b == c;
                int expectedAward = shouldWin ? SlotGameModel.PayoutFor((SlotSymbol)a) : 0;
                Assert.AreEqual(shouldWin, r.IsWin, r.ToString());
                Assert.AreEqual(expectedAward, r.Award, r.ToString());
                Assert.AreEqual(100 - 10 + expectedAward, model.Score, r.ToString());
                Assert.AreEqual((SlotSymbol)a, r.Left);
                Assert.AreEqual((SlotSymbol)b, r.Middle);
                Assert.AreEqual((SlotSymbol)c, r.Right);
                total++; if (shouldWin) wins++; totalPayout += expectedAward;
            }
            Assert.AreEqual(64, total);
            Assert.AreEqual(4, wins);
            Assert.AreEqual(225, totalPayout); // 100 + 60 + 40 + 25
        }

        [Test]
        public void TheoreticalReturnToPlayerIsDocumented()
        {
            // 225 total payout over 64 equally likely outcomes, 10 points staked per spin.
            double rtp = (225.0 / 64.0) / SlotGameModel.SpinCost;
            Assert.AreEqual(0.3516, rtp, 0.0001);
        }

        // ---- score deduction -----------------------------------------------------------
        [Test]
        public void SpinCostsTenPointsAndCountsTheSpin()
        {
            var model = ModelWith(100, SlotSymbol.Bar, SlotSymbol.Bell, SlotSymbol.Seven);
            model.Spin();
            Assert.AreEqual(90, model.Score);
            Assert.AreEqual(1, model.SpinsPlayed);
            Assert.IsTrue(model.HasSpun);
        }

        [Test]
        public void ConsecutiveSpinsDeductCumulatively()
        {
            var seq = new List<SlotSymbol>();
            for (int i = 0; i < 5; i++) { seq.Add(SlotSymbol.Seven); seq.Add(SlotSymbol.Bell); seq.Add(SlotSymbol.Bar); }
            var model = new SlotGameModel(new SequenceSymbolRandom(seq));
            for (int i = 1; i <= 5; i++)
            {
                model.Spin();
                Assert.AreEqual(100 - 10 * i, model.Score);
            }
            Assert.AreEqual(5, model.SpinsPlayed);
        }

        [Test]
        public void LastResultIsRecorded()
        {
            var model = ModelWith(100, SlotSymbol.Bell, SlotSymbol.Bell, SlotSymbol.Bell);
            model.Spin();
            Assert.IsTrue(model.LastResult.IsWin);
            Assert.AreEqual(40, model.LastResult.Award);
        }

        // ---- insufficient points -------------------------------------------------------
        [TestCase(0)]
        [TestCase(5)]
        [TestCase(9)]
        public void CannotSpinBelowTenPoints(int score)
        {
            var model = ModelWith(score, SlotSymbol.Seven, SlotSymbol.Seven, SlotSymbol.Seven);
            Assert.IsFalse(model.CanSpin);
            Assert.Throws<InvalidOperationException>(() => model.Spin());
            Assert.AreEqual(score, model.Score, "score must be untouched by a refused spin");
            Assert.AreEqual(0, model.SpinsPlayed);
        }

        [Test]
        public void ExactlyTenPointsAllowsOneSpinThenZero()
        {
            var model = ModelWith(10, SlotSymbol.Seven, SlotSymbol.Bell, SlotSymbol.Bar);
            Assert.IsTrue(model.CanSpin);
            model.Spin();
            Assert.AreEqual(0, model.Score);
            Assert.IsFalse(model.CanSpin);
        }

        [Test]
        public void RefusedSpinDoesNotConsumeRandomSymbols()
        {
            var rnd = new SequenceSymbolRandom(new[] { SlotSymbol.Seven, SlotSymbol.Seven, SlotSymbol.Seven });
            var model = new SlotGameModel(rnd, 5);
            Assert.Throws<InvalidOperationException>(() => model.Spin());
            Assert.AreEqual(3, rnd.Remaining);
        }

        [Test]
        public void PlayingTenLosingSpinsExhaustsPointsAndNeverGoesNegative()
        {
            var seq = new List<SlotSymbol>();
            for (int i = 0; i < 10; i++) { seq.Add(SlotSymbol.Seven); seq.Add(SlotSymbol.Bell); seq.Add(SlotSymbol.Bar); }
            var model = new SlotGameModel(new SequenceSymbolRandom(seq));
            for (int i = 0; i < 10; i++) model.Spin();
            Assert.AreEqual(0, model.Score);
            Assert.IsFalse(model.CanSpin);
            Assert.Throws<InvalidOperationException>(() => model.Spin());
            Assert.AreEqual(0, model.Score);
        }

        [Test]
        public void ScoreCanLandBetweenZeroAndNine_WhenBarPayoutsLeaveRemainder()
        {
            // 25-point BAR wins make non-multiples of 10 possible: 100 -> 115 -> 105 ... -> 5.
            var seq = new List<SlotSymbol>
            {
                SlotSymbol.Bar, SlotSymbol.Bar, SlotSymbol.Bar // 100-10+25 = 115
            };
            for (int i = 0; i < 11; i++) { seq.Add(SlotSymbol.Seven); seq.Add(SlotSymbol.Bell); seq.Add(SlotSymbol.Bar); }
            var model = new SlotGameModel(new SequenceSymbolRandom(seq));
            model.Spin();
            Assert.AreEqual(115, model.Score);
            for (int i = 0; i < 11; i++) model.Spin();
            Assert.AreEqual(5, model.Score);
            Assert.IsFalse(model.CanSpin);
        }

        // ---- exception safety ----------------------------------------------------------
        [Test]
        public void FailingRandomSourceLeavesStateUntouched()
        {
            // Only two symbols available: the third draw throws.
            var model = ModelWith(100, SlotSymbol.Seven, SlotSymbol.Seven);
            Assert.Throws<InvalidOperationException>(() => model.Spin());
            Assert.AreEqual(100, model.Score);
            Assert.AreEqual(0, model.SpinsPlayed);
            Assert.IsFalse(model.HasSpun);
        }

        // ---- reset ---------------------------------------------------------------------
        [Test]
        public void ResetRestores100PointsAndClearsStatistics()
        {
            var seq = new List<SlotSymbol>();
            for (int i = 0; i < 4; i++) { seq.Add(SlotSymbol.Seven); seq.Add(SlotSymbol.Bell); seq.Add(SlotSymbol.Bar); }
            var model = new SlotGameModel(new SequenceSymbolRandom(seq));
            for (int i = 0; i < 4; i++) model.Spin();
            Assert.AreEqual(60, model.Score);
            model.Reset();
            Assert.AreEqual(100, model.Score);
            Assert.AreEqual(0, model.SpinsPlayed);
            Assert.IsFalse(model.HasSpun);
            Assert.IsTrue(model.CanSpin);
        }

        [Test]
        public void ResetAfterRunningOutOfPointsAllowsPlayingAgain()
        {
            var seq = new List<SlotSymbol>();
            for (int i = 0; i < 11; i++) { seq.Add(SlotSymbol.Seven); seq.Add(SlotSymbol.Bell); seq.Add(SlotSymbol.Bar); }
            var model = new SlotGameModel(new SequenceSymbolRandom(seq));
            for (int i = 0; i < 10; i++) model.Spin();
            Assert.IsFalse(model.CanSpin);
            model.Reset();
            Assert.IsTrue(model.CanSpin);
            model.Spin();
            Assert.AreEqual(90, model.Score);
        }

        [Test]
        public void ResetAlwaysGoesTo100EvenIfConstructedWithAnotherScore()
        {
            var model = ModelWith(3);
            model.Reset();
            Assert.AreEqual(100, model.Score);
        }

        // ---- invariants over many random games ------------------------------------------
        private sealed class SystemRandomSource : ISymbolRandom
        {
            private readonly Random r;
            public SystemRandomSource(int seed) { r = new Random(seed); }
            public SlotSymbol NextSymbol() { return (SlotSymbol)r.Next(0, SlotSymbols.Count); }
        }

        [Test]
        public void Simulation_ScoreAccountingIsExactAndNeverNegative()
        {
            for (int game = 0; game < 200; game++)
            {
                var model = new SlotGameModel(new SystemRandomSource(game));
                int expected = 100;
                while (model.CanSpin)
                {
                    SpinResult r = model.Spin();
                    expected = expected - 10 + r.Award;
                    Assert.AreEqual(expected, model.Score);
                    Assert.GreaterOrEqual(model.Score, 0);
                }
                Assert.Less(model.Score, 10);
            }
        }

        [Test]
        public void SymbolCountMatchesEnum()
        {
            Assert.AreEqual(Enum.GetValues(typeof(SlotSymbol)).Length, SlotSymbols.Count);
        }

        [Test]
        public void SymbolSpriteIndexOrderIsStable()
        {
            // The scene builder wires slot-symbol1..4.png in this order.
            Assert.AreEqual(0, (int)SlotSymbol.Seven);
            Assert.AreEqual(1, (int)SlotSymbol.Cherries);
            Assert.AreEqual(2, (int)SlotSymbol.Bell);
            Assert.AreEqual(3, (int)SlotSymbol.Bar);
        }
    }
}
