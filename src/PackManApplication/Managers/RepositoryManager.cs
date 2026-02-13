using PackManCore.Common.Models;
using PackManCore.Constants;
using PackManCore.ViewModels.Repositories.CreateRepository;
using PackManCore.ViewModels.Repositories.DeleteRepository;
using PackManCore.ViewModels.Repositories.GetArtifactTree;
using PackManCore.ViewModels.Repositories.GetRepository;
using PackManCore.ViewModels.Repositories.GetRepositoryList;
using PackManCore.ViewModels.Repositories.UpdateRepository;

namespace PackManApplication.Managers;

public class RepositoryManager(IApplicationDbContext dbContext, ILogger<RepositoryManager> logger) : IRepositoryManager
{

    public async Task<ApiResponse<Guid>> CreateRepositoryAsync(CreateRepositoryRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var repository = request.Adapt<Repository>();

            var storageClass = await dbContext.Set<StorageClass>()
                .Where(w => w.Name == request.StorageClass)
                .Select(s => new { s.Id })
                .FirstOrDefaultAsync(cancellationToken);

            if (storageClass is null)
                return ApiResponse.InvalidData<Guid>(string.Format(ErrorMessages.IS_INVALID, nameof(request.StorageClass)));

            repository.StorageClassId = storageClass.Id;

            await dbContext.Set<Repository>()
                .AddAsync(repository, cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);

            return ApiResponse.Success(repository.Id);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error<Guid>(e);
        }
    }

    public async Task<ApiResponse<List<GetRepositoryListResponse>>> GetRepositoryListAsync(CancellationToken cancellationToken)
    {
        try
        {
            var repositories = await dbContext.Set<Repository>()
                .Include(r => r.Distributions)
                .ProjectToType<GetRepositoryListResponse>()
                .ToListAsync(cancellationToken);

            return ApiResponse.Success(repositories);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error<List<GetRepositoryListResponse>>(e);
        }
    }

    public async Task<ApiResponse> DeleteRepositoryAsync(DeleteRepositoryRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var repository = await dbContext
                .Set<Repository>()
                .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

            if (repository is null)
                return ApiResponse.NotFound();

            dbContext.Set<Repository>()
                .Remove(repository);
            await dbContext
                .SaveChangesAsync(cancellationToken);

            return ApiResponse.Success();
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error(e);
        }
    }

    public async Task<ApiResponse> UpdateRepositoryAsync(UpdateRepositoryRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var repository = await dbContext
                .Set<Repository>()
                .Include(r => r.Distributions)
                .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

            if (repository is null)
                return ApiResponse.NotFound();

            request.Adapt(repository);

            repository.Distributions = [.. repository.Distributions.Where(r => request.Distributions.Contains(r.Name))];

            await dbContext.Set<Distribution>().AddRangeAsync(request.Distributions
                    .Where(w => repository.Distributions.All(a => a.Name != w))
                    .Select(s => new Distribution()
                    {
                        RepositoryId = repository.Id,
                        Name = s
                    }), cancellationToken);
            dbContext.Set<Repository>().Update(repository);
            await dbContext.SaveChangesAsync(cancellationToken);
            return ApiResponse.Success();
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error(e);
        }
    }

    public async Task<ApiResponse<GetRepositoryResponse>> GetRepositoryAsync(GetRepositoryRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var repository = await dbContext
                .Set<Repository>()
                .Where(r => r.Id == request.Id)
                .ProjectToType<GetRepositoryResponse>()
                .FirstOrDefaultAsync(cancellationToken);
            if (repository is null)
                return ApiResponse.NotFound<GetRepositoryResponse>();
            return ApiResponse.Success(repository);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error<GetRepositoryResponse>(e);
        }
    }

    public async Task<ApiResponse<GetArtifactTreeResponse>> GetArtifactTreeAsync(GetArtifactTreeRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            request.Root = request.Root.Trim('/');
            var repository = await dbContext
                .Set<Repository>()
                .Where(w => EF.Functions.ILike(w.Name, request.RepositoryName + "%"))
                .Select(s => new { s.Id, s.Name })
                .FirstOrDefaultAsync(cancellationToken);

            if (repository is null)
                return ApiResponse.NotFound<GetArtifactTreeResponse>();

            var artifacts = await dbContext
                .Set<Artifact>()
                .Where(w => w.RepositoryId == repository.Id)
                .Where(w => EF.Functions.ILike(w.Path, request.Root + "%"))
                .Select(s => s.Path)
                .ToListAsync(cancellationToken);

            var directoryTree = FileTree.Create(artifacts);


            var result = ApiResponse.Success(new GetArtifactTreeResponse
            {
                Files = directoryTree
            });

            return result;
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error<GetArtifactTreeResponse>(e);
        }
    }
}
