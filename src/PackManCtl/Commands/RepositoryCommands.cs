namespace PackManCtl.Commands;

internal class RepositoryCommands : BaseCommand
{
    public override async Task HandleAsync(string[] commands)
    {
        switch (commands[1])
        {
            case "create":
                if (commands.Length < 3)
                {
                    Console.WriteLine("Usage: repository create <repository-name>");
                    return;
                }
                CreateRepository(commands[2]);
                break;

            default:
                Console.WriteLine($"Unknown repository command: {commands[1]}");
                break;
        }
    }


    public void CreateRepository(string repositoryName)
    {
        Console.WriteLine($"Creating repository {repositoryName}");
    }

}
