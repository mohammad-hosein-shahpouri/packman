namespace PackManServer.Endpoints.Metrics.GetMetrics;

public class GetMetricsEndpoint : EndpointWithoutRequest<string>
{
    public override void Configure()
    {
        Get("/");
        Group<MetricsGroup>();
        AllowAnonymous();
    }

    public override Task<string> ExecuteAsync(CancellationToken ct)
    {
        return base.ExecuteAsync(ct);
    }
}
