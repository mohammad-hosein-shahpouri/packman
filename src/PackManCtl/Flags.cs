namespace PackManCtl;

internal class Flags
{
    public static void Parse(params IEnumerable<string> flags)
    {
        var socketPathFlag = flags.FirstOrDefault(f => f.StartsWith("--socket-path="));
        if (socketPathFlag != null)
            SocketPath = socketPathFlag["--socket-path=".Length..];
    }

    public static string SocketPath { get; private set; } = "/tmp/packman.sock";
}
