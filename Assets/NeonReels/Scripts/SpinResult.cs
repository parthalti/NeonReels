namespace NeonReels
{
    public struct SpinResult
    {
        public readonly SlotSymbol Left;
        public readonly SlotSymbol Middle;
        public readonly SlotSymbol Right;
        public readonly bool IsWin;
        public readonly int Award;

        public SpinResult(SlotSymbol left, SlotSymbol middle, SlotSymbol right, int award)
        {
            Left = left;
            Middle = middle;
            Right = right;
            Award = award;
            IsWin = left == middle && middle == right;
        }

        public override string ToString()
        {
            return Left + "-" + Middle + "-" + Right + (IsWin ? " WIN +" + Award : " no match");
        }
    }
}
