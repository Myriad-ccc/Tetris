using System.Drawing;
using System.IO;

namespace Tetris
{
    public class GameMode
    {
        public enum Modes
        {
            Easy,
            Medium,
            Hard,
            Insane
        };

        public static Modes CurrentMode { get; set; }

        public static Modes CycleModes() => CurrentMode = (Modes)(((int)CurrentMode + 1) % Enum.GetValues<Modes>().Length);

        public static Modes SavedMode
        {
            get
            {
                var save = MainWindow.statsFile;

                if (!File.Exists(save))
                    return Modes.Easy;

                foreach (var line in File.ReadAllLines(save))
                {
                    if (line.StartsWith("Mode:"))
                    {
                        if (Enum.TryParse<Modes>(line["Mode:".Length..], out var mode))
                            return mode;
                    }
                }
                return Modes.Easy;
            }
        }
    }
}
