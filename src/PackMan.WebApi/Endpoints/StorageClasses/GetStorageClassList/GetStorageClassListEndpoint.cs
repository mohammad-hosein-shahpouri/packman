using PackManCore.ViewModels.StorageClasses.GetStorageClassList;

namespace PackManServer.Endpoints.StorageClasses.GetStorageClassList;

public class GetStorageClassListEndpoint : EndpointWithoutRequest<ApiResponse<List<GetStorageClassListResponse>>>
{
    public override void Configure()
    {
        Get("/");
        Group<StorageClassesGroup>();
    }

    public override async Task<ApiResponse<List<GetStorageClassListResponse>>> ExecuteAsync(CancellationToken ct)
    {
        var storageClassManager = Resolve<IStorageClassManager>();
        var response = await storageClassManager.GetStorageClassListAsync(ct);
        return response;
    }
}
