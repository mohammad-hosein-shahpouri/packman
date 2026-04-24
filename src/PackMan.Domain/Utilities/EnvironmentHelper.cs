namespace PackMan.Domain.Utilities;

public static class EnvironmentHelper
{
    public static bool IsDevelopment => Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
    public static bool IsProduction => Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production";
    public static bool ReloadOnConfigChange => (Environment.GetEnvironmentVariable("PACKMAN_RELOAD_ON_CONFIG_UPDATE") ?? "false").Equals("true", StringComparison.OrdinalIgnoreCase);
    public static string ConfigFilePath => Environment.GetEnvironmentVariable("PACKMAN_CONFIG_FILE_PATH") ?? "/etc/packman/packman.yaml";
}
