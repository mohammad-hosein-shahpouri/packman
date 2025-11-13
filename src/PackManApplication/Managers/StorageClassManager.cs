using PackManCore.ViewModels.StorageClasses.CreateStorageClass;
using PackManCore.ViewModels.StorageClasses.DeleteStorageClass;
using PackManCore.ViewModels.StorageClasses.GetStorageClass;
using PackManCore.ViewModels.StorageClasses.UpdateStorageClass;

namespace PackManApplication.Managers;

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
                .FirstOrDefaultAsync(sc => sc.Id == request.Id, cancellationToken);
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

    public async Task<ApiResponse> UpdateStorageClassAsync(UpdateStorageClassRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var storageClass = await dbContext
                .Set<StorageClass>()
                .FirstOrDefaultAsync(sc => sc.Id == request.Id, cancellationToken);
            if (storageClass is null) return ApiResponse.NotFound();
            //storageClass = request.Adapt(storageClass);
            //dbContext.Set<StorageClass>()
            //    .Update(storageClass);
            //await dbContext
            //    .SaveChangesAsync(cancellationToken);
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
                .FirstOrDefaultAsync(sc => sc.Id == request.Id, cancellationToken);
            if (storageClass is null) return ApiResponse.NotFound<GetStorageClassResponse>();
            return ApiResponse.Success(storageClass);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ApiResponse.Error<GetStorageClassResponse>(e);
        }
    }
}
