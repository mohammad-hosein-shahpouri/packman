using System.Net;

namespace PackManCore.Common.Models;

public record FetchResult
{
    public HttpStatusCode Status { get; set; }
    public string ContentType { get; set; } = default!;
    public byte[] Bytes { get; set; } = [];
}
