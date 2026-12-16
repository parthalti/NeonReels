using System;

namespace NeonReels
{
    /// <summary>Game rules, independent of Unity scene objects and animation.
    /// Virtual points only - there is no real-money functionality.</summary>
    public sealed class SlotGameModel
    {
        public const int SpinCost = 10;
        public const int StartingScore = 100;

        public const int SevenPayout = 100;
        public const int CherriesPayout = 60;
        public const int BellPayout = 40;
        public const int BarPayout = 25;

        private readonly ISymbolRandom random;

        public int Score { get; private set; }
        public int SpinsPlayed { get; private set; }
        public bool HasSpun { get; private set; }
        public SpinResult LastResult { get; private set; }

        public SlotGameModel(ISymbolRandom random, int startingScore = StartingScore)
        {
            if (random == null) throw new ArgumentNullException("random");
            this.random = random;
            Score = Math.Max(0, startingScore);
        }

        public bool CanSpin { get { return Score >= SpinCost; } }

        /// <summary>Pays SpinCost, draws three symbols and credits any award.
        /// Symbols are drawn before any state changes, so a failing random source
        /// cannot leave the score debited.</summary>
        public SpinResult Spin()
        {
            if (!CanSpin) throw new InvalidOperationException("Not enough points to spin.");

            SlotSymbol left = random.NextSymbol();
            SlotSymbol middle = random.NextSymbol();
            SlotSymbol right = random.NextSymbol();

            int award = (left == middle && middle == right) ? PayoutFor(left) : 0;
            Score = Score - SpinCost + award;
            SpinsPlayed++;
            HasSpun = true;
            LastResult = new SpinResult(left, middle, right, award);
            return LastResult;
        }

        /// <summary>New Game: score back to StartingScore (100) and statistics cleared.</summary>
        public void Reset()
        {
            Score = StartingScore;
            SpinsPlayed = 0;
            HasSpun = false;
            LastResult = default(SpinResult);
        }

        /// <summary>Award for three identical symbols.</summary>
        public static int PayoutFor(SlotSymbol symbol)
        {
            switch (symbol)
            {
                case SlotSymbol.Seven: return SevenPayout;
                case SlotSymbol.Cherries: return CherriesPayout;
                case SlotSymbol.Bell: return BellPayout;
                case SlotSymbol.Bar: return BarPayout;
                default: return 0;
            }
        }
    }
}
