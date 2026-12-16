namespace NeonReels
{
    /// <summary>Reel symbols. The numeric value is the index into the symbol sprite array
    /// (slot-symbol1..4.png = Seven, Cherries, Bell, Bar).</summary>
    public enum SlotSymbol
    {
        Seven = 0,
        Cherries = 1,
        Bell = 2,
        Bar = 3
    }

    public static class SlotSymbols
    {
        public const int Count = 4;

        public static string PluralName(SlotSymbol symbol)
        {
            switch (symbol)
            {
                case SlotSymbol.Seven: return "SEVENS";
                case SlotSymbol.Cherries: return "CHERRIES";
                case SlotSymbol.Bell: return "BELLS";
                case SlotSymbol.Bar: return "BARS";
                default: return "SYMBOLS";
            }
        }
    }
}
