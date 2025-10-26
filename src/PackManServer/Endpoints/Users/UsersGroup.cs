namespace PackManServer.Endpoints.Users;

public class UsersGroup : Group
{
    private const string GroupName = "Users";

    /// <summary>
    /// the constructor
    /// </summary>
    public UsersGroup()
    {
        Configure(GroupName, _ =>
        {
            _.AllowAnonymous();
        });
    }
}
