using PackMan.Domain.ViewModels.StorageClasses.GetStorageClass;

namespace PackMan.WebApi.Endpoints.StorageClasses.GetStorageClass;

public class GetStorageClassEndpoint : Endpoint<GetStorageClassRequest, ApiResponse<GetStorageClassResponse>>
{
    public override void Configure()
    {
        Get("/{Name}");
        Group<StorageClassesGroup>();
    }

    public override Task<ApiResponse<GetStorageClassResponse>> ExecuteAsync(GetStorageClassRequest req, CancellationToken ct)
    {
        var storageClassManager = Resolve<IStorageClassManager>();
        var result = storageClassManager.GetStorageClassAsync(req, ct);
        return result;
    }
}
