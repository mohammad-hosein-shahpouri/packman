namespace PackManServer.Endpoints.Accounts;

public class AccountsGroup : Group
{
    private const string GroupName = "Accounts";

    public AccountsGroup()
    {
        Configure(GroupName, _ =>
        {
            _.AllowAnonymous();
        });
    }
}
