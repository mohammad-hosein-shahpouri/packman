namespace PackMan.Control;

internal class Globals
{
    public static bool IsAuthenticated => AuthenticationToken != null;
    public static string? AuthenticationToken { get; set; }
}
