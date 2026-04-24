global using static PackMan.Control.Constants.ConsoleColors;

namespace PackMan.Control.Constants;

internal static class ConsoleColors
{
    public static string RESET = "\u001b[0m";

    internal static class ForegroundColors
    {
        public static string RED = "\u001b[31m";
        public static string BLUE = "\u001b[34m";
        public static string GREEN = "\u001b[32m";
        public static string YELLOW = "\u001b[33m";
        public static string BLACK = "\u001b[30m";
        public static string WHITE = "\u001b[37m";
        public static string CYAN = "\u001b[36m";
        public static string MAGENTA = "\u001b[35m";
    }
}
