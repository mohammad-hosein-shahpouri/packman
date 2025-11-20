using PackManCore.Common.Models;

namespace PackManCore.Interfaces;

public interface IProxyService
{
    Task<FetchResult> FetchDataAsync(string repositoryName, string path, CancellationToken cancellationToken);
}
