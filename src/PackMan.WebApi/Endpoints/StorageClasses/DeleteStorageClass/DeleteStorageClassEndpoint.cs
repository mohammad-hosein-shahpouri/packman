using PackMan.Domain.ViewModels.StorageClasses.DeleteStorageClass;

namespace PackMan.WebApi.Endpoints.StorageClasses.DeleteStorageClass;

public class DeleteStorageClassEndpoint : Endpoint<DeleteStorageClassRequest, ApiResponse>
{
    public override void Configure()
    {
        Delete("/{Name}");
        Group<StorageClassesGroup>();
    }

    public override Task<ApiResponse> ExecuteAsync(DeleteStorageClassRequest req, CancellationToken ct)
    {
        var storageClassManager = Resolve<IStorageClassManager>();
        var result = storageClassManager.DeleteStorageClassAsync(req, ct);
        return result;
    }
}
