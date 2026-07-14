using FastEndpoints;
using FastEndpoints.Swagger;
using TillWhen.Modules.Projects;
using TillWhen.Modules.Tasks;

namespace TillWhen.Api.Configuration;

/// <summary>
/// Wires FastEndpoints (scanning the Tasks module assembly), Swagger, and CORS for the
/// React UI - including the headers needed for browser-side OpenTelemetry trace propagation.
/// </summary>
public static class FastEndpointsExtensions
{
    public static WebApplicationBuilder AddTillWhenFastEndpoints(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddFastEndpoints(o => o.Assemblies = [typeof(TasksModule).Assembly, typeof(ProjectsModule).Assembly])
            .SwaggerDocument();

        builder.Services.AddCors(options =>
            options.AddDefaultPolicy(policy => policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod()));

        return builder;
    }

    public static WebApplication UseTillWhenPipeline(this WebApplication app)
    {
        app.UseCors();
        app.UseFastEndpoints();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerGen();
        }

        return app;
    }
}
