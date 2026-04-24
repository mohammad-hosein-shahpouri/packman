using PackMan.Domain.ViewModels.StorageClasses.CreateStorageClass;
using PackMan.Domain.ViewModels.StorageClasses.DeleteStorageClass;
using PackMan.Domain.ViewModels.StorageClasses.GetStorageClass;
using PackMan.Domain.ViewModels.StorageClasses.GetStorageClassList;

namespace PackMan.Application.Managers;

public class StorageClassManager(IApplicationDbContext dbContext, ILogger<RepositoryManager> logger) : IStorageClassManager
{
    public async Task<ApiResponse<Guid>> CreateStorageClassAsync(CreateStorageClassRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var storageClass = request.Adapt<StorageClass>();
            await dbContext.Set<StorageClass>()
                .AddAsync(storageClass, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return ApiResponse.Success(storageClass.Id);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error<Guid>(e);
        }
    }

    public async Task<ApiResponse> DeleteStorageClassAsync(DeleteStorageClassRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var storageClass = await dbContext
                .Set<StorageClass>()
                .FirstOrDefaultAsync(f => f.Name.Equals(request.Name), cancellationToken);
            if (storageClass is null) return ApiResponse.NotFound();
            dbContext.Set<StorageClass>()
                .Remove(storageClass);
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

    public async Task<ApiResponse<GetStorageClassResponse>> GetStorageClassAsync(GetStorageClassRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var storageClass = await dbContext
                .Set<StorageClass>()
                .ProjectToType<GetStorageClassResponse>()
                .FirstOrDefaultAsync(f => f.Name.Equals(request.Name), cancellationToken);
            if (storageClass is null) return ApiResponse.NotFound<GetStorageClassResponse>();
            return ApiResponse.Success(storageClass);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error<GetStorageClassResponse>(e);
        }
    }

    public async Task<ApiResponse<List<GetStorageClassListResponse>>> GetStorageClassListAsync(CancellationToken cancellationToken)
    {
        try
        {
            var storageClasses = await dbContext
                .Set<StorageClass>()
                .ProjectToType<GetStorageClassListResponse>()
                .ToListAsync(cancellationToken);

            return ApiResponse.Success(storageClasses);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error<List<GetStorageClassListResponse>>(e);
        }
    }

}
