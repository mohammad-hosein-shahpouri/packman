using System.Text;
using ConsoleTables;
using PackMan.Domain.ViewModels.Repositories.CreateRepository;
using PackMan.Domain.ViewModels.Repositories.GetRepositoryList;

namespace PackMan.Control.Commands;

internal class RepositoryCommands : BaseCommand
{
    public override async Task HandleAsync(string[] commands)
    {
        switch (commands[1])
        {
            case "create":
                await CreateRepositoryAsync();
                break;

            case "delete" or "rm":
                if (commands.Length < 3)
                {
                    Console.WriteLine("Usage: repository [delete | rm] <name>");
                    return;
                }
                await DeleteRepositoryAsync(commands[2].Trim());
                break;

            case "list" or "ls":
                await ListRepositoriesAsync();
                break;

            case "help":
                ShowHelp();
                break;

            default:
                Console.WriteLine($"{ForegroundColors.RED}Unknown repository command:{ForegroundColors.YELLOW} {commands[1]}{RESET}");
                Console.WriteLine($"Please try {ForegroundColors.CYAN}packman repository help{RESET}");
                break;
        }
    }

    public async Task CreateRepositoryAsync()
    {
        string? name;
        do
        {
            Console.Write("Name (Like debian,ubuntu,docker): ");
            name = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(name));

        string? remoteUrl;
        do
        {
            Console.Write("Remote URL (Like http://deb.debian.org/debian): ");
            remoteUrl = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(remoteUrl));

        string? storageClass;
        do
        {
            Console.Write("Storage Class (Like default): ");
            storageClass = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(storageClass));


        bool isPublic = false;
        Console.Write("Is public [N/y]: ");
        var publicityAcceptance = Console.ReadLine() ?? "";
        if (publicityAcceptance.Equals("y", StringComparison.OrdinalIgnoreCase) ||
            publicityAcceptance.Equals("yes", StringComparison.OrdinalIgnoreCase))
            isPublic = true;

        var requestBody = new CreateRepositoryRequest()
        {
            Name = name,
            RemoteUrl = remoteUrl!,
            IsPublic = isPublic,
            StorageClass = storageClass,
        };

        var response = await new SocketCommunicator()
            .SendPostAsync<CreateRepositoryRequest, Guid>("/api/Repositories", requestBody);
        if (response.Succeeded)
            Console.WriteLine("Done.");
        else foreach (var message in response.Messages)
            Console.WriteLine(message);
    }

    public async Task DeleteRepositoryAsync(string repositoryName)
    {
        var response = await new SocketCommunicator()
            .SendDeleteAsync($"/api/Repositories/{repositoryName}");
        if (response.Succeeded)
            Console.WriteLine("Done.");
        else foreach (var message in response.Messages)
            Console.WriteLine(message);
    }

    public async Task ListRepositoriesAsync()
    {
        var response = await new SocketCommunicator()
            .SendGetAsync<List<GetRepositoryListResponse>>($"/api/Repositories");
        if (response.Succeeded)
        {
            var rows = (response.Data ?? [])
                .Select(s => new { s.Id, s.Name, s.RemoteUrl, s.IsPublic });

            ConsoleTable
                .From(rows)
                .Configure(o => o.NumberAlignment = Alignment.Right)
                .Write(Format.Default);
        }
        else foreach (var message in response.Messages)
            Console.WriteLine(message);
    }


    public void ShowHelp()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Repository Commands:");

        sb.AppendLine($"\trepository {ForegroundColors.GREEN}create{RESET}\t- Create a new repository");
        sb.AppendLine($"\trepository {ForegroundColors.RED}delete{RESET}\t- Delete a repository");
        sb.AppendLine($"\trepository {ForegroundColors.YELLOW}list{RESET}\t\t- List all repositories");
        sb.AppendLine($"\trepository {ForegroundColors.BLUE}get {ForegroundColors.CYAN}[NAME]{RESET}\t- Describes a repository");
        sb.AppendLine($"\trepository {RESET}help\t\t- Show this help message");

        Console.WriteLine(sb.ToString());
    }
}
