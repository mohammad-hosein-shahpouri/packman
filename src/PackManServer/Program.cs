using System.Text.Json.Serialization;
using FastEndpoints.Swagger;
using PackManApplication;
using PackManCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddPackManCore(builder.Configuration)
    .AddPackManApplication(builder.Configuration);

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
        cf.ShortSchemaNames = true;
        cf.ExcludeNonFastEndpoints = true;
        cf.TagCase = TagCase.TitleCase;
        cf.EnableGetRequestsWithBody = false;
    }).AddEndpointsApiExplorer();

builder.Services.AddAuthorization();
builder.Services.AddSpaStaticFiles(configuration => configuration.RootPath = "ClientApp/dist");
builder.Services.AddResponseCompression();

var app = builder.Build();
// Configure the HTTP request pipeline.
if (IsProduction)
{
    app.UseHttpsRedirection();
    app.UseHsts();
}
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseResponseCompression();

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

    c.Endpoints.GlobalResponseModifier = static (resp, ctx) =>
    {
        if (ctx is ApiResponse response)
            resp.Response.StatusCode = (int)response.Status;
    };
});

if (IsDevelopment) app.UseSwaggerGen();

app.UseSpa(spa =>
{
    spa.Options.SourcePath = "ClientApp";
    //spa.Options.DevServerPort = 5175;

    if (IsDevelopment) spa.UseViteDevelopmentServer("dev", JsRuntime.Bun);
});

app.Run();
