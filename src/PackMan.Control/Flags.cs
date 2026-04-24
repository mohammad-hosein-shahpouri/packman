namespace PackMan.Control;

internal class Flags
{
    public static void Parse(params IEnumerable<string> flags)
    {
        var socketPathFlag = flags.FirstOrDefault(f => f.StartsWith("--socket-path="));
        if (socketPathFlag != null)
            SocketPath = socketPathFlag["--socket-path=".Length..];

        var passwordStdinFlag = flags.FirstOrDefault(f => f.StartsWith("--password-stdin"));
        if (passwordStdinFlag != null)
            PasswordStdin = true;
    }

    public static string SocketPath { get; private set; } = "/tmp/packman.sock";
    public static bool PasswordStdin { get; private set; } = false;
}
