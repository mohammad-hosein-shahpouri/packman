using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using AspNetCore.SpaServices.ViteDevelopmentServer;
using AspNetCore.SpaServices.ViteDevelopmentServer.Enums;
using FastEndpoints.Swagger;
using PackManApplication;
using PackManCore;
using PackManCore.Constants;
using PackManServer.Workers;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddYamlFile(ConfigFilePath, optional: false, reloadOnChange: ReloadOnConfigChange);

builder.Services
    .AddHostedService<FirstTimeInitializationWorker>();

builder.Services
    .AddPackManCore(builder.Configuration)
    .AddPackManApplication(builder.Configuration);


builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(8080);

    serverOptions.ListenAnyIP(8443, listenOptions =>
    {
        // This tells Kestrel to use the default developer certificate
        // or the certificate defined in your configuration/environment.
        listenOptions.UseHttps();
    });

    if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
    {
        string socketPath = "/tmp/packman.sock";

        if (File.Exists(socketPath)) File.Delete(socketPath);

        serverOptions.ListenUnixSocket(socketPath);
        Console.WriteLine($"[Linux] Configured Unix Socket at {socketPath}");
    }
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddFastEndpoints(opt => opt.Assemblies = AppDomain.CurrentDomain.GetAssemblies())
    .SwaggerDocument(cf =>
    {
        cf.EnableJWTBearerAuth = false;
        cf.DocumentSettings = settings =>
        {
            settings.DocumentName = "v1";
            settings.Version = "1.0.0";

            settings.UseControllerSummaryAsTagDescription = true;
        };
        cf.EndpointFilter = ep => (ep.EndpointTags ?? []).Contains(EndpointTags.EXCLUDED) is false;

        cf.ShortSchemaNames = true;
        cf.ExcludeNonFastEndpoints = true;
        cf.TagCase = TagCase.TitleCase;
        cf.EnableGetRequestsWithBody = false;
    }).AddEndpointsApiExplorer();

builder.Services.AddAuthorization();
builder.Services.AddSpaStaticFiles(configuration => configuration.RootPath = "ClientApp/");
builder.Services.AddResponseCompression();

builder.Host.UseSerilog((hostingContext, loggerConfiguration) =>
    loggerConfiguration.ReadFrom.Configuration(hostingContext.Configuration));

var app = builder.Build();
// Configure the HTTP request pipeline.
if (IsProduction)
{
    app.UseHttpsRedirection();
    app.UseHsts();
}
app.UseRouting();
app.UseSpaStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseResponseCompression();

app.MapHealthChecks("/health");

app.UseFastEndpoints(static c =>
{
    c.Endpoints.RoutePrefix = "api";
    c.Serializer.Options.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    c.Serializer.Options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    c.Errors.ResponseBuilder = (failures, ctx, statusCode) =>
    {
        var response = ApiResponse.InvalidData(failures);
        ctx.Response.StatusCode = (int)response.Status;
        return response;
    };

    c.Endpoints.GlobalResponseModifier = static (ctx, resp) =>
    {
        if (resp is ApiResponse response)
            ctx.Response.StatusCode = (int)response.Status;
    };
});

app.UseEndpoints(_ => { });

if (IsDevelopment) app.UseSwaggerGen();

app.UseSpa(spa =>
{
    spa.Options.SourcePath = "ClientApp";
    //spa.Options.DevServerPort = 5175;

    if (IsDevelopment) spa.UseViteDevelopmentServer("dev", JsRuntime.Bun);
});

app.Run();

public partial class Program
{ }
