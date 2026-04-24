using PackMan.Domain.ViewModels.Repositories.CreateRepository;
using PackMan.Domain.ViewModels.Repositories.DeleteRepository;
using PackMan.Domain.ViewModels.Repositories.GetArtifactTree;
using PackMan.Domain.ViewModels.Repositories.GetRepository;
using PackMan.Domain.ViewModels.Repositories.GetRepositoryList;
using PackMan.Domain.ViewModels.Repositories.UpdateRepository;

namespace PackMan.Domain.Interfaces;

public interface IRepositoryManager
{

    Task<ApiResponse<Guid>> CreateRepositoryAsync(CreateRepositoryRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<List<GetRepositoryListResponse>>> GetRepositoryListAsync(CancellationToken cancellationToken = default);

    Task<ApiResponse> DeleteRepositoryAsync(DeleteRepositoryRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse> UpdateRepositoryAsync(UpdateRepositoryRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<GetRepositoryResponse>> GetRepositoryAsync(GetRepositoryRequest request, CancellationToken cancellationToken = default);

    Task<ApiResponse<GetArtifactTreeResponse>> GetArtifactTreeAsync(GetArtifactTreeRequest request, CancellationToken cancellationToken = default);
}
