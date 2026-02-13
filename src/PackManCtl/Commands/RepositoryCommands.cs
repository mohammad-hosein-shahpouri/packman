using PackManCore.ViewModels.Repositories.CreateRepository;

namespace PackManCtl.Commands;

internal class RepositoryCommands : BaseCommand
{
    public override async Task HandleAsync(string[] commands)
    {
        switch (commands[1])
        {
            case "create":
                await CreateRepository();
                break;

            default:
                Console.WriteLine($"Unknown repository command: {commands[1]}");
                break;
        }
    }


    public async Task CreateRepository()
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

}
