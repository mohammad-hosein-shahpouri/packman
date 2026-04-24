using PackMan.Domain.Common.Models;

namespace PackMan.Domain.Interfaces;

public interface IProxyService
{
    Task<FetchResult> FetchDataAsync(string repositoryName, string path, CancellationToken cancellationToken);
}
