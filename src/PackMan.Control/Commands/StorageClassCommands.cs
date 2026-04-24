using ConsoleTables;
using PackMan.Domain.ViewModels.StorageClasses.GetStorageClassList;

namespace PackMan.Control.Commands;

internal class StorageClassCommands : BaseCommand
{
    public override async Task HandleAsync(string[] commands)
    {
        switch (commands[1])
        {
            case "create":
                await CreateStorageClass();
                break;

            case "delete" or "rm":
                if (commands.Length < 3)
                {
                    Console.WriteLine("Usage: storage [delete | rm] <name>");
                    return;
                }
                await DeleteStorageClass(commands[2].Trim());
                break;

            case "list" or "ls":
                await ListStorageClass();
                break;

            default:
                Console.WriteLine($"Unknown storage command: {commands[1]}");
                break;
        }
    }

    private async Task ListStorageClass()
    {
        var response = await new SocketCommunicator()
            .SendGetAsync<List<GetStorageClassListResponse>>($"/api/StorageClass");
        if (response.Succeeded)
        {
            var rows = (response.Data ?? []);

            ConsoleTable
                .From(rows)
                .Configure(o => o.NumberAlignment = Alignment.Right)
                .Write(Format.MarkDown);
        }
        else foreach (var message in response.Messages)
            Console.WriteLine(message);
    }

    private async Task DeleteStorageClass(string v)
    {
        throw new NotImplementedException();
    }

    private async Task CreateStorageClass()
    {
        throw new NotImplementedException();
    }
}
