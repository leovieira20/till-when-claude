using TillWhen.Api.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddObservability()
    .AddPostgresWithMarten()
    .AddTillWhenFastEndpoints();

var app = builder.Build();

app.UseTillWhenPipeline();

app.Run();

public partial class Program;
