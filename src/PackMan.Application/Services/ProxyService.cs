using System.Net;
using Amazon;
using Amazon.S3;
using Carbon.Storage;
using PackMan.Domain.Common.Models;
using PackMan.Domain.Enums;

namespace PackMan.Application.Services;

public class ProxyService(IApplicationDbContext dbContext, IDatabase cacheDb) : IProxyService
{
    public async Task<FetchResult> FetchDataAsync(string repositoryName, string path, CancellationToken cancellationToken)
    {
        var cacheKey = $"Repositories:{repositoryName}:NotFounds";

        var repository = await dbContext.Set<Repository>()
            .AsSplitQuery()
            .Include(i => i.StorageClass)
            .Include(i => i.Artifacts)
            .FirstOrDefaultAsync(f => f.Name == repositoryName, cancellationToken);

        // Repository does not exist in database
        if (repository is null) return new FetchResult { Status = HttpStatusCode.NotFound };

        using var httpClient = new HttpClient()
        {
            Timeout = TimeSpan.FromSeconds(repository.RemoteRequestTimeoutSeconds)
        };
        byte[] bytes = [];

        var artifact = repository.Artifacts
            .FirstOrDefault(f => f.Path.Equals(path));

        var remoteUrl = $"{repository!.RemoteUrl.TrimEnd('/')}/{path}";

        HttpResponseMessage httpResponse;

        // Artifact does not exists on database (It's a new artifact)
        if (artifact != null)
        {
            // It's passed more than 30 mins from creation
            if (DateTime.Now > (artifact.LastDownload + TimeSpan.FromMinutes(repository.ArtifactCacheValidity)))
            {
                // Send a HEAD request to check if there are any modifications on the requested file
                httpResponse = await httpClient.SendAsync(new()
                {
                    RequestUri = new(remoteUrl),
                    Method = HttpMethod.Head,
                }, cancellationToken);

                // And if it was not successful
                if (!httpResponse.IsSuccessStatusCode)
                    return new FetchResult { Status = httpResponse.StatusCode, };

                // Find ETag from headers
                var newEtag = httpResponse.Headers
                    .FirstOrDefault(f => f.Key.Equals("etag", StringComparison.OrdinalIgnoreCase))
                    .Value.FirstOrDefault();

                if (newEtag is not null && newEtag == artifact.Etag) // Package has no change
                {
                    bytes = await ReadFileFromStorageAsync(repository, path, cancellationToken);
                    artifact.LastDownload = DateTime.Now;
                    dbContext.Set<Artifact>().Update(artifact);

                    await dbContext.SaveChangesAsync(cancellationToken);

                    return new()
                    {
                        Status = HttpStatusCode.OK,
                        Bytes = bytes,
                        ContentType = artifact.ContentType,
                    };
                }
                else artifact.Etag = newEtag!;
            }
            else // If Package is already fresh and has no need to update cache
            {
                bytes = await ReadFileFromStorageAsync(repository, path, cancellationToken);
                artifact.LastDownload = DateTime.Now;
                dbContext.Set<Artifact>().Update(artifact);

                await dbContext.SaveChangesAsync(cancellationToken);
                return new()
                {
                    Status = HttpStatusCode.OK,
                    Bytes = bytes,
                    ContentType = artifact.ContentType,
                };
            }
        }

        httpResponse = await httpClient
            .GetAsync(remoteUrl, cancellationToken);

        if (!httpResponse.IsSuccessStatusCode)
        {
            if (httpResponse.StatusCode is HttpStatusCode.NotFound)
                cacheDb.HashFieldSetAndSetExpiry(cacheKey,
                    [new(path, EnumArtifactStatus.NotFound.ToString())],
                    TimeSpan.FromMinutes(repository.NotFoundCacheValidity));
            return new FetchResult { Status = httpResponse.StatusCode, };
        }

        bytes = await httpResponse.Content.ReadAsByteArrayAsync(cancellationToken);

        if (artifact is null)
        {
            artifact = new Artifact()
            {
                ContentType = httpResponse.Content.Headers.ContentType?.MediaType ?? "text/plain",
                Path = path,
                Etag = httpResponse.Headers
                    .First(f => f.Key.Equals("etag", StringComparison.OrdinalIgnoreCase))
                    .Value.First(),
                LastDownload = DateTime.Now,
            };

            repository.Artifacts.Add(artifact);
        }
        else
        {
            artifact.LastDownload = DateTime.Now;
            dbContext.Set<Artifact>().Update(artifact);
        }

        await WriteFileToStorageAsync(repository, path, bytes, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new()
        {
            Status = httpResponse.StatusCode,
            Bytes = bytes,
            ContentType = artifact.ContentType,
        };
    }

    /// <summary>
    /// This method creates a LOCAL directory hierarchy for the path provided
    /// </summary>
    /// <param name="filePath">Path of the local file</param>
    private static void PrepareLocalSaveEnvironment(string filePath)
    {
        // Extract directory
        var directory = Path.GetDirectoryName(filePath);
        // If there was any
        if (!string.IsNullOrEmpty(directory))
            // Create the hierarchy
            Directory.CreateDirectory(directory);
    }

    /// <summary>
    /// This method reads bytes from repository storage and provided path
    /// </summary>
    /// <param name="repository">Repository with storage</param>
    /// <param name="path">Artifact file path</param>
    /// <param name="cancellationToken"></param>
    /// <returns>A Byte Array containing file data. Empty Array if file does not exists or is empty</returns>
    /// <exception cref="ArgumentNullException">When Repository Storage is null</exception>
    /// <exception cref="NotImplementedException">When Requested Storage is not supported yet</exception>
    private static async Task<byte[]> ReadFileFromStorageAsync(Repository repository, string path, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(repository.StorageClass);
        ArgumentNullException.ThrowIfNull(path);

        if (repository.StorageClass.Kind is EnumStorageClassKind.Local)
        {
            var localFilePath = $"{repository.StorageClass.LocalDataDirectory!.TrimEnd('/')}/repositories/{repository.Name}/{path}";
            if (!File.Exists(localFilePath))
                return [];

            return await File.ReadAllBytesAsync(localFilePath, cancellationToken);
        }

        if (repository.StorageClass.Kind is EnumStorageClassKind.S3CompatibleStorage)
        {

            var address = $"repositories/{repository.Name}/{path}";
            var awsCredential = new AwsCredential(
                accessKeyId: repository.StorageClass.S3AccessKey!,
                secretAccessKey: repository.StorageClass.S3SecretKey!);
            var s3Client = new S3Client(new AwsRegion(repository.StorageClass.S3Region!), awsCredential);

            try
            {
                var request = new GetObjectRequest(repository.StorageClass.S3EndpointUrl!,
                repository.StorageClass.S3BucketName!, address);
                var response = await s3Client.GetObjectAsync(request, cancellationToken);

                var bytes = await response.ReadAsByteArrayAsync();
                return bytes;
            }
            catch (S3Exception ex) when (ex.HttpStatusCode == HttpStatusCode.NotFound)
            {
                return [];
            }
        }

        throw new NotImplementedException();
    }

    /// <summary>
    /// This method writes bytes to repository storage and provided path
    /// </summary>
    /// <param name="repository">Repository with storage</param>
    /// <param name="path">Artifact file path</param>
    /// <param name="bytes">Bytes to be written in file</param>
    /// <param name="cancellationToken"></param>
    /// <exception cref="ArgumentNullException">When Repository Storage is null</exception>
    /// <exception cref="NotImplementedException">When Requested Storage is not supported yet</exception>
    private static async Task WriteFileToStorageAsync(Repository repository, string path, byte[] bytes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(repository.StorageClass);
        ArgumentNullException.ThrowIfNull(path);

        if (repository.StorageClass.Kind is EnumStorageClassKind.Local)
        {
            var localFilePath = $"{repository.StorageClass.LocalDataDirectory!.TrimEnd('/')}/repositories/{repository.Name}/{path}";
            PrepareLocalSaveEnvironment(localFilePath);
            await File.WriteAllBytesAsync(localFilePath, bytes, cancellationToken);
            return;
        }

        if (repository.StorageClass.Kind is EnumStorageClassKind.S3CompatibleStorage)
        {
            var address = $"repositories/{repository.Name}/{path}";


            var awsCredential = new AwsCredential(
                accessKeyId: repository.StorageClass.S3AccessKey!,
                secretAccessKey: repository.StorageClass.S3SecretKey!);

            var s3Client = new S3Client(new AwsRegion(repository.StorageClass.S3Region!), awsCredential);

            var initiateRequest = new InitiateMultipartUploadRequest(repository.StorageClass.S3EndpointUrl!,
                repository.StorageClass.S3BucketName!, address);

            var initiateResult = await s3Client.InitiateMultipartUploadAsync(initiateRequest);

            var uploadId = initiateResult.UploadId;

            try
            {
                List<IUploadBlock> uploadBlocks = [];
                int chunkSize = 5 * (int)Math.Pow(2, 20);
                var chunks = bytes.Chunk(chunkSize);

                var partNumber = 1;
                foreach (var chunk in chunks)
                {
                    using var ms = new MemoryStream(chunk);
                    ms.Position = 0;
                    var uploadPartRequest = new UploadPartRequest(repository.StorageClass.S3EndpointUrl!,
                        repository.StorageClass.S3BucketName!, address, uploadId, partNumber++);
                    uploadPartRequest.SetStream(ms);
                    var uploadPartResponse = await s3Client.UploadPartAsync(uploadPartRequest, cancellationToken);
                    uploadBlocks.Add(uploadPartResponse);
                }

                var completeRequest = new CompleteMultipartUploadRequest(repository.StorageClass.S3EndpointUrl!,
                    repository.StorageClass.S3BucketName!, address, uploadId, [.. uploadBlocks]);
                await s3Client.CompleteMultipartUploadAsync(completeRequest);
            }
            catch (Exception)
            {
                var abortRequest = new AbortMultipartUploadRequest(repository.StorageClass.S3EndpointUrl!,
                    repository.StorageClass.S3BucketName!, address, uploadId);
                await s3Client.AbortMultipartUploadAsync(abortRequest);
                throw;
            }


            return;
        }

        throw new NotImplementedException();
    }
}
