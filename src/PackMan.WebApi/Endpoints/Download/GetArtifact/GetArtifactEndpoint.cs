using PackMan.Domain.Constants;
using PackMan.Domain.Utilities;
using PackMan.Domain.ViewModels.Download.GetArtifact;

namespace PackMan.WebApi.Endpoints.Download.GetArtifact;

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
