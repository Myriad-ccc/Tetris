namespace Tetris
{
    public class ModeSettings
    {
        public Color ForeColor { get; init; }
        public int StartDelay { get; init; }
        public int DelayDecrement { get; init; } // per score
        public int Multiplier { get; init; }
    }
}
