namespace PackMan.Domain.Interfaces;

public interface ICacheService
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="repository"></param>
    /// <param name="expiry"></param>
    /// <returns></returns>
    Task SetRepository(Repository repository, TimeSpan? expiry = null);

    /// <summary>
    ///
    /// </summary>
    /// <param name="repository"></param>
    /// <param name="metadata"></param>
    /// <param name="expiry"></param>
    /// <returns></returns>
    Task SetMetadata(Repository repository, IEnumerable<Artifact> artifacts, TimeSpan? expiry = null);

    Task SetMetadata(Repository repository, TimeSpan? expiry = null);
}
