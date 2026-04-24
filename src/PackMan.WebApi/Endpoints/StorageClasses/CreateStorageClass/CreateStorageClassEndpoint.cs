using PackMan.Domain.ViewModels.StorageClasses.CreateStorageClass;

namespace PackMan.WebApi.Endpoints.StorageClasses.CreateStorageClass;

public class CreateStorageClassEndpoint : Endpoint<CreateStorageClassRequest, ApiResponse<Guid>>
{
    public override void Configure()
    {
        Post("/");
        Group<StorageClassesGroup>();
    }

    public override Task<ApiResponse<Guid>> ExecuteAsync(CreateStorageClassRequest req, CancellationToken ct)
    {
        var storageClassManager = Resolve<IStorageClassManager>();
        var result = storageClassManager.CreateStorageClassAsync(req, ct);
        return result;
    }
}
