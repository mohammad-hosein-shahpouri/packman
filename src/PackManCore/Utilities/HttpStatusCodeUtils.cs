using System.Net;

namespace PackManCore.Utilities;

public static class HttpStatusCodeUtils
{
    public static bool Is2xxStatusCode(this HttpStatusCode statusCode)
    {
        return ((int)statusCode) / 100 == 2;
    }
}
