using PackManCore.ViewModels.StorageClasses.UpdateStorageClass;

namespace PackManServer.Endpoints.StorageClasses.UpdateStorageClass;

public class UpdateStorageClassEndpoint : Endpoint<UpdateStorageClassRequest, ApiResponse>
{
    public override void Configure()
    {
        Put("/{Id}");
        Group<StorageClassesGroup>();
    }

    public override Task<ApiResponse> ExecuteAsync(UpdateStorageClassRequest req, CancellationToken ct)
    {
        var storageClassManager = Resolve<IStorageClassManager>();
        var result = storageClassManager.UpdateStorageClassAsync(req, ct);
        return result;
    }
}
