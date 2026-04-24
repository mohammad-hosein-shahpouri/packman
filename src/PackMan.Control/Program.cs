using System.Text.Json;
using PackMan.Control;
using PackMan.Control.Commands;
using PackMan.Domain.ViewModels.Accounts.Login;

Console.Write(RESET);
try
{
    if (!Directory.Exists($"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}/.packman"))
        Directory.CreateDirectory($"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}/.packman");

    await CheckAuthentication();

    var flags = args.Where(w => w.StartsWith("--"));
    var commands = args.Where(w => !w.StartsWith("--")).ToArray();

    Flags.Parse(flags);

    switch (commands[0])
    {
        case "repository":
            await new RepositoryCommands()
                .HandleAsync(commands);
            break;
        case "auth":
            await new AuthCommands()
                .HandleAsync(commands);
            break;
        case "storage":
            await new StorageClassCommands()
                .HandleAsync(commands);
            break;
        default:
            break;
    }
}
catch (Exception)
{
    throw;
}
finally
{
    Console.Write(RESET);
}
static async Task CheckAuthentication()
{
    var authFilePath = $"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}/.packman/auth";
    if (!File.Exists(authFilePath))
        return;

    var authJson = await File.ReadAllTextAsync(authFilePath);
    var authData = JsonSerializer.Deserialize<LoginResponse>(authJson)!;
    if (authData.ValidUntil > DateTime.UtcNow)
        Globals.AuthenticationToken = authData?.Token;
}
