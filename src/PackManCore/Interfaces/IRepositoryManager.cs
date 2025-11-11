using PackManCore.Common;
using PackManCore.ViewModels.Repositories.CreateRepository;
using PackManCore.ViewModels.Repositories.DeleteRepository;
using PackManCore.ViewModels.Repositories.GetRepository;
using PackManCore.ViewModels.Repositories.GetRepositoryList;
using PackManCore.ViewModels.Repositories.UpdateRepository;

namespace PackManCore.Interfaces;

public interface IRepositoryManager
{
    Task<ApiResponse<Guid>> CreateRepositoryAsync(CreateRepositoryRequest request, CancellationToken cancellationToken);

    Task<ApiResponse<List<GetRepositoryListResponse>>> GetRepositoryListAsync(CancellationToken cancellationToken);

    Task<ApiResponse> DeleteRepositoryAsync(DeleteRepositoryRequest request, CancellationToken cancellationToken);

    Task<ApiResponse> UpdateRepositoryAsync(UpdateRepositoryRequest request, CancellationToken cancellationToken);

    Task<ApiResponse<GetRepositoryResponse>> GetRepositoryAsync(GetRepositoryRequest request, CancellationToken cancellationToken);
}
