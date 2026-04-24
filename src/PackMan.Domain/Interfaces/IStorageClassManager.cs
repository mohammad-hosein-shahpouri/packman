using PackMan.Domain.ViewModels.StorageClasses.CreateStorageClass;
using PackMan.Domain.ViewModels.StorageClasses.DeleteStorageClass;
using PackMan.Domain.ViewModels.StorageClasses.GetStorageClass;
using PackMan.Domain.ViewModels.StorageClasses.GetStorageClassList;

namespace PackMan.Domain.Interfaces;

public interface IStorageClassManager
{
    Task<ApiResponse<Guid>> CreateStorageClassAsync(CreateStorageClassRequest request, CancellationToken cancellationToken);

    Task<ApiResponse> DeleteStorageClassAsync(DeleteStorageClassRequest request, CancellationToken cancellationToken);

    Task<ApiResponse<GetStorageClassResponse>> GetStorageClassAsync(GetStorageClassRequest request, CancellationToken cancellationToken);

    Task<ApiResponse<List<GetStorageClassListResponse>>> GetStorageClassListAsync(CancellationToken cancellationToken);
}
