using PackManCore.Constants;
using PackManCore.Utilities;
using PackManCore.ViewModels.Download.GetArtifact;

namespace PackManServer.Endpoints.Artifacts.GetArtifact;

public class GetArtifactEndpoint : Endpoint<GetArtifactRequest>
{
    public override void Configure()
    {
        Get("/-/{Repository}/{**Url}");
        //Group<ArtifactsGroup>();
        AllowAnonymous();
        Tags(EndpointTags.EXCLUDED);
        RoutePrefixOverride(string.Empty);
    }

    public override async Task HandleAsync(GetArtifactRequest req, CancellationToken ct)
    {
        var proxyService = Resolve<IProxyService>();
        var result = await proxyService.FetchDataAsync(req.Repository, req.Url ?? string.Empty, ct);
        if (result.Status.Is2xxStatusCode())
            await Send.BytesAsync(result.Bytes,
                contentType: result.ContentType,
                cancellation: ct);
        else
            await Send.StatusCodeAsync((int)result.Status, cancellation: ct);
    }
}
