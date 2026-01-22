namespace PackManServer.Endpoints.Metrics;

public class MetricsGroup : Group
{
    private const string GroupName = "Metrics";

    /// <summary>
    /// the constructor
    /// </summary>
    public MetricsGroup()
    {
        Configure(GroupName, _ =>
        {
        });
    }
}
