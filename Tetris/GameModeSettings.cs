using static Tetris.GameMode;

namespace Tetris
{
    public static class GameModeSettings
    {
        public static Dictionary<Modes, ModeSettings> Settings = new()
        {
            [Modes.Easy] = new ModeSettings
            {
                ForeColor = Colors.LightGreen,
                StartDelay = 1000,
                Multiplier = 1
            },
            [Modes.Medium] = new ModeSettings
            {
                ForeColor = Colors.Yellow,
                StartDelay = 750,
                Multiplier = 2
            },
            [Modes.Hard] = new ModeSettings
            {
                ForeColor = Colors.Orange,
                StartDelay = 500,
                Multiplier = 3
            },
            [Modes.Insane] = new ModeSettings
            {
                ForeColor = Colors.Red,
                StartDelay = 250,
                DelayDecrement = 30,
                Multiplier = 4
            }
        };
    }
}
