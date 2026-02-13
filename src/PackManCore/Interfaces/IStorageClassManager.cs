using PackManCore.Common;
using PackManCore.ViewModels.StorageClasses.CreateStorageClass;
using PackManCore.ViewModels.StorageClasses.DeleteStorageClass;
using PackManCore.ViewModels.StorageClasses.GetStorageClass;
using PackManCore.ViewModels.StorageClasses.GetStorageClassList;

namespace PackManCore.Interfaces;

public interface IStorageClassManager
{
    Task<ApiResponse<Guid>> CreateStorageClassAsync(CreateStorageClassRequest request, CancellationToken cancellationToken);

    Task<ApiResponse> DeleteStorageClassAsync(DeleteStorageClassRequest request, CancellationToken cancellationToken);

    Task<ApiResponse<GetStorageClassResponse>> GetStorageClassAsync(GetStorageClassRequest request, CancellationToken cancellationToken);

    Task<ApiResponse<List<GetStorageClassListResponse>>> GetStorageClassListAsync(CancellationToken cancellationToken);
}
