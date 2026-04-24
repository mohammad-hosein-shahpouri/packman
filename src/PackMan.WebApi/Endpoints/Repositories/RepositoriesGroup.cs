namespace PackMan.WebApi.Endpoints.Repositories;

public class RepositoriesGroup : Group
{
    private const string GroupName = "Repositories";

    /// <summary>
    /// the constructor
    /// </summary>
    public RepositoriesGroup()
    {
        Configure(GroupName, _ =>
        {
            _.AllowAnonymous();
        });
    }
}
