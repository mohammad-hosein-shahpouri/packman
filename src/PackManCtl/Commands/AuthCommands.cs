using System.Text.Json;
using PackManCore.ViewModels.Accounts.GetCurrentUser;
using PackManCore.ViewModels.Accounts.Login;

namespace PackManCtl.Commands;

internal class AuthCommands : BaseCommand
{
    public override async Task HandleAsync(string[] commands)
    {
        switch (commands[1])
        {
            case "login":
                if (commands.Length < 4)
                {
                    Console.WriteLine("Usage: auth login <username> <password>");
                    return;
                }
                await Login(commands[2], commands[3]);
                break;
            case "whoami":
                await WhoAmI();
                break;

            default:
                Console.WriteLine($"Unknown auth command: {commands[1]}");
                break;
        }
    }


    async Task Login(string username, string password)
    {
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
