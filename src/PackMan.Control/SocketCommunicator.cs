using System.Net.Http.Json;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text.Json;
using PackMan.Domain.Common;

namespace PackMan.Control;

public class SocketCommunicator
{
    const string baseUrl = "http://localhost:8080";
    private readonly JsonSerializerOptions serializerOptions;
    private readonly SocketsHttpHandler socketHandler;
    public SocketCommunicator()
    {
        serializerOptions = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
        };

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {

            socketHandler = new SocketsHttpHandler
            {
                ConnectCallback = async (context, cancellationToken) =>
                {
                    var endpoint = new UnixDomainSocketEndPoint(Flags.SocketPath);
                    var socket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);

                    try
                    {
                        await socket.ConnectAsync(endpoint, cancellationToken);
                        return new NetworkStream(socket, ownsSocket: true);
                    }
                    catch
                    {
                        socket.Dispose();
                        throw;
                    }
                }
            };
        }
        else
            socketHandler = new SocketsHttpHandler();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="path">Must start with /</param>
    /// <returns></returns>
    public async Task<ApiResponse<TResponse>> SendGetAsync<TResponse>(string path)
        => await SendGetAsync<TResponse>(baseUrl, path);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="baseUrl"></param>
    /// <param name="path">Must start with /</param>
    /// <returns></returns>
    public async Task<ApiResponse<TResponse>> SendGetAsync<TResponse>(string baseUrl, string path)
    {
        using var client = new HttpClient(socketHandler);
        try
        {
            if (Globals.IsAuthenticated)
                client.DefaultRequestHeaders.Add("Authorization", Globals.AuthenticationToken);

            var response = await client.GetAsync($"{baseUrl}{path}");
            var responseJson = await response.Content.ReadAsStringAsync();
            var responseData = JsonSerializer.Deserialize<ApiResponse<TResponse?>>(responseJson, serializerOptions);
            return responseData!;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<ApiResponse<TResponse>> SendPostAsync<TRequest, TResponse>(string path, TRequest body)
        => await SendPostAsync<TRequest, TResponse>(baseUrl, path, body);

    public async Task<ApiResponse<TResponse>> SendPostAsync<TRequest, TResponse>(string baseUrl, string path, TRequest body)
    {
        using var client = new HttpClient(socketHandler);
        try
        {
            if (Globals.IsAuthenticated)
                client.DefaultRequestHeaders.Add("Authorization", Globals.AuthenticationToken);

            var response = await client.PostAsJsonAsync($"{baseUrl}{path}", body);
            var responseJson = await response.Content.ReadAsStringAsync();
            var responseData = JsonSerializer.Deserialize<ApiResponse<TResponse?>>(responseJson, serializerOptions);
            return responseData!;

        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<ApiResponse> SendDeleteAsync(string path)
       => await SendDeleteAsync<object>(baseUrl, path);

    public async Task<ApiResponse<TResponse>> SendDeleteAsync<TResponse>(string baseUrl, string path)
    {
        using var client = new HttpClient(socketHandler);
        try
        {
            if (Globals.IsAuthenticated)
                client.DefaultRequestHeaders.Add("Authorization", Globals.AuthenticationToken);

            var response = await client.DeleteAsync($"{baseUrl}{path}");
            var responseJson = await response.Content.ReadAsStringAsync();
            var responseData = JsonSerializer.Deserialize<ApiResponse<TResponse?>>(responseJson, serializerOptions);
            return responseData!;

        }
        catch (Exception)
        {
            throw;
        }
    }
}
