namespace NeonReels
{
    /// <summary>
    /// Layout constants derived from the supplied artwork (pixel measurements of slot-machine1..5.png,
    /// all 816x624). Window rectangles were measured from the transparent holes in slot-machine4.png:
    /// x = 229 / 359 / 489, y = 246, each 108 x 210. Pure floats so they can be unit-tested anywhere.
    /// </summary>
    public static class NeonReelsLayout
    {
        // Canvas reference (design) size. The scaler "fits" this box on any aspect ratio.
        public const float ReferenceWidth = 1000f;
        public const float ReferenceHeight = 1080f;

        public const float ArtWidth = 816f;
        public const float ArtHeight = 624f;

        public const float WindowWidth = 108f;
        public const float WindowHeight = 210f;
        public const float WindowTopPx = 246f;
        public static readonly float[] WindowLeftPx = { 229f, 359f, 489f };

        public const float SymbolSize = 96f;
        public const float CellHeight = 105f;

        // Lever arm (slot-machine2.png): opaque bbox x 673..764, y 296..565 (inclusive).
        public const float LeverLeftPx = 673f;
        public const float LeverTopPx = 296f;
        public const float LeverWidth = 92f;
        public const float LeverHeight = 270f;

        // Payline spans from the left edge of reel 1 to the right edge of reel 3.
        public const float PaylineThickness = 4f;

        // Vertical placement (canvas units, origin = canvas centre, +y up).
        public const float TitleY = 470f;
        public const float CabinetY = 70f;
        public const float ScorePanelY = -300f;
        public const float StatusY = -385f;
        public const float ButtonsY = -470f;
        public const float ButtonOffsetX = 170f;

        public static float ReelX(int index)
        {
            return WindowLeftPx[index] + WindowWidth / 2f - ArtWidth / 2f;
        }

        public static float ReelY
        {
            get { return CabinetY + ArtHeight / 2f - (WindowTopPx + WindowHeight / 2f); }
        }

        public static float PaylineX
        {
            get { return (WindowLeftPx[0] + WindowLeftPx[2] + WindowWidth) / 2f - ArtWidth / 2f; }
        }

        public static float PaylineWidth
        {
            get { return WindowLeftPx[2] + WindowWidth - WindowLeftPx[0]; }
        }

        public static float LeverX
        {
            get { return LeverLeftPx + LeverWidth / 2f - ArtWidth / 2f; }
        }

        public static float LeverY
        {
            get { return CabinetY + ArtHeight / 2f - (LeverTopPx + LeverHeight / 2f); }
        }

        /// <summary>CanvasScaler.matchWidthOrHeight that fits the whole reference box on screen
        /// (0 = match width for tall/narrow screens, 1 = match height for wide screens).</summary>
        public static float ComputeMatch(float screenWidth, float screenHeight)
        {
            if (screenWidth <= 0f || screenHeight <= 0f) return 0.5f;
            float screenAspect = screenWidth / screenHeight;
            float referenceAspect = ReferenceWidth / ReferenceHeight;
            return screenAspect >= referenceAspect ? 1f : 0f;
        }
    }
}
