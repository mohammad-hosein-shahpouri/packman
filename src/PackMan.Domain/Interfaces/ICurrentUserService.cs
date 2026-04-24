namespace PackMan.Domain.Interfaces;

public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    string UserName { get; }
    Guid UserId { get; }
}
