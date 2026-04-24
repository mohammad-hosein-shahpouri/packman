using System.Text;
using System.Text.Json;
using PackMan.Domain.ViewModels.Accounts.GetCurrentUser;
using PackMan.Domain.ViewModels.Accounts.Login;

namespace PackMan.Control.Commands;

internal class AuthCommands : BaseCommand
{
    public override async Task HandleAsync(string[] commands)
    {
        switch (commands[1])
        {
            case "login":
                if (commands.Length < 3)
                {
                    Console.WriteLine("Usage: auth login <username>");
                    return;
                }
                await Login(commands[2]);
                break;
            case "whoami":
                await WhoAmI();
                break;

            default:
                Console.WriteLine($"Unknown auth command: {commands[1]}");
                break;
        }
    }


    async Task Login(string username)
    {

        string password = "";
        if (Flags.PasswordStdin)
        {
            using var reader = new StreamReader(Console.OpenStandardInput());
            password = (await reader.ReadToEndAsync()).Trim();
        }
        else
        {
            Console.Write($"Password for user ({username}): ");
            var sb = new StringBuilder();
            do
            {
                var key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Enter) break;
                if (key.Key == ConsoleKey.Backspace && sb.Length > 0) sb.Remove(sb.Length - 1, 1);
                else if (!char.IsControl(key.KeyChar)) sb.Append(key.KeyChar);
            } while (true);
            Console.WriteLine();
            password = sb.ToString();
        }

        var loginRequest = new LoginRequest()
        {
            UserNameOrEmail = username,
            Password = password
        };

        var response = await new SocketCommunicator()
            .SendPostAsync<LoginRequest, LoginResponse>("/api/accounts/login", loginRequest);

        if (response.Succeeded)
        {
            Console.WriteLine("Login successful!");
            File.WriteAllText($"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}/.packman/auth",
                JsonSerializer.Serialize(response.Data)
            );
        }
        else
        {
            foreach (var message in response.Messages)
                Console.WriteLine(message);
        }

    }


    public async Task WhoAmI()
    {
        if (!Globals.IsAuthenticated)
        {
            Console.WriteLine($"You are not authenticated");
            return;
        }

        var response = await new SocketCommunicator()
            .SendGetAsync<GetCurrentUserResponse>("/api/accounts/");
        if (response.Succeeded)
        {
            Console.WriteLine($"You are logged in as: {response.Data!.UserName}");
        }
        else
        {
            foreach (var message in response.Messages)
                Console.WriteLine(message);
        }
    }
}
